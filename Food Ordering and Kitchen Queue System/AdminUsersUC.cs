using System;
using System.Drawing;
using System.Windows.Forms;
using Food_Ordering_and_Kitchen_Queue_System.Helpers;
using Food_Ordering_and_Kitchen_Queue_System.Models;
using Food_Ordering_and_Kitchen_Queue_System.UI;

namespace Food_Ordering_and_Kitchen_Queue_System
{
    public partial class AdminUsersUC : PageBase
    {
        private readonly GridBinder<User> users;

        public AdminUsersUC()
        {
            InitializeComponent();

            users = new GridBinder<User>(dgvUsers, user => user.UserId, user => new object[]
            {
                user.UserId, user.ListName, user.Username, user.Role.ToDisplay(), user.IsActive ? "Active" : "Inactive",
                user.DateCreated.ToString("MM/dd/yyyy")
            })
            {
                StyleRow = (row, user) => row.DefaultCellStyle.ForeColor = user.IsActive ? Color.Black : Color.Gray
            };
            users.SelectedChanged += (sender, e) => ShowUser();
        }

        public override void LoadPage()
        {
            Ui.SetEnumOptions<UserRole>(cboRole);
            Ui.SetEnumFilter<UserRole>(cboFilterRole, "All Roles");
            LoadUsers();
        }

        private void LoadUsers()
        {
            users.Fill(Services.Users.GetUsers(txtSearchUser.Text, Ui.GetValue<UserRole?>(cboFilterRole)));
        }

        private void ShowUser()
        {
            User user = users.Selected;
            txtFirstName.Text = user?.FirstName;
            txtLastName.Text = user?.LastName;
            txtMiddleName.Text = user?.MiddleName;
            txtUsername.Text = user?.Username;
            txtPassword.Clear();
            txtConfirmPassword.Clear();
            chkShowPassword.Checked = false;
            Ui.SetValue(cboRole, user == null ? UserRole.Cashier : user.Role);
            chkActive.Checked = user == null || user.IsActive;

            lblPassword.Text = user == null ? "Password" : "New Password (blank = no change)";
            btnAddUser.Enabled = user == null;
            btnUpdateUser.Enabled = user != null;
            btnDeactivateUser.Enabled = user != null;
            btnDeactivateUser.Text = user == null || user.IsActive ? "Deactivate" : "Activate";
        }

        private User ReadUser()
        {
            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                throw new BusinessRuleException("The passwords do not match.");
            }

            User user = User.Create(Ui.GetValue<UserRole>(cboRole));
            user.UserId = users.Selected?.UserId ?? 0;
            user.FirstName = txtFirstName.Text;
            user.LastName = txtLastName.Text;
            user.MiddleName = txtMiddleName.Text;
            user.Username = txtUsername.Text;
            user.IsActive = chkActive.Checked;
            return user;
        }

        private void FinishChange(string message)
        {
            users.ClearSelection();
            LoadUsers();
            Ui.ShowInfo(FindForm(), message);
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            Run(() =>
            {
                User user = ReadUser();
                Services.Users.AddUser(CurrentUser, user, txtPassword.Text);
                FinishChange("The account " + user.Username + " was added.");
            });
        }

        private void btnUpdateUser_Click(object sender, EventArgs e)
        {
            Run(() =>
            {
                User user = ReadUser();
                Services.Users.UpdateUser(CurrentUser, user, txtPassword.Text);
                FinishChange("The account " + user.Username + " was updated.");
            });
        }

        private void btnDeactivateUser_Click(object sender, EventArgs e)
        {
            Run(() =>
            {
                User user = users.Selected;
                string action = user.IsActive ? "Deactivate" : "Activate";
                if (Ui.Confirm(FindForm(), action + " the account of " + user.FullName + "?", action))
                {
                    Services.Users.SetActive(CurrentUser, user.UserId, !user.IsActive);
                    FinishChange("The account " + user.Username + " is now " + (user.IsActive ? "inactive." : "active."));
                }
            });
        }

        private void btnClearUser_Click(object sender, EventArgs e)
        {
            users.ClearSelection();
            ShowUser();
            txtFirstName.Focus();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            // Lets the admin see what was typed, to check that both passwords are right.
            bool hide = !chkShowPassword.Checked;
            txtPassword.UseSystemPasswordChar = hide;
            txtConfirmPassword.UseSystemPasswordChar = hide;
        }

        private void Filter_Changed(object sender, EventArgs e)
        {
            Run(LoadUsers);
        }
    }
}
