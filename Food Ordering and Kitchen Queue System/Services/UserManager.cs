using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Food_Ordering_and_Kitchen_Queue_System.DBContext;
using Food_Ordering_and_Kitchen_Queue_System.Helpers;
using Food_Ordering_and_Kitchen_Queue_System.Interfaces;
using Food_Ordering_and_Kitchen_Queue_System.Models;

namespace Food_Ordering_and_Kitchen_Queue_System.Services
{
    public class UserManager : IUserManager
    {
        private const int MinPasswordLength = 6;
        private const string SelectUsers =
            "SELECT UserId, FullName, Username, PasswordHash, Role, IsActive, DateCreated FROM Users ";

        private readonly IDatabase database;
        private readonly IActivityLogger logger;
        private readonly IPasswordHasher passwordHasher;

        public UserManager(IDatabase database, IActivityLogger logger, IPasswordHasher passwordHasher)
        {
            this.database = database;
            this.logger = logger;
            this.passwordHasher = passwordHasher;
        }

        public User Login(string username, string password)
        {
            User user = Authenticate(username, password);
            logger.Log(database, user, ActivityType.Login, "Signed in");
            return user;
        }

        public User AuthenticateManager(string username, string password)
        {
            User manager = Authenticate(username, password);
            if (!manager.CanPerform(Permission.ApproveRefunds))
            {
                throw new BusinessRuleException("Only a manager account can authorize this.");
            }
            return manager;
        }

        public List<User> GetUsers(string search, UserRole? role)
        {
            return database.Query(
                SelectUsers + @"WHERE (@Search = '' OR LOCATE(@Search, FullName) > 0 OR LOCATE(@Search, Username) > 0)
                                  AND (@Role IS NULL OR Role = @Role)
                                ORDER BY UserId",
                MapUser,
                new { Search = (search ?? string.Empty).Trim(), Role = role });
        }

        public void AddUser(User currentUser, User newUser, string password)
        {
            currentUser.Demand(Permission.ManageUsers);
            Validate(newUser);
            ValidatePassword(password);

            database.InTransaction(session =>
            {
                session.Execute(
                    @"INSERT INTO Users (FullName, Username, PasswordHash, Role, IsActive, DateCreated)
                      VALUES (@FullName, @Username, @PasswordHash, @Role, @IsActive, @Now)",
                    new
                    {
                        newUser.FullName,
                        newUser.Username,
                        PasswordHash = passwordHasher.Hash(password),
                        newUser.Role,
                        newUser.IsActive,
                        DateTime.Now
                    });
                logger.Log(session, currentUser, ActivityType.Users,
                    "Added " + newUser.Role.ToDisplay() + " account " + newUser.Username);
            });
        }

        public void UpdateUser(User currentUser, User changedUser, string newPassword)
        {
            currentUser.Demand(Permission.ManageUsers);
            Validate(changedUser);

            bool changePassword = !string.IsNullOrEmpty(newPassword);
            if (changePassword)
            {
                ValidatePassword(newPassword);
            }
            if (changedUser.UserId == currentUser.UserId && (!changedUser.IsActive || changedUser.Role != currentUser.Role))
            {
                throw new BusinessRuleException("You cannot deactivate your own account or change its role.");
            }

            database.InTransaction(session =>
            {
                session.Execute(
                    @"UPDATE Users
                      SET FullName = @FullName, Username = @Username, Role = @Role, IsActive = @IsActive,
                          PasswordHash = IFNULL(@PasswordHash, PasswordHash)
                      WHERE UserId = @UserId",
                    new
                    {
                        changedUser.UserId,
                        changedUser.FullName,
                        changedUser.Username,
                        changedUser.Role,
                        changedUser.IsActive,
                        PasswordHash = changePassword ? passwordHasher.Hash(newPassword) : null
                    });
                logger.Log(session, currentUser, ActivityType.Users,
                    "Updated account " + changedUser.Username + (changePassword ? " and changed its password" : string.Empty));
            });
        }

        public void SetActive(User currentUser, int userId, bool isActive)
        {
            currentUser.Demand(Permission.ManageUsers);
            if (userId == currentUser.UserId)
            {
                throw new BusinessRuleException("You cannot deactivate your own account.");
            }

            database.InTransaction(session =>
            {
                session.Execute("UPDATE Users SET IsActive = @IsActive WHERE UserId = @UserId",
                    new { IsActive = isActive, UserId = userId });
                string username = session.Scalar<string>("SELECT Username FROM Users WHERE UserId = @UserId", new { UserId = userId });
                logger.Log(session, currentUser, ActivityType.Users,
                    (isActive ? "Activated account " : "Deactivated account ") + username);
            });
        }

        private User Authenticate(string username, string password)
        {
            User user = database.Query(SelectUsers + "WHERE Username = @Username", MapUser,
                new { Username = (username ?? string.Empty).Trim() }).FirstOrDefault();

            if (user == null || !passwordHasher.Verify(password ?? string.Empty, user.PasswordHash))
            {
                throw new BusinessRuleException("Invalid username or password.");
            }
            if (!user.IsActive)
            {
                throw new BusinessRuleException("This account is deactivated.");
            }
            return user;
        }

        private void Validate(User user)
        {
            user.FullName = InputValidator.RequireText(user.FullName, "The full name", 100);
            user.Username = InputValidator.RequireText(user.Username, "The username", 50);

            int sameUsername = database.Scalar<int>(
                "SELECT COUNT(*) FROM Users WHERE Username = @Username AND UserId <> @UserId",
                new { user.Username, user.UserId });
            if (sameUsername > 0)
            {
                throw new BusinessRuleException("The username '" + user.Username + "' is already taken.");
            }
        }

        private static void ValidatePassword(string password)
        {
            if (password == null || password.Length < MinPasswordLength)
            {
                throw new BusinessRuleException("The password must have at least " + MinPasswordLength + " characters.");
            }
        }

        private static User MapUser(IDataRecord row)
        {
            User user = User.Create(row.Get<UserRole>("Role"));
            user.UserId = row.Get<int>("UserId");
            user.FullName = row.Get<string>("FullName");
            user.Username = row.Get<string>("Username");
            user.PasswordHash = row.Get<string>("PasswordHash");
            user.IsActive = row.Get<bool>("IsActive");
            user.DateCreated = row.Get<DateTime>("DateCreated");
            return user;
        }
    }
}
