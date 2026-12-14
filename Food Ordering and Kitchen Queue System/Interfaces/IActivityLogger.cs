using System;
using System.Collections.Generic;
using Food_Ordering_and_Kitchen_Queue_System.Models;

namespace Food_Ordering_and_Kitchen_Queue_System.Interfaces
{
    public interface IActivityLogger
    {
        void Log(IDbSession session, User user, ActivityType action, string details);
        List<ActivityRecord> GetRecords(DateTime from, DateTime to, int? userId, ActivityType? action);
    }
}
