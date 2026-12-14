using System;

namespace Food_Ordering_and_Kitchen_Queue_System.Helpers
{
    public static class Money
    {
        public const string Symbol = "₱";

        public static decimal Round(decimal amount)
        {
            return Math.Round(amount, 2, MidpointRounding.AwayFromZero);
        }

        public static string Format(decimal amount)
        {
            return Symbol + " " + amount.ToString("N2");
        }
    }
}
