namespace Food_Ordering_and_Kitchen_Queue_System.Models
{
    /// <summary>
    /// How a customer pays. Cash and non-cash payments are checked differently, so each
    /// one has its own class.
    /// </summary>
    public abstract class PaymentMethod
    {
        public int PaymentMethodId { get; set; }
        public string Name { get; set; }
        public bool IsEnabled { get; set; }

        public abstract bool IsCash { get; }

        /// <summary>Stops the payment when the amount or reference number is not valid.</summary>
        public abstract void Validate(decimal amountDue, decimal amountTendered, string referenceNumber);

        public virtual decimal CalculateChange(decimal amountDue, decimal amountTendered)
        {
            return 0m;
        }

        public static PaymentMethod Create(bool isCash)
        {
            return isCash ? (PaymentMethod)new CashPaymentMethod() : new NonCashPaymentMethod();
        }

        public override string ToString()
        {
            return Name;
        }
    }

    public class CashPaymentMethod : PaymentMethod
    {
        public override bool IsCash => true;

        public override void Validate(decimal amountDue, decimal amountTendered, string referenceNumber)
        {
            if (amountTendered < amountDue)
            {
                throw new BusinessRuleException("The amount tendered is less than the amount due.");
            }
        }

        public override decimal CalculateChange(decimal amountDue, decimal amountTendered)
        {
            return amountTendered > amountDue ? amountTendered - amountDue : 0m;
        }
    }

    public class NonCashPaymentMethod : PaymentMethod
    {
        public override bool IsCash => false;

        public override void Validate(decimal amountDue, decimal amountTendered, string referenceNumber)
        {
            if (amountTendered != amountDue)
            {
                throw new BusinessRuleException(Name + " payments must be equal to the amount due.");
            }
            if (string.IsNullOrWhiteSpace(referenceNumber))
            {
                throw new BusinessRuleException("Please enter the reference number of the " + Name + " payment.");
            }
        }
    }
}
