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
    public partial class staffbook : Form
    {
        public staffbook()
        {
            InitializeComponent();
        }

        private void btnIssuebooks_Click(object sender, EventArgs e)
        {
            issueBooks issues = new issueBooks();
            issues.Show();
            this.Hide(); // optional
        }

        private void btnMember_Click(object sender, EventArgs e)
        {
            membersForm members = new membersForm();
            members.Show();
            this.Hide();
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {

        }

        private void btnBooks_Click(object sender, EventArgs e)
        {
            
        }
    }
}
