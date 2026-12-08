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
    public partial class CashierOrdersUC : UserControl
    {
        public CashierOrdersUC()
        {
            InitializeComponent();
        }

        private void btnEditItems_Click(object sender, EventArgs e)
        {
            CashierDash dashboard = FindForm() as CashierDash;
            if (dashboard != null)
            {
                dashboard.ShowNewOrderPage();
            }
        }
    }
}
