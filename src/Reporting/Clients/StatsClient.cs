using System;
using static System.Math;
using RS = Acme.Reporting.Services.ReportService;

namespace Acme.Reporting.Clients
{
    public class StatsClient
    {
        public void Run()
        {
            var service = new RS();
            var report = service.Create("weekly", score: 5);
            var caps = service.Summarize(3);
            var sum = service.Total(1, 2, 3);
            var root = Math.Sqrt(16.0);
            var top = Max(1, 2);
            Console.WriteLine(report.Title + caps + sum + root + top);
        }
    }
}
