using System;

namespace Food_Ordering_and_Kitchen_Queue_System.Models
{
    /// <summary>
    /// Base class of all accounts. Each role decides for itself what it may do.
    /// </summary>
    public abstract class User
    {
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public bool IsActive { get; set; }
        public DateTime DateCreated { get; set; }

        public abstract UserRole Role { get; }

        public abstract bool CanPerform(Permission permission);

        /// <summary>Stops the action when this account is not allowed to do it.</summary>
        public void Demand(Permission permission)
        {
            if (!IsActive || !CanPerform(permission))
            {
                throw new BusinessRuleException("Your account is not allowed to do this action.");
            }
        }

        public static User Create(UserRole role)
        {
            switch (role)
            {
                case UserRole.Admin: return new Admin();
                case UserRole.Cashier: return new Cashier();
                case UserRole.KitchenStaff: return new KitchenStaff();
                default: throw new ArgumentOutOfRangeException(nameof(role));
            }
        }
    }
}
