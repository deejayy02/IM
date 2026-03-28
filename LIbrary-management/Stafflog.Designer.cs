namespace LIbrary_Dashboard
{
    partial class Stafflog
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.loginAdmin = new System.Windows.Forms.Panel();
            this.btnAddmin = new System.Windows.Forms.Button();
            this.Button1 = new Guna.UI2.WinForms.Guna2Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.loginAdmin.SuspendLayout();
            this.SuspendLayout();
            // 
            // loginAdmin
            // 
            this.loginAdmin.BackColor = System.Drawing.Color.DarkSlateGray;
            this.loginAdmin.Controls.Add(this.btnAddmin);
            this.loginAdmin.Controls.Add(this.Button1);
            this.loginAdmin.Controls.Add(this.label2);
            this.loginAdmin.Controls.Add(this.label1);
            this.loginAdmin.Controls.Add(this.textBox2);
            this.loginAdmin.Controls.Add(this.textBox1);
            this.loginAdmin.Dock = System.Windows.Forms.DockStyle.Right;
            this.loginAdmin.Location = new System.Drawing.Point(389, 0);
            this.loginAdmin.Name = "loginAdmin";
            this.loginAdmin.Size = new System.Drawing.Size(478, 450);
            this.loginAdmin.TabIndex = 1;
            // 
            // btnAddmin
            // 
            this.btnAddmin.BackColor = System.Drawing.Color.Transparent;
            this.btnAddmin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddmin.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnAddmin.FlatAppearance.BorderSize = 0;
            this.btnAddmin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddmin.ForeColor = System.Drawing.Color.White;
            this.btnAddmin.Location = new System.Drawing.Point(0, 427);
            this.btnAddmin.Name = "btnAddmin";
            this.btnAddmin.Size = new System.Drawing.Size(478, 23);
            this.btnAddmin.TabIndex = 7;
            this.btnAddmin.Text = "Log In as Admin";
            this.btnAddmin.UseVisualStyleBackColor = false;
            this.btnAddmin.Click += new System.EventHandler(this.btnAddmin_Click);
            // 
            // Button1
            // 
            this.Button1.AutoRoundedCorners = true;
            this.Button1.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.Button1.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.Button1.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.Button1.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.Button1.FillColor = System.Drawing.Color.White;
            this.Button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Button1.ForeColor = System.Drawing.Color.Black;
            this.Button1.Location = new System.Drawing.Point(153, 313);
            this.Button1.Name = "Button1";
            this.Button1.Size = new System.Drawing.Size(180, 40);
            this.Button1.TabIndex = 5;
            this.Button1.Text = "Login";
            this.Button1.Click += new System.EventHandler(this.Button1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(100, 220);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(100, 24);
            this.label2.TabIndex = 4;
            this.label2.Text = "Password";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(95, 124);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(105, 24);
            this.label1.TabIndex = 3;
            this.label1.Text = "Username";
            // 
            // textBox2
            // 
            this.textBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox2.Location = new System.Drawing.Point(98, 256);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(311, 26);
            this.textBox2.TabIndex = 1;
            // 
            // textBox1
            // 
            this.textBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox1.Location = new System.Drawing.Point(98, 156);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(311, 26);
            this.textBox1.TabIndex = 0;
            // 
            // Stafflog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(867, 450);
            this.Controls.Add(this.loginAdmin);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Stafflog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Stafflog";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.loginAdmin.ResumeLayout(false);
            this.loginAdmin.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel loginAdmin;
        private System.Windows.Forms.Button btnAddmin;
        private Guna.UI2.WinForms.Guna2Button Button1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox1;
    }
}