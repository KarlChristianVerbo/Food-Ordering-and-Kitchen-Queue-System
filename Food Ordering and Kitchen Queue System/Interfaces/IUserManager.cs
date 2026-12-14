using System.Collections.Generic;
using Food_Ordering_and_Kitchen_Queue_System.Models;

namespace Food_Ordering_and_Kitchen_Queue_System.Interfaces
{
    public interface IUserManager
    {
        User Login(string username, string password);
        User AuthenticateManager(string username, string password);
        List<User> GetUsers(string search, UserRole? role);
        void AddUser(User currentUser, User newUser, string password);
        void UpdateUser(User currentUser, User changedUser, string newPassword);
        void SetActive(User currentUser, int userId, bool isActive);
    }
}
