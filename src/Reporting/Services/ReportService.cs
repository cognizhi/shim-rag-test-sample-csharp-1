using System.Collections.Generic;
using Acme.Reporting.Models;

namespace Acme.Reporting.Services
{
    public class ReportService
    {
        private readonly List<Report> _reports = new List<Report>();

        public Report Create(string title, int score = 0)
        {
            var report = new Report { Title = title, Score = score };
            _reports.Add(report);
            return report;
        }

        // Same-arity overloads: shape alone can never pick a winner.
        public int Summarize(int limit) { return limit; }
        public int Summarize(string label) { return label.Length; }

        public int Total(params int[] scores)
        {
            int total = 0;
            foreach (var s in scores) { total += s; }
            return total;
        }
    }
}
