using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LIbrary_Dashboard
{
    public partial class FrmManageBooks : Form
    {
        public FrmManageBooks()
        {
            InitializeComponent();
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            frmDashboard dashboard = new frmDashboard();
            dashboard.Show();
            this.Hide();
        }

        private void btnManageAcc_Click(object sender, EventArgs e)
        {
            frmManageAcc manageAcc = new frmManageAcc();
            manageAcc.Show();
            this.Hide();
        }

        private void btnAddbook_Click(object sender, EventArgs e)
        {
            Addbook addbook = new Addbook();    
            addbook.Show();
            this.Hide();
        }
    }
}
       