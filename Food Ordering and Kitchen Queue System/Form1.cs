using System;
using System.Drawing;
using System.Windows.Forms;
using Food_Ordering_and_Kitchen_Queue_System.Models;
using Food_Ordering_and_Kitchen_Queue_System.Services;
using Food_Ordering_and_Kitchen_Queue_System.UI;

namespace Food_Ordering_and_Kitchen_Queue_System
{
    public partial class Form1 : Form
    {
        private readonly AppServices services;

        public Form1(AppServices services)
        {
            InitializeComponent();
            this.services = services;
            MinimumSize = Size;

            double loginShare = (double)pnlLogin.Width / ClientSize.Width;
            ClientSizeChanged += (sender, e) => pnlLogin.Width = (int)(ClientSize.Width * loginShare);
            ResponsiveLayout.KeepCentered(this, () => new Size(ClientSize.Width - pnlLogin.Width, ClientSize.Height),
                lblAppName, picLogo, lblTagline);
            ResponsiveLayout.KeepCentered(pnlLogin, () => pnlLogin.ClientSize,
                lblSignIn, lblSignInHint, lblUsername, txtUsername, lblPassword, txtPassword, chkShowPassword, lblError,
                btnLogin, lblLoginShortcut);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            lblError.Text = string.Empty;
            if (txtUsername.Text.Trim().Length == 0 || txtPassword.Text.Length == 0)
            {
                lblError.Text = "Please enter your username and password.";
                return;
            }

            try
            {
                User user = services.Users.Login(txtUsername.Text, txtPassword.Text);
                Form dashboard = CreateDashboard(user);
                dashboard.FormClosed += Dashboard_FormClosed;
                Hide();
                dashboard.Show();
            }
            catch (BusinessRuleException error)
            {
                lblError.Text = error.Message;
                txtPassword.SelectAll();
                txtPassword.Focus();
            }
            catch (Exception error)
            {
                Show();
                Ui.ShowError(this, error);
            }
        }

        private Form CreateDashboard(User user)
        {
            switch (user.Role)
            {
                case UserRole.Admin: return new AdminDash(services, user);
                case UserRole.Cashier: return new CashierDash(services, user);
                default: return new KitchenDash(services, user);
            }
        }

        private void Dashboard_FormClosed(object sender, FormClosedEventArgs e)
        {
            txtPassword.Clear();
            lblError.Text = string.Empty;
            Show();
            txtUsername.Focus();
            txtUsername.SelectAll();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }
    }
}
