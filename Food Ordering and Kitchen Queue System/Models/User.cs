using System;
using System.Linq;

namespace Food_Ordering_and_Kitchen_Queue_System.Models
{
    /// <summary>
    /// Base class of all accounts. Each role decides for itself what it may do.
    /// </summary>
    public abstract class User
    {
        public int UserId { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }

        /// <summary>The name as it is said: "Juan Santos Dela Cruz". Saved in Users.FullName.</summary>
        public string FullName => JoinNames(FirstName, MiddleName, LastName);

        /// <summary>The name for lists, last name first: "Dela Cruz, Juan Santos".</summary>
        public string ListName
        {
            get
            {
                string givenNames = JoinNames(FirstName, MiddleName);
                return string.IsNullOrWhiteSpace(LastName) ? givenNames : LastName.Trim() + ", " + givenNames;
            }
        }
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

        private static string JoinNames(params string[] names)
        {
            return string.Join(" ", Array.FindAll(names, name => !string.IsNullOrWhiteSpace(name))
                .Select(name => name.Trim()));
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
