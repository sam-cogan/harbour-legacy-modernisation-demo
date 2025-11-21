using System;

namespace Harbour.Common
{
    public static class Clock
    {
        public static Func<DateTime> Now = () => DateTime.Now;
    }
}
