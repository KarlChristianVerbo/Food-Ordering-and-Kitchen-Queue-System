using System;
using Food_Ordering_and_Kitchen_Queue_System.Models;

namespace Food_Ordering_and_Kitchen_Queue_System.Helpers
{
    public static class InputValidator
    {
        /// <summary>Returns the trimmed text, or stops when it is empty or too long.</summary>
        public static string RequireText(string value, string fieldName, int maxLength)
        {
            string text = LimitText(value, fieldName, maxLength);
            if (text.Length == 0)
            {
                throw new BusinessRuleException(fieldName + " is required.");
            }
            return text;
        }

        /// <summary>Returns the trimmed text, which may be empty.</summary>
        public static string LimitText(string value, string fieldName, int maxLength)
        {
            string text = (value ?? string.Empty).Trim();
            if (text.Length > maxLength)
            {
                throw new BusinessRuleException(fieldName + " can only have up to " + maxLength + " characters.");
            }
            return text;
        }

        public static void RequirePositive(decimal value, string fieldName)
        {
            if (value <= 0)
            {
                throw new BusinessRuleException(fieldName + " must be more than zero.");
            }
        }

        public static void RequireNotNegative(decimal value, string fieldName)
        {
            if (value < 0)
            {
                throw new BusinessRuleException(fieldName + " cannot be negative.");
            }
        }

        public static void RequirePercentage(decimal value, string fieldName)
        {
            if (value < 0 || value > 100)
            {
                throw new BusinessRuleException(fieldName + " must be from 0% to 100%.");
            }
        }

        public static void RequireDateRange(DateTime from, DateTime to)
        {
            if (from.Date > to.Date)
            {
                throw new BusinessRuleException("The 'From' date must not be later than the 'To' date.");
            }
        }
    }
}
