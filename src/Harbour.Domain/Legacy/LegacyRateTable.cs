using System.Collections.Generic;

namespace Harbour.Domain.Legacy
{
    public class LegacyRateTable
    {
        private static Dictionary<int, decimal> groups = new Dictionary<int, decimal>
        {
            { 1, 210m }, { 2, 220m }, { 3, 235m }, { 4, 250m }, { 5, 270m }
        };

        public decimal Lookup(int group)
        {
            decimal v;
            if (groups.TryGetValue(group, out v)) return v;
            return 300m;
        }
    }
}
