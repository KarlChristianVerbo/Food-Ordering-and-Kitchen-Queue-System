namespace Food_Ordering_and_Kitchen_Queue_System.Models
{
    /// <summary>The values the manager can change in Service Settings.</summary>
    public class SystemSettings
    {
        public decimal TaxRate { get; set; }
        public decimal ServiceChargeRate { get; set; }
        public decimal SeniorPwdDiscountRate { get; set; }
        public decimal MaxPromoDiscountRate { get; set; }
        public bool PricesIncludeTax { get; set; }
        public int LateThresholdMinutes { get; set; }
        public OrderStatus EditAllowedUntil { get; set; }
        public int MaxQuantityPerItem { get; set; }
        public bool ConfirmBeforeCancel { get; set; }
        public bool RequireManagerApproval { get; set; }
        public string StoreName { get; set; }
        public string StoreAddress { get; set; }
        public string ReceiptFooter { get; set; }

        public PricingRules CreatePricingRules()
        {
            return new PricingRules(TaxRate, ServiceChargeRate, PricesIncludeTax);
        }
    }
}
