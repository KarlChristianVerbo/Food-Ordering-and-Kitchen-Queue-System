using System;

namespace Food_Ordering_and_Kitchen_Queue_System.Models
{
    public class Cashier : User
    {
        public override UserRole Role => UserRole.Cashier;
    }
}
