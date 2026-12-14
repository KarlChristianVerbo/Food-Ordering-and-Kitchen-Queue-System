namespace Food_Ordering_and_Kitchen_Queue_System.Models
{
    public class Admin : User
    {
        public override UserRole Role => UserRole.Admin;

        public override bool CanPerform(Permission permission)
        {
            return true;
        }
    }
}
