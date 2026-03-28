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
    public partial class returnForm : Form
    {
        public returnForm()
        {
            InitializeComponent();
        }

        private void pnlMain_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlSidebar_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnLogoutStaff_Click(object sender, EventArgs e)
        {
            Stafflog staff = new Stafflog();
            staff.Show();
            this.Hide();
        }

        private void btnIssuebooks_Click(object sender, EventArgs e)
        {
            issueBooks issues = new issueBooks();
            issues.Show();
            this.Hide(); // optional
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {

        }

        private void btnMember_Click(object sender, EventArgs e)
        {
            membersForm members = new membersForm();
            members.Show();
            this.Hide();
        }

        private void btnBooks_Click(object sender, EventArgs e)
        {
            staffbook staff = new staffbook();
            staff.Show();
            this.Hide();
        }

        private void staffHeader_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2ControlBox1_Click(object sender, EventArgs e)
        {

        }

        private void StafftxtSearch_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pnlOverdue_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlIssued_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlTotalBooks_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
