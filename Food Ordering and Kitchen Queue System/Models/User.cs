using System;

namespace Food_Ordering_and_Kitchen_Queue_System.Models
{
    public abstract class User
    {
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public bool IsActive { get; set; }
        public DateTime DateCreated { get; set; }

        public abstract UserRole Role { get; }
    }
}
