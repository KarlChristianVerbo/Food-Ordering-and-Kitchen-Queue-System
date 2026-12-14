using Food_Ordering_and_Kitchen_Queue_System.Models;

namespace Food_Ordering_and_Kitchen_Queue_System.Interfaces
{
    public interface IReceiptFormatter
    {
        string Format(Receipt receipt, SystemSettings settings);
    }
}
