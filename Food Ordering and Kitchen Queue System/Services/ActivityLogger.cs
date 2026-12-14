using System;
using System.Collections.Generic;
using Food_Ordering_and_Kitchen_Queue_System.DBContext;
using Food_Ordering_and_Kitchen_Queue_System.Interfaces;
using Food_Ordering_and_Kitchen_Queue_System.Models;

namespace Food_Ordering_and_Kitchen_Queue_System.Services
{
    /// <summary>Keeps the record of who did what, and when.</summary>
    public class ActivityLogger : IActivityLogger
    {
        private const int MaxDetailsLength = 500;

        private readonly IDatabase database;

        public ActivityLogger(IDatabase database)
        {
            this.database = database;
        }

        public void Log(IDbSession session, User user, ActivityType action, string details)
        {
            if (details.Length > MaxDetailsLength)
            {
                details = details.Substring(0, MaxDetailsLength - 3) + "...";
            }

            session.Execute(
                "INSERT INTO ActivityRecords (UserId, Action, Details, LoggedAt) VALUES (@UserId, @Action, @Details, @Now)",
                new { user.UserId, Action = action, Details = details, DateTime.Now });
        }

        public List<ActivityRecord> GetRecords(DateTime from, DateTime to, int? userId, ActivityType? action)
        {
            return database.Query(
                @"SELECT a.ActivityId, a.LoggedAt, u.FullName, u.Role, a.Action, a.Details
                  FROM ActivityRecords a
                  JOIN Users u ON u.UserId = a.UserId
                  WHERE a.LoggedAt >= @From AND a.LoggedAt < @To
                    AND (@UserId IS NULL OR a.UserId = @UserId)
                    AND (@Action IS NULL OR a.Action = @Action)
                  ORDER BY a.ActivityId DESC",
                row => new ActivityRecord
                {
                    ActivityId = row.Get<int>("ActivityId"),
                    LoggedAt = row.Get<DateTime>("LoggedAt"),
                    UserName = row.Get<string>("FullName"),
                    Role = row.Get<UserRole>("Role"),
                    Action = row.Get<ActivityType>("Action"),
                    Details = row.Get<string>("Details")
                },
                new { From = from.Date, To = to.Date.AddDays(1), UserId = userId, Action = action });
        }
    }
}
