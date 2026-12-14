using System;
using System.Linq;
using System.Windows.Forms;
using Food_Ordering_and_Kitchen_Queue_System.Helpers;
using Food_Ordering_and_Kitchen_Queue_System.Models;
using Food_Ordering_and_Kitchen_Queue_System.Services;
using Food_Ordering_and_Kitchen_Queue_System.UI;

namespace Food_Ordering_and_Kitchen_Queue_System
{
    public partial class FrmPayment : Form
    {
        private readonly AppServices services;
        private readonly User currentUser;
        private readonly Order order;
        private readonly Action saveOrder;

        /// <param name="services">The managers.</param>
        /// <param name="currentUser">The cashier who receives the payment.</param>
        /// <param name="order">The order to pay.</param>
        /// <param name="saveOrder">Sends the order to the kitchen first. Null when it was already sent.</param>
        public FrmPayment(AppServices services, User currentUser, Order order, Action saveOrder)
        {
            InitializeComponent();
            this.services = services;
            this.currentUser = currentUser;
            this.order = order;
            this.saveOrder = saveOrder;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            lblPayOrderNo.Text = order.OrderNumber ?? "NEW";
            lblAmountDue.Text = Money.Format(order.Totals.Total);
            Ui.Run(this, () => Ui.SetOptions(cboPaymentMethod, services.Settings.GetPaymentMethods(true)
                .Select(method => new Option<PaymentMethod>(method.Name, method))));
            UpdateFields();

            numAmountTendered.Select();
            numAmountTendered.Select(0, numAmountTendered.Text.Length);
        }

        private PaymentMethod SelectedMethod => Ui.GetValue<PaymentMethod>(cboPaymentMethod);

        private void UpdateFields()
        {
            if (SelectedMethod == null)
            {
                return;
            }

            // Non-cash payments are always the exact amount.
            bool isCash = SelectedMethod.IsCash;
            numAmountTendered.Enabled = isCash;
            txtReferenceNo.Enabled = !isCash;
            if (isCash)
            {
                txtReferenceNo.Clear();
            }
            else
            {
                numAmountTendered.Value = order.Totals.Total;
            }
            UpdateChange();
        }

        private void UpdateChange()
        {
            if (SelectedMethod != null)
            {
                lblChange.Text = Money.Format(SelectedMethod.CalculateChange(order.Totals.Total, numAmountTendered.Value));
            }
        }

        private void btnConfirmPayment_Click(object sender, EventArgs e)
        {
            bool isPaid = Ui.Run(this, () =>
            {
                if (SelectedMethod == null)
                {
                    throw new BusinessRuleException("Please choose a payment method.");
                }

                // Check the payment before the order goes to the kitchen.
                SelectedMethod.Validate(order.Totals.Total, numAmountTendered.Value, txtReferenceNo.Text);
                saveOrder?.Invoke();
                services.Payments.RecordPayment(currentUser, order.OrderId, SelectedMethod.PaymentMethodId,
                    numAmountTendered.Value, txtReferenceNo.Text);
            });
            if (!isPaid)
            {
                return;
            }

            if (chkPrintReceipt.Checked)
            {
                Ui.Run(this, () => FrmReceiptPreview.ShowReceipt(this, services, order.OrderId));
            }
            else
            {
                Ui.ShowInfo(this, "Order " + order.OrderNumber + " is paid.\nChange: " + lblChange.Text);
            }
            DialogResult = DialogResult.OK;
        }

        private void cboPaymentMethod_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateFields();
        }

        private void numAmountTendered_ValueChanged(object sender, EventArgs e)
        {
            UpdateChange();
        }

        /// <summary>Shows the change while the cashier is still typing.</summary>
        private void numAmountTendered_KeyUp(object sender, KeyEventArgs e)
        {
            decimal amount;
            if (SelectedMethod != null && decimal.TryParse(numAmountTendered.Text, out amount))
            {
                lblChange.Text = Money.Format(SelectedMethod.CalculateChange(order.Totals.Total, amount));
            }
        }
    }
}
