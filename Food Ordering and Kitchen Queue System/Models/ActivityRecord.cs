using System;

namespace Food_Ordering_and_Kitchen_Queue_System.Models
{
    public class ActivityRecord
    {
        public int ActivityId { get; set; }
        public DateTime LoggedAt { get; set; }
        public string UserName { get; set; }
        public UserRole Role { get; set; }
        public ActivityType Action { get; set; }
        public string Details { get; set; }
    }
}
