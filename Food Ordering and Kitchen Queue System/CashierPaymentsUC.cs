using System;
using System.Linq;
using System.Windows.Forms;
using Food_Ordering_and_Kitchen_Queue_System.Helpers;
using Food_Ordering_and_Kitchen_Queue_System.Models;
using Food_Ordering_and_Kitchen_Queue_System.UI;

namespace Food_Ordering_and_Kitchen_Queue_System
{
    public partial class CashierPaymentsUC : PageBase
    {
        private readonly GridBinder<Payment> payments;
        private readonly GridBinder<Refund> refunds;

        public CashierPaymentsUC()
        {
            InitializeComponent();

            payments = new GridBinder<Payment>(dgvPayments, payment => payment.PaymentId, payment => new object[]
            {
                payment.OrderNumber, payment.ReceiptNumber, payment.MethodName, Money.Format(payment.AmountDue),
                Money.Format(payment.AmountTendered), Money.Format(payment.Change), payment.ReceivedByName,
                payment.PaidAt.ToDateTimeText()
            }) { SelectFirst = true };

            refunds = new GridBinder<Refund>(dgvRefunds, refund => refund.RefundId, refund => new object[]
            {
                refund.OrderNumber, refund.Type.ToDisplay(), Money.Format(refund.Amount), refund.Reason,
                refund.ApprovedByName ?? "-", refund.Status.ToDisplay(), refund.RequestedAt.ToDateTimeText()
            });
        }

        public override void LoadPage()
        {
            Ui.SetOptions(cboPaymentMethodFilter, new[] { new Option<int?>("All Methods", null) }
                .Concat(Services.Settings.GetPaymentMethods(false)
                    .Select(method => new Option<int?>(method.Name, method.PaymentMethodId))));
            LoadPayments();
        }

        public override void AutoRefresh()
        {
            LoadPayments();
        }

        private void LoadPayments()
        {
            var filter = new PaymentFilter
            {
                OrderNumber = txtPaymentSearch.Text,
                PaymentMethodId = Ui.GetValue<int?>(cboPaymentMethodFilter),

                // A searched order must be found even if it is from another day.
                Date = txtPaymentSearch.Text.Trim().Length > 0 ? (DateTime?)null : dtpPaymentDate.Value
            };
            payments.Fill(Services.Payments.GetPayments(filter));
            refunds.Fill(Services.Payments.GetRefunds(filter));
        }

        private void btnRecordPayment_Click(object sender, EventArgs e)
        {
            Run(() =>
            {
                using (var picker = new FrmUnpaidOrders(Services))
                {
                    if (picker.ShowDialog(FindForm()) != DialogResult.OK)
                    {
                        return;
                    }
                    using (var paymentForm = new FrmPayment(Services, CurrentUser, picker.SelectedOrder, null))
                    {
                        paymentForm.ShowDialog(FindForm());
                    }
                }
                LoadPayments();
            });
        }

        private void btnPrintReceipt_Click(object sender, EventArgs e)
        {
            Run(() =>
            {
                if (payments.Selected == null)
                {
                    throw new BusinessRuleException("Please select a payment from the list.");
                }
                FrmReceiptPreview.ShowReceipt(FindForm(), Services, payments.Selected.OrderId);
            });
        }

        private void btnRequestVoidRefund_Click(object sender, EventArgs e)
        {
            Run(() =>
            {
                using (var authForm = new FrmManagerAuth(Services, CurrentUser, payments.Selected?.OrderNumber))
                {
                    authForm.ShowDialog(FindForm());
                }
                LoadPayments();
            });
        }

        private void btnRefreshPayments_Click(object sender, EventArgs e)
        {
            txtPaymentSearch.Clear();
            cboPaymentMethodFilter.SelectedIndex = 0;
            dtpPaymentDate.Value = DateTime.Today;
            Run(LoadPayments);
        }

        private void Filter_Changed(object sender, EventArgs e)
        {
            Run(LoadPayments);
        }

        private void txtPaymentSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                Run(LoadPayments);
            }
        }
    }
}
