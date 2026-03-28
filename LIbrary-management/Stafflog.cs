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
    public partial class Stafflog : Form
    {
        public Stafflog()
        {
            InitializeComponent();
        }

        private void btnAddmin_Click(object sender, EventArgs e)
        {
            Form2 form = new Form2();
            form.Show();
            this.Hide();
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            staffbook staff = new staffbook();
            staff.Show();
            this.Hide();
        }
    }
}
