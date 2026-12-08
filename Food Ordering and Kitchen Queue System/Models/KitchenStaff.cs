using System;

namespace Food_Ordering_and_Kitchen_Queue_System.Models
{
    public class KitchenStaff : User
    {
        public override UserRole Role => UserRole.KitchenStaff;
    }
}
