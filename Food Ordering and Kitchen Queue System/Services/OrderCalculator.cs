using System.Collections.Generic;
using System.Linq;
using Food_Ordering_and_Kitchen_Queue_System.Helpers;
using Food_Ordering_and_Kitchen_Queue_System.Interfaces;
using Food_Ordering_and_Kitchen_Queue_System.Models;

namespace Food_Ordering_and_Kitchen_Queue_System.Services
{
    /// <summary>
    /// Subtotal  = price of the items that are not cancelled
    /// Net       = subtotal - discount
    /// Tax       = part of the net (tax-inclusive prices) or added on top of it
    /// Total     = net + service charge + tax that is not yet in the price
    /// </summary>
    public class OrderCalculator : IOrderCalculator
    {
        public OrderTotals Calculate(IEnumerable<OrderItem> items, DiscountPolicy discount, PricingRules pricing)
        {
            decimal subtotal = Money.Round(items.Where(item => !item.IsCancelled).Sum(item => item.LineTotal));
            decimal discountAmount = discount.Calculate(subtotal);
            decimal net = subtotal - discountAmount;
            decimal serviceCharge = Money.Round(net * pricing.ServiceChargeRate / 100m);

            if (pricing.PricesIncludeTax)
            {
                decimal includedTax = net - Money.Round(net / (1 + pricing.TaxRate / 100m));
                return new OrderTotals(subtotal, discountAmount, serviceCharge, includedTax, net + serviceCharge);
            }

            decimal addedTax = Money.Round(net * pricing.TaxRate / 100m);
            return new OrderTotals(subtotal, discountAmount, serviceCharge, addedTax, net + serviceCharge + addedTax);
        }
    }
}
