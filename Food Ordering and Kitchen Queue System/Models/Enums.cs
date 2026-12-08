using System;

namespace Food_Ordering_and_Kitchen_Queue_System.Models
{
    public enum UserRole
    {
        Admin,
        Cashier,
        KitchenStaff
    }

    public enum OrderType
    {
        DineIn,
        Takeout,
        Pickup
    }

    public enum OrderStatus
    {
        New,
        Accepted,
        Preparing,
        Ready,
        ServedOrPickedUp,
        Cancelled
    }

    public enum ModifierType
    {
        Size,
        AddOn,
        Option
    }
}
