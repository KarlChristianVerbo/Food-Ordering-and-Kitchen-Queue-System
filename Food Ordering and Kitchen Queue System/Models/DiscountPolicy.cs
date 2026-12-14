using Food_Ordering_and_Kitchen_Queue_System.Helpers;

namespace Food_Ordering_and_Kitchen_Queue_System.Models
{
    /// <summary>
    /// A way of discounting an order. A new kind of discount is added by writing a new
    /// subclass; the calculator does not change.
    /// </summary>
    public abstract class DiscountPolicy
    {
        public abstract DiscountKind Kind { get; }
        public abstract decimal Rate { get; }
        public abstract decimal Calculate(decimal subtotal);

        /// <summary>Creates the discount the cashier picked, using the current settings.</summary>
        public static DiscountPolicy Create(DiscountKind kind, SystemSettings settings, decimal promoRate)
        {
            if (kind != DiscountKind.Promo)
            {
                return Restore(kind, settings.SeniorPwdDiscountRate);
            }

            if (promoRate <= 0 || promoRate > settings.MaxPromoDiscountRate)
            {
                throw new BusinessRuleException("The promo discount must be more than 0% and at most "
                    + settings.MaxPromoDiscountRate.ToString("0.##") + "%.");
            }
            return new PromoDiscount(promoRate);
        }

        /// <summary>Rebuilds the discount of a saved order with the rate it was saved with.</summary>
        public static DiscountPolicy Restore(DiscountKind kind, decimal rate)
        {
            switch (kind)
            {
                case DiscountKind.SeniorCitizen: return new SeniorCitizenDiscount(rate);
                case DiscountKind.Pwd: return new PwdDiscount(rate);
                case DiscountKind.Promo: return new PromoDiscount(rate);
                default: return new NoDiscount();
            }
        }
    }

    public class NoDiscount : DiscountPolicy
    {
        public override DiscountKind Kind => DiscountKind.None;
        public override decimal Rate => 0m;

        public override decimal Calculate(decimal subtotal)
        {
            return 0m;
        }
    }

    public abstract class PercentageDiscount : DiscountPolicy
    {
        private readonly decimal rate;

        protected PercentageDiscount(decimal rate)
        {
            InputValidator.RequirePercentage(rate, "The discount");
            this.rate = rate;
        }

        public override decimal Rate => rate;

        public override decimal Calculate(decimal subtotal)
        {
            return Money.Round(subtotal * rate / 100m);
        }
    }

    public class SeniorCitizenDiscount : PercentageDiscount
    {
        public SeniorCitizenDiscount(decimal rate) : base(rate)
        {
        }

        public override DiscountKind Kind => DiscountKind.SeniorCitizen;
    }

    public class PwdDiscount : PercentageDiscount
    {
        public PwdDiscount(decimal rate) : base(rate)
        {
        }

        public override DiscountKind Kind => DiscountKind.Pwd;
    }

    public class PromoDiscount : PercentageDiscount
    {
        public PromoDiscount(decimal rate) : base(rate)
        {
        }

        public override DiscountKind Kind => DiscountKind.Promo;
    }
}
