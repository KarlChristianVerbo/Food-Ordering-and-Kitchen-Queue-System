using System;
using Food_Ordering_and_Kitchen_Queue_System.Models;

namespace Food_Ordering_and_Kitchen_Queue_System.Helpers
{
    /// <summary>How values are written on the screen.</summary>
    public static class DisplayText
    {
        public static string ToDisplay(this Enum value)
        {
            switch (value)
            {
                case UserRole.Admin: return "Admin / Manager";
                case UserRole.Cashier: return "Cashier / Order Staff";
                case UserRole.KitchenStaff: return "Kitchen Staff";
                case OrderType.DineIn: return "Dine-in";
                case OrderStatus.ServedOrPickedUp: return "Served / Picked Up";
                case ModifierType.AddOn: return "Add-on";
                case DiscountKind.SeniorCitizen: return "Senior Citizen";
                case DiscountKind.Pwd: return "PWD";
                case RefundType.VoidOrder: return "Void Order";
                case RefundType.VoidItem: return "Void Item";
                case ActivityType.VoidRefund: return "Void / Refund";
                default: return value.ToString();
            }
        }

        public static string ToClock(this TimeSpan value)
        {
            return value.TotalHours >= 1
                ? (int)value.TotalHours + ":" + value.ToString(@"mm\:ss")
                : value.ToString(@"mm\:ss");
        }

        public static string ToTimeText(this DateTime? value)
        {
            return value == null ? "-" : value.Value.ToString("hh:mm tt");
        }

        public static string ToDateTimeText(this DateTime value)
        {
            return value.ToString("MM/dd/yyyy hh:mm tt");
        }
    }
}
