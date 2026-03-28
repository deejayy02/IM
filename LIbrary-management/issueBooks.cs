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
    public partial class issueBooks : Form
    {
        public issueBooks()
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
            staffbook staff  = new staffbook();
            staff.Show();
            this.Hide();
        }

        private void btnMember_Click(object sender, EventArgs e)
        {
            membersForm members = new membersForm();
            members.Show();
            this.Hide();
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            returnForm returns = new returnForm();
            returns.Show();
            this.Hide();
        }
    }
}
