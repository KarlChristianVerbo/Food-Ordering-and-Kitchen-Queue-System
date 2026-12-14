namespace Food_Ordering_and_Kitchen_Queue_System.Models
{
    public class Cashier : User
    {
        public override UserRole Role => UserRole.Cashier;

        public override bool CanPerform(Permission permission)
        {
            switch (permission)
            {
                case Permission.ManageOrders:
                case Permission.RecordPayments:
                case Permission.RequestRefunds:
                case Permission.CompleteOrders:
                    return true;
                default:
                    return false;
            }
        }
    }
}
