using System.Collections.Generic;
using Food_Ordering_and_Kitchen_Queue_System.Models;

namespace Food_Ordering_and_Kitchen_Queue_System.Interfaces
{
    public interface IOrderCalculator
    {
        OrderTotals Calculate(IEnumerable<OrderItem> items, DiscountPolicy discount, PricingRules pricing);
    }
}
