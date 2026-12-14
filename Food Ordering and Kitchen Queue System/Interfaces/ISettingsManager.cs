using System.Collections.Generic;
using Food_Ordering_and_Kitchen_Queue_System.Models;

namespace Food_Ordering_and_Kitchen_Queue_System.Interfaces
{
    public interface ISettingsManager
    {
        SystemSettings GetSettings();
        void SaveSettings(User user, SystemSettings settings, ICollection<int> enabledPaymentMethodIds);
        List<PaymentMethod> GetPaymentMethods(bool enabledOnly);
        void AddPaymentMethod(User user, string name);
    }
}
