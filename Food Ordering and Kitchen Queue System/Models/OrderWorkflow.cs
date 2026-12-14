namespace Food_Ordering_and_Kitchen_Queue_System.Models
{
    /// <summary>
    /// The only place that knows which status may follow another:
    /// New, Accepted, Preparing, Ready, Served / Picked Up, or Cancelled before it is served.
    /// </summary>
    public static class OrderWorkflow
    {
        public static bool CanMove(OrderStatus from, OrderStatus to)
        {
            if (to == OrderStatus.Cancelled)
            {
                return IsActive(from);
            }

            return IsActive(from) && (int)to == (int)from + 1;
        }

        public static bool IsActive(OrderStatus status)
        {
            return status != OrderStatus.ServedOrPickedUp && status != OrderStatus.Cancelled;
        }

        /// <param name="lastEditableStatus">The "Allow item changes until" setting.</param>
        public static bool CanEdit(OrderStatus status, OrderStatus lastEditableStatus)
        {
            return status < OrderStatus.Preparing && status <= lastEditableStatus;
        }
    }
}
