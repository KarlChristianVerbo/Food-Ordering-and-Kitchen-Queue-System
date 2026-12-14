namespace Food_Ordering_and_Kitchen_Queue_System.Models
{
    public enum UserRole
    {
        Admin,
        Cashier,
        KitchenStaff
    }

    public enum Permission
    {
        ManageUsers,
        ManageMenu,
        ManageSettings,
        ViewReports,
        ApproveRefunds,
        ManageOrders,
        RecordPayments,
        RequestRefunds,
        UpdatePreparation,
        CompleteOrders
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

    public enum DiscountKind
    {
        None,
        SeniorCitizen,
        Pwd,
        Promo
    }

    public enum RefundType
    {
        VoidOrder,
        VoidItem,
        Refund
    }

    public enum RefundStatus
    {
        Pending,
        Approved,
        Rejected
    }

    public enum ActivityType
    {
        Login,
        Order,
        Payment,
        VoidRefund,
        Menu,
        Settings,
        Users
    }
}
