using System;
using System.Linq;
using System.Windows.Forms;
using Food_Ordering_and_Kitchen_Queue_System.Helpers;
using Food_Ordering_and_Kitchen_Queue_System.Models;
using Food_Ordering_and_Kitchen_Queue_System.UI;

namespace Food_Ordering_and_Kitchen_Queue_System
{
    public partial class AdminSettingsUC : PageBase
    {
        private readonly GridBinder<Refund> pendingRequests;
        private readonly GridBinder<Refund> decidedRequests;
        private readonly GridBinder<ActivityRecord> activityRecords;

        public AdminSettingsUC()
        {
            InitializeComponent();
            ResponsiveLayout.ShareWidth(tabApprovals, grpDecision, grpRequestHistory);
            ResponsiveLayout.ShareWidth(tabGeneralSettings, grpPricing, grpKitchenRules, grpPaymentMethods, grpReceipt);

            pendingRequests = new GridBinder<Refund>(dgvPendingRequests, refund => refund.RefundId, refund => new object[]
            {
                refund.RefundId, refund.OrderNumber, refund.Type.ToDisplay(), Money.Format(refund.Amount), refund.Reason,
                refund.RequestedByName, refund.RequestedAt.ToDateTimeText()
            }) { SelectFirst = true };
            pendingRequests.SelectedChanged += (sender, e) => ShowRequest();

            decidedRequests = new GridBinder<Refund>(dgvRequestHistory, refund => refund.RefundId, refund => new object[]
            {
                refund.RefundId, refund.OrderNumber, refund.Type.ToDisplay(), Money.Format(refund.Amount),
                refund.Status.ToDisplay(), refund.ApprovedByName ?? "Not required"
            });

            activityRecords = new GridBinder<ActivityRecord>(dgvActivityRecords, record => record.ActivityId, record => new object[]
            {
                record.LoggedAt.ToDateTimeText(), record.UserName, record.Role.ToDisplay(), record.Action.ToDisplay(), record.Details
            });
        }

        public override void LoadPage()
        {
            Ui.SetEnumFilter<ActivityType>(cboActivityAction, "All");
            Ui.SetOptions(cboActivityUser, new[] { new Option<int?>("All Users", null) }
                .Concat(Services.Users.GetUsers(null, null).Select(user => new Option<int?>(user.FullName, user.UserId))));
            Ui.SetOptions(cboEditRule, new[] { OrderStatus.New, OrderStatus.Accepted }
                .Select(status => new Option<OrderStatus>(status.ToDisplay(), status)));

            LoadRequests();
            LoadActivity();
            LoadSettings();
        }

        public override void AutoRefresh()
        {
            LoadRequests();
        }

        // ---------- Voids and refunds ----------

        private void LoadRequests()
        {
            pendingRequests.Fill(Services.Payments.GetPendingRequests());
            decidedRequests.Fill(Services.Payments.GetDecidedRequests());
        }

        private void ShowRequest()
        {
            Refund refund = pendingRequests.Selected;
            lblSelectedRequest.Text = "Selected request: " + (refund == null
                ? "none"
                : "#" + refund.RefundId + " (" + refund.OrderNumber + ")");
            btnApproveRequest.Enabled = refund != null;
            btnRejectRequest.Enabled = refund != null;
        }

        private void btnApproveRequest_Click(object sender, EventArgs e)
        {
            Run(() =>
            {
                Refund refund = pendingRequests.Selected;
                if (Ui.Confirm(FindForm(), "Approve the " + refund.Type.ToDisplay().ToLower() + " of " + Money.Format(refund.Amount)
                    + " for order " + refund.OrderNumber + "?", "Approve"))
                {
                    Services.Payments.ApproveRequest(CurrentUser, refund.RefundId, txtManagerRemarks.Text);
                    txtManagerRemarks.Clear();
                    LoadRequests();
                }
            });
        }

        private void btnRejectRequest_Click(object sender, EventArgs e)
        {
            Run(() =>
            {
                Services.Payments.RejectRequest(CurrentUser, pendingRequests.Selected.RefundId, txtManagerRemarks.Text);
                txtManagerRemarks.Clear();
                LoadRequests();
            });
        }

        // ---------- Activity records ----------

        private void LoadActivity()
        {
            InputValidator.RequireDateRange(dtpActivityFrom.Value, dtpActivityTo.Value);
            activityRecords.Fill(Services.Activity.GetRecords(dtpActivityFrom.Value, dtpActivityTo.Value,
                Ui.GetValue<int?>(cboActivityUser), Ui.GetValue<ActivityType?>(cboActivityAction)));
        }

        private void btnLoadActivity_Click(object sender, EventArgs e)
        {
            Run(LoadActivity);
        }

        // ---------- Order and payment settings ----------

        private void LoadSettings()
        {
            SystemSettings settings = Services.Settings.GetSettings();
            numTaxRate.Value = settings.TaxRate;
            numServiceCharge.Value = settings.ServiceChargeRate;
            numSeniorDiscount.Value = settings.SeniorPwdDiscountRate;
            numMaxDiscount.Value = settings.MaxPromoDiscountRate;
            chkTaxInclusive.Checked = settings.PricesIncludeTax;
            numLateThreshold.Value = settings.LateThresholdMinutes;
            Ui.SetValue(cboEditRule, settings.EditAllowedUntil);
            numMaxQuantity.Value = settings.MaxQuantityPerItem;
            chkConfirmCancel.Checked = settings.ConfirmBeforeCancel;
            chkManagerForVoid.Checked = settings.RequireManagerApproval;
            txtStoreName.Text = settings.StoreName;
            txtStoreAddress.Text = settings.StoreAddress;
            txtReceiptFooter.Text = settings.ReceiptFooter;
            LoadPaymentMethods();
        }

        private void LoadPaymentMethods()
        {
            clbPaymentMethods.Items.Clear();
            foreach (PaymentMethod method in Services.Settings.GetPaymentMethods(false))
            {
                clbPaymentMethods.Items.Add(method, method.IsEnabled);
            }
        }

        private void btnSaveSettings_Click(object sender, EventArgs e)
        {
            Run(() =>
            {
                var settings = new SystemSettings
                {
                    TaxRate = numTaxRate.Value,
                    ServiceChargeRate = numServiceCharge.Value,
                    SeniorPwdDiscountRate = numSeniorDiscount.Value,
                    MaxPromoDiscountRate = numMaxDiscount.Value,
                    PricesIncludeTax = chkTaxInclusive.Checked,
                    LateThresholdMinutes = (int)numLateThreshold.Value,
                    EditAllowedUntil = Ui.GetValue<OrderStatus>(cboEditRule),
                    MaxQuantityPerItem = (int)numMaxQuantity.Value,
                    ConfirmBeforeCancel = chkConfirmCancel.Checked,
                    RequireManagerApproval = chkManagerForVoid.Checked,
                    StoreName = txtStoreName.Text,
                    StoreAddress = txtStoreAddress.Text,
                    ReceiptFooter = txtReceiptFooter.Text
                };
                Services.Settings.SaveSettings(CurrentUser, settings,
                    clbPaymentMethods.CheckedItems.Cast<PaymentMethod>().Select(method => method.PaymentMethodId).ToList());
                Ui.ShowInfo(FindForm(), "The settings were saved. They apply to new orders.");
            });
        }

        private void btnResetSettings_Click(object sender, EventArgs e)
        {
            if (Ui.Confirm(FindForm(), "Discard your changes and show the saved settings again?", "Reset"))
            {
                Run(LoadSettings);
            }
        }

        private void btnAddPaymentMethod_Click(object sender, EventArgs e)
        {
            Run(() =>
            {
                Services.Settings.AddPaymentMethod(CurrentUser, txtNewPaymentMethod.Text);
                txtNewPaymentMethod.Clear();
                LoadPaymentMethods();
            });
        }
    }
}
