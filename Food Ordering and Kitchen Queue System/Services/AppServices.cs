using Food_Ordering_and_Kitchen_Queue_System.DBContext;
using Food_Ordering_and_Kitchen_Queue_System.Helpers;
using Food_Ordering_and_Kitchen_Queue_System.Interfaces;

namespace Food_Ordering_and_Kitchen_Queue_System.Services
{
    /// <summary>
    /// Creates the managers once and gives them to the screens. This is the only place that
    /// names the real classes; everything else only knows the interfaces.
    /// </summary>
    public class AppServices
    {
        public AppServices(string connectionString)
        {
            IDatabase database = new DatabaseContext(connectionString);
            IOrderRepository orders = new OrderRepository();
            IOrderCalculator calculator = new OrderCalculator();

            Activity = new ActivityLogger(database);
            IOrderStatusChanger statusChanger = new OrderStatusChanger(Activity);

            Calculator = calculator;
            ReceiptFormatter = new ReceiptFormatter();
            Settings = new SettingsManager(database, Activity);
            Users = new UserManager(database, Activity, new PasswordHasher());
            Menu = new MenuManager(database, Activity);
            Orders = new OrderManager(database, orders, statusChanger, calculator, Settings, Activity);
            KitchenQueue = new KitchenQueueManager(database, orders, statusChanger);
            Payments = new PaymentManager(database, orders, statusChanger, calculator, Settings, Activity);
            Reports = new ReportManager(database);
        }

        public IActivityLogger Activity { get; }
        public IOrderCalculator Calculator { get; }
        public IReceiptFormatter ReceiptFormatter { get; }
        public ISettingsManager Settings { get; }
        public IUserManager Users { get; }
        public IMenuManager Menu { get; }
        public IOrderManager Orders { get; }
        public IKitchenQueueManager KitchenQueue { get; }
        public IPaymentManager Payments { get; }
        public IReportManager Reports { get; }
    }
}
