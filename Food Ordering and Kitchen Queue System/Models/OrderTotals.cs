namespace Food_Ordering_and_Kitchen_Queue_System.Models
{
    /// <summary>The rates an order is computed with. They stay with the order once it is saved.</summary>
    public class PricingRules
    {
        public PricingRules(decimal taxRate, decimal serviceChargeRate, bool pricesIncludeTax)
        {
            TaxRate = taxRate;
            ServiceChargeRate = serviceChargeRate;
            PricesIncludeTax = pricesIncludeTax;
        }

        public decimal TaxRate { get; }
        public decimal ServiceChargeRate { get; }
        public bool PricesIncludeTax { get; }
    }

    /// <summary>The computed amounts of an order. They can only be set together.</summary>
    public class OrderTotals
    {
        public OrderTotals(decimal subtotal, decimal discount, decimal serviceCharge, decimal tax, decimal total)
        {
            Subtotal = subtotal;
            Discount = discount;
            ServiceCharge = serviceCharge;
            Tax = tax;
            Total = total;
        }

        public decimal Subtotal { get; }
        public decimal Discount { get; }
        public decimal ServiceCharge { get; }
        public decimal Tax { get; }
        public decimal Total { get; }
    }
}
