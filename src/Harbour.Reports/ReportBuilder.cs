using System.Collections.Generic;
using System.Text;
using Harbour.Data;
using Harbour.Data.Entities;
using Newtonsoft.Json;

namespace Harbour.Reports
{
    public class ReportBuilder
    {
        public string MonthlyPremiumCsv(List<Policy> policies)
        {
            var months = new SortedDictionary<string, decimal>();
            var counts = new SortedDictionary<string, int>();
            for (int i = 0; i < policies.Count; i++)
            {
                var p = policies[i];
                string key = p.StartDate.Year + "-" + p.StartDate.Month.ToString("00");
                if (!months.ContainsKey(key)) { months[key] = 0m; counts[key] = 0; }
                decimal amount = p.Premium;
                if (p.CancelledOn != null && p.Refund != null) amount = amount - p.Refund.Value;
                months[key] += amount;
                counts[key] += 1;
            }
            var sb = new StringBuilder();
            sb.AppendLine("Month,Policies,Premium");
            foreach (var m in months)
            {
                sb.AppendLine(m.Key + "," + counts[m.Key] + "," + m.Value.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture));
            }
            return sb.ToString();
        }

        public string MonthlyPremiumJson(List<Policy> policies)
        {
            var rows = new List<object>();
            foreach (var line in MonthlyPremiumCsv(policies).Split('\n'))
            {
                var f = line.Trim().Split(',');
                if (f.Length != 3 || f[0] == "Month") continue;
                rows.Add(new { month = f[0], policies = int.Parse(f[1]), premium = decimal.Parse(f[2], System.Globalization.CultureInfo.InvariantCulture) });
            }
            return JsonConvert.SerializeObject(rows);
        }

        public string Generate()
        {
            return MonthlyPremiumCsv(new QuoteRepository().AllPolicies());
        }
    }
}
