using Quartz;
using Quartz.Impl;
using System;
using Quartz;
using Quartz.Impl;
using System;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace HealthCheckerApp
{
    internal class Program
    {
        static async Task Main()
        {
            var schedulerFactory = new StdSchedulerFactory();
            var scheduler = await schedulerFactory.GetScheduler();

            var job = JobBuilder.Create<MakeRequestJob>()
                .WithIdentity("RequestJob")
                .Build();

            var trigger = TriggerBuilder.Create()
                .WithIdentity("FiveMinuteTrigger")
                .WithSchedule(CronScheduleBuilder.CronSchedule("0 0/5 * * * ?")) // 5 dakikada bir
                .Build();

            await scheduler.ScheduleJob(job, trigger);
            await scheduler.Start();

            Console.WriteLine("📡 Health Check Başladı...");
            Console.ReadLine();
            await scheduler.Shutdown();
        }
    }

    public class MakeRequestJob : IJob
    {
        public async Task Execute(IJobExecutionContext context)
        {
            string logFilePath = "HealthCheckLogs.txt";

            using (var client = new HttpClient())
            {
                try
                {
                    var response = await client.GetAsync("https://localhost:7267/api/ConsumerExpence/listTotal");

                    var statusCode = (int)response.StatusCode;
                    var logTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                    if (response.IsSuccessStatusCode)
                    {
                        string message = $"{logTime} [INFO] API sağlıklı çalışıyor. Status Code: {statusCode}";
                        Console.WriteLine(message);
                        await File.AppendAllTextAsync(logFilePath, message + Environment.NewLine);
                    }
                    else
                    {
                        string message = $"{logTime} [ERROR] API HATASI! Status Code: {statusCode}";
                        Console.WriteLine(message);
                        await File.AppendAllTextAsync(logFilePath, message + Environment.NewLine);
                    }
                }
                catch (Exception ex)
                {
                    string errorLog = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} [ERROR] İstek başarısız. Mesaj: {ex.Message}";
                    Console.WriteLine(errorLog);
                    await File.AppendAllTextAsync(logFilePath, errorLog + Environment.NewLine);
                }
            }
        }
    }
}

