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
    public partial class membersForm : Form
    {
        public membersForm()
        {
            InitializeComponent();
        }

        private void btnLogoutStaff_Click(object sender, EventArgs e)
        {
            Stafflog staff = new Stafflog();
            staff.Show();
            this.Hide();
        }

        private void btnBooks_Click(object sender, EventArgs e)
        {
            staffbook staff = new staffbook();
            staff.Show(); 
            this.Hide();
        }

        private void btnMember_Click(object sender, EventArgs e)
        {

        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            returnForm returns = new returnForm();
            returns.Show();
            this.Hide();
        }

        private void btnIssuebooks_Click(object sender, EventArgs e)
        {
            issueBooks issues = new issueBooks();
            issues.Show();
            this.Hide(); // optional
        }
    }
}
