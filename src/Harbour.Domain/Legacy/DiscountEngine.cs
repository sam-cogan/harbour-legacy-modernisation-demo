namespace Harbour.Domain.Legacy
{
    public class DiscountEngine
    {
        public decimal Apply(decimal premium, string code)
        {
            if (code == "SPRING10") return premium * 0.9m;
            if (code == "WELCOME5") return premium * 0.95m;
            return premium;
        }
    }
}
