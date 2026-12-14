using System;
using System.Linq;
using System.Windows.Forms;
using Food_Ordering_and_Kitchen_Queue_System.Helpers;
using Food_Ordering_and_Kitchen_Queue_System.Models;
using Food_Ordering_and_Kitchen_Queue_System.Services;
using Food_Ordering_and_Kitchen_Queue_System.UI;

namespace Food_Ordering_and_Kitchen_Queue_System
{
    /// <summary>
    /// Voids or refunds an order. With the manager's username and password it is done right
    /// away. Without them it is sent to the manager as a request.
    /// </summary>
    public partial class FrmManagerAuth : Form
    {
        private readonly AppServices services;
        private readonly User currentUser;
        private Order order;

        public FrmManagerAuth(AppServices services, User currentUser, string orderNumber)
        {
            InitializeComponent();
            this.services = services;
            this.currentUser = currentUser;
            txtAuthOrderNo.Text = orderNumber;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            Ui.SetEnumOptions<RefundType>(cboAuthAction);
            LoadOrder();
        }

        private void LoadOrder()
        {
            order = null;
            lblAuthError.Text = string.Empty;
            if (txtAuthOrderNo.Text.Trim().Length > 0)
            {
                try
                {
                    order = services.Orders.FindByNumber(txtAuthOrderNo.Text);
                    Ui.SetValue(cboAuthAction, order.IsPaid ? RefundType.Refund : RefundType.VoidOrder);
                }
                catch (BusinessRuleException error)
                {
                    lblAuthError.Text = error.Message;
                }
            }

            Ui.SetOptions(cboAuthItem, order == null
                ? Enumerable.Empty<Option<OrderItem>>()
                : order.ActiveItems.Select(item => new Option<OrderItem>(item.ToString(), item)));
            UpdateFields();
        }

        private void UpdateFields()
        {
            RefundType type = Ui.GetValue<RefundType>(cboAuthAction);
            cboAuthItem.Enabled = type == RefundType.VoidItem;
            numAuthAmount.Enabled = type == RefundType.Refund;
            numAuthAmount.Value = order == null ? 0 : GetDefaultAmount(type);
        }

        private decimal GetDefaultAmount(RefundType type)
        {
            switch (type)
            {
                case RefundType.Refund: return order.AmountPaid - order.AmountRefunded;
                case RefundType.VoidItem: return Ui.GetValue<OrderItem>(cboAuthItem)?.LineTotal ?? 0;
                default: return order.Totals.Total;
            }
        }

        private Refund CreateRefund()
        {
            if (order == null)
            {
                throw new BusinessRuleException("Please enter the number of the order first.");
            }

            string reason = InputValidator.RequireText(cboAuthReason.Text, "The reason", 100);
            string notes = txtAuthNotes.Text.Trim();
            RefundType type = Ui.GetValue<RefundType>(cboAuthAction);
            return new Refund
            {
                OrderId = order.OrderId,
                Type = type,
                OrderItemId = type == RefundType.VoidItem ? Ui.GetValue<OrderItem>(cboAuthItem)?.OrderItemId : null,
                Amount = numAuthAmount.Value,
                Reason = notes.Length == 0 ? reason : reason + " - " + notes
            };
        }

        private void btnAuthorize_Click(object sender, EventArgs e)
        {
            // Enter was pressed in the order number: show the order first, so the amount can be checked.
            if (order == null && txtAuthOrderNo.Text.Trim().Length > 0)
            {
                Ui.Run(this, LoadOrder);
                return;
            }

            Ui.Run(this, () =>
            {
                Refund refund = CreateRefund();
                bool needsManager = services.Settings.GetSettings().RequireManagerApproval;
                bool hasCredentials = txtManagerUsername.Text.Trim().Length > 0 || txtManagerPassword.Text.Length > 0;

                if (needsManager && !hasCredentials)
                {
                    if (!Ui.Confirm(this, "No manager signed in here. Send this as a request for the manager to approve?", "Send request"))
                    {
                        return;
                    }
                    services.Payments.RequestRefund(currentUser, refund);
                    Ui.ShowInfo(this, "The request was sent to the manager.");
                }
                else
                {
                    User manager = hasCredentials
                        ? services.Users.AuthenticateManager(txtManagerUsername.Text, txtManagerPassword.Text)
                        : null;
                    services.Payments.AuthorizeRefund(currentUser, manager, refund);
                    Ui.ShowInfo(this, refund.Type.ToDisplay() + " of " + Money.Format(refund.Amount)
                        + " for order " + order.OrderNumber + " is done.");
                }
                DialogResult = DialogResult.OK;
            });
            txtManagerPassword.Clear();
        }

        private void cboAuthAction_SelectionChangeCommitted(object sender, EventArgs e)
        {
            UpdateFields();
        }

        private void cboAuthItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateFields();
        }

        private void txtAuthOrderNo_TextChanged(object sender, EventArgs e)
        {
            // Never keep the old order while another number is being typed.
            order = null;
        }

        private void txtAuthOrderNo_Leave(object sender, EventArgs e)
        {
            if (order == null)
            {
                Ui.Run(this, LoadOrder);
            }
        }
    }
}
