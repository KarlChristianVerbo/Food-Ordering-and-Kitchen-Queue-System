using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Food_Ordering_and_Kitchen_Queue_System
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            lblError.Text = string.Empty;
            string username = txtUsername.Text.Trim();

            if (username.Length == 0 || txtPassword.Text.Length == 0)
            {
                lblError.Text = "Please enter your username and password.";
                return;
            }

            Form dashboard;
            switch (username.ToLower())
            {
                case "admin":
                    dashboard = new AdminDash();
                    break;
                case "cashier":
                    dashboard = new CashierDash();
                    break;
                case "kitchen":
                    dashboard = new KitchenDash();
                    break;
                default:
                    lblError.Text = "Invalid username or password.";
                    return;
            }

            dashboard.FormClosed += Dashboard_FormClosed;
            Hide();
            dashboard.Show();
        }

        private void Dashboard_FormClosed(object sender, FormClosedEventArgs e)
        {
            txtPassword.Clear();
            lblError.Text = string.Empty;
            Show();
            txtUsername.Focus();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }
    }
}
