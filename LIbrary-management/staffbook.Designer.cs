namespace LIbrary_Dashboard
{
    partial class staffbook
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
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.btnLogoutStaff = new System.Windows.Forms.Button();
            this.btnIssuebooks = new System.Windows.Forms.Button();
            this.btnReturn = new System.Windows.Forms.Button();
            this.btnMember = new System.Windows.Forms.Button();
            this.btnBooks = new System.Windows.Forms.Button();
            this.staffHeader = new System.Windows.Forms.Panel();
            this.guna2ControlBox1 = new Guna.UI2.WinForms.Guna2ControlBox();
            this.StafftxtSearch = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.pnlOverdue = new System.Windows.Forms.Panel();
            this.pnlIssued = new System.Windows.Forms.Panel();
            this.pnlTotalBooks = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.pnlSidebar.SuspendLayout();
            this.staffHeader.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.pnlTotalBooks.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.DarkSlateGray;
            this.pnlSidebar.Controls.Add(this.btnLogoutStaff);
            this.pnlSidebar.Controls.Add(this.btnIssuebooks);
            this.pnlSidebar.Controls.Add(this.btnReturn);
            this.pnlSidebar.Controls.Add(this.btnMember);
            this.pnlSidebar.Controls.Add(this.btnBooks);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(206, 450);
            this.pnlSidebar.TabIndex = 10;
            // 
            // btnLogoutStaff
            // 
            this.btnLogoutStaff.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnLogoutStaff.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogoutStaff.Font = new System.Drawing.Font("Rockwell", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogoutStaff.ForeColor = System.Drawing.Color.Transparent;
            this.btnLogoutStaff.Location = new System.Drawing.Point(12, 564);
            this.btnLogoutStaff.Name = "btnLogoutStaff";
            this.btnLogoutStaff.Size = new System.Drawing.Size(180, 40);
            this.btnLogoutStaff.TabIndex = 4;
            this.btnLogoutStaff.Text = "Logout";
            this.btnLogoutStaff.UseVisualStyleBackColor = false;
            // 
            // btnIssuebooks
            // 
            this.btnIssuebooks.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnIssuebooks.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIssuebooks.Font = new System.Drawing.Font("Rockwell", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIssuebooks.ForeColor = System.Drawing.Color.Transparent;
            this.btnIssuebooks.Location = new System.Drawing.Point(12, 363);
            this.btnIssuebooks.Name = "btnIssuebooks";
            this.btnIssuebooks.Size = new System.Drawing.Size(180, 40);
            this.btnIssuebooks.TabIndex = 3;
            this.btnIssuebooks.Text = "Issue Books";
            this.btnIssuebooks.UseVisualStyleBackColor = false;
            this.btnIssuebooks.Click += new System.EventHandler(this.btnIssuebooks_Click);
            // 
            // btnReturn
            // 
            this.btnReturn.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnReturn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReturn.Font = new System.Drawing.Font("Rockwell", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReturn.ForeColor = System.Drawing.Color.Transparent;
            this.btnReturn.Location = new System.Drawing.Point(12, 296);
            this.btnReturn.Name = "btnReturn";
            this.btnReturn.Size = new System.Drawing.Size(180, 40);
            this.btnReturn.TabIndex = 2;
            this.btnReturn.Text = "Return Books";
            this.btnReturn.UseVisualStyleBackColor = false;
            this.btnReturn.Click += new System.EventHandler(this.btnReturn_Click);
            // 
            // btnMember
            // 
            this.btnMember.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnMember.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMember.Font = new System.Drawing.Font("Rockwell", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMember.ForeColor = System.Drawing.Color.Transparent;
            this.btnMember.Location = new System.Drawing.Point(12, 223);
            this.btnMember.Name = "btnMember";
            this.btnMember.Size = new System.Drawing.Size(180, 40);
            this.btnMember.TabIndex = 1;
            this.btnMember.Text = "Add Member";
            this.btnMember.UseVisualStyleBackColor = false;
            this.btnMember.Click += new System.EventHandler(this.btnMember_Click);
            // 
            // btnBooks
            // 
            this.btnBooks.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnBooks.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBooks.Font = new System.Drawing.Font("Rockwell", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBooks.ForeColor = System.Drawing.Color.Transparent;
            this.btnBooks.Location = new System.Drawing.Point(12, 146);
            this.btnBooks.Name = "btnBooks";
            this.btnBooks.Size = new System.Drawing.Size(180, 40);
            this.btnBooks.TabIndex = 0;
            this.btnBooks.Text = "Books";
            this.btnBooks.UseVisualStyleBackColor = false;
            this.btnBooks.Click += new System.EventHandler(this.btnBooks_Click);
            // 
            // staffHeader
            // 
            this.staffHeader.BackColor = System.Drawing.Color.DarkSlateGray;
            this.staffHeader.Controls.Add(this.guna2ControlBox1);
            this.staffHeader.Controls.Add(this.StafftxtSearch);
            this.staffHeader.Controls.Add(this.label1);
            this.staffHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.staffHeader.Location = new System.Drawing.Point(206, 0);
            this.staffHeader.Name = "staffHeader";
            this.staffHeader.Size = new System.Drawing.Size(594, 96);
            this.staffHeader.TabIndex = 12;
            // 
            // guna2ControlBox1
            // 
            this.guna2ControlBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.guna2ControlBox1.FillColor = System.Drawing.Color.Salmon;
            this.guna2ControlBox1.IconColor = System.Drawing.Color.White;
            this.guna2ControlBox1.Location = new System.Drawing.Point(539, 12);
            this.guna2ControlBox1.Name = "guna2ControlBox1";
            this.guna2ControlBox1.Size = new System.Drawing.Size(45, 29);
            this.guna2ControlBox1.TabIndex = 6;
            // 
            // StafftxtSearch
            // 
            this.StafftxtSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.StafftxtSearch.Location = new System.Drawing.Point(850, 65);
            this.StafftxtSearch.Name = "StafftxtSearch";
            this.StafftxtSearch.Size = new System.Drawing.Size(230, 24);
            this.StafftxtSearch.TabIndex = 1;
            this.StafftxtSearch.Text = "Searh here";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Rockwell", 21.75F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label1.Location = new System.Drawing.Point(14, 51);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(103, 36);
            this.label1.TabIndex = 0;
            this.label1.Text = "Books";
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.Color.Gainsboro;
            this.pnlMain.Controls.Add(this.pnlOverdue);
            this.pnlMain.Controls.Add(this.pnlIssued);
            this.pnlMain.Controls.Add(this.pnlTotalBooks);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(206, 96);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(594, 354);
            this.pnlMain.TabIndex = 13;
            // 
            // pnlOverdue
            // 
            this.pnlOverdue.BackColor = System.Drawing.Color.White;
            this.pnlOverdue.Location = new System.Drawing.Point(438, 34);
            this.pnlOverdue.Name = "pnlOverdue";
            this.pnlOverdue.Size = new System.Drawing.Size(195, 120);
            this.pnlOverdue.TabIndex = 2;
            // 
            // pnlIssued
            // 
            this.pnlIssued.BackColor = System.Drawing.Color.White;
            this.pnlIssued.Location = new System.Drawing.Point(232, 34);
            this.pnlIssued.Name = "pnlIssued";
            this.pnlIssued.Size = new System.Drawing.Size(200, 120);
            this.pnlIssued.TabIndex = 1;
            // 
            // pnlTotalBooks
            // 
            this.pnlTotalBooks.BackColor = System.Drawing.Color.White;
            this.pnlTotalBooks.Controls.Add(this.label2);
            this.pnlTotalBooks.Location = new System.Drawing.Point(20, 34);
            this.pnlTotalBooks.Name = "pnlTotalBooks";
            this.pnlTotalBooks.Size = new System.Drawing.Size(206, 120);
            this.pnlTotalBooks.TabIndex = 0;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(65, 10);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(38, 16);
            this.label2.TabIndex = 0;
            this.label2.Text = "Title";
            // 
            // staffbook
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.staffHeader);
            this.Controls.Add(this.pnlSidebar);
            this.Name = "staffbook";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form5";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.pnlSidebar.ResumeLayout(false);
            this.staffHeader.ResumeLayout(false);
            this.staffHeader.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.pnlTotalBooks.ResumeLayout(false);
            this.pnlTotalBooks.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Button btnLogoutStaff;
        private System.Windows.Forms.Button btnIssuebooks;
        private System.Windows.Forms.Button btnReturn;
        private System.Windows.Forms.Button btnMember;
        private System.Windows.Forms.Button btnBooks;
        private System.Windows.Forms.Panel staffHeader;
        private Guna.UI2.WinForms.Guna2ControlBox guna2ControlBox1;
        private System.Windows.Forms.TextBox StafftxtSearch;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Panel pnlOverdue;
        private System.Windows.Forms.Panel pnlIssued;
        private System.Windows.Forms.Panel pnlTotalBooks;
        private System.Windows.Forms.Label label2;
    }
}