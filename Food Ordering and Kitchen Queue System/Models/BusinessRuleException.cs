using System;

namespace Food_Ordering_and_Kitchen_Queue_System.Models
{
    /// <summary>
    /// Thrown when an action breaks a rule of the system (invalid quantity, wrong status, ...).
    /// The message is written for the user, so the screens show it as is.
    /// </summary>
    public class BusinessRuleException : Exception
    {
        public BusinessRuleException(string message) : base(message)
        {
        }
    }
}
