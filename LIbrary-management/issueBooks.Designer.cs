namespace LIbrary_Dashboard
{
    partial class issueBooks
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(issueBooks));
            this.guna2BorderlessForm1 = new Guna.UI2.WinForms.Guna2BorderlessForm(this.components);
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
            this.pnlSidebar.SuspendLayout();
            this.staffHeader.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // guna2BorderlessForm1
            // 
            this.guna2BorderlessForm1.ContainerControl = this;
            this.guna2BorderlessForm1.DockIndicatorTransparencyValue = 0.6D;
            this.guna2BorderlessForm1.TransparentWhileDrag = true;
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.DarkSlateGray;
            this.pnlSidebar.Controls.Add(this.btnLogoutStaff);
            this.pnlSidebar.Controls.Add(this.btnIssuebooks);
            this.pnlSidebar.Controls.Add(this.btnReturn);
            this.pnlSidebar.Controls.Add(this.btnMember);
            this.pnlSidebar.Controls.Add(this.btnBooks);
            resources.ApplyResources(this.pnlSidebar, "pnlSidebar");
            this.pnlSidebar.Name = "pnlSidebar";
            // 
            // btnLogoutStaff
            // 
            this.btnLogoutStaff.BackColor = System.Drawing.Color.DarkSlateGray;
            resources.ApplyResources(this.btnLogoutStaff, "btnLogoutStaff");
            this.btnLogoutStaff.ForeColor = System.Drawing.Color.Transparent;
            this.btnLogoutStaff.Name = "btnLogoutStaff";
            this.btnLogoutStaff.UseVisualStyleBackColor = false;
            this.btnLogoutStaff.Click += new System.EventHandler(this.btnLogoutStaff_Click);
            // 
            // btnIssuebooks
            // 
            this.btnIssuebooks.BackColor = System.Drawing.Color.DarkSlateGray;
            resources.ApplyResources(this.btnIssuebooks, "btnIssuebooks");
            this.btnIssuebooks.ForeColor = System.Drawing.Color.Transparent;
            this.btnIssuebooks.Name = "btnIssuebooks";
            this.btnIssuebooks.UseVisualStyleBackColor = false;
            // 
            // btnReturn
            // 
            this.btnReturn.BackColor = System.Drawing.Color.DarkSlateGray;
            resources.ApplyResources(this.btnReturn, "btnReturn");
            this.btnReturn.ForeColor = System.Drawing.Color.Transparent;
            this.btnReturn.Name = "btnReturn";
            this.btnReturn.UseVisualStyleBackColor = false;
            this.btnReturn.Click += new System.EventHandler(this.btnReturn_Click);
            // 
            // btnMember
            // 
            this.btnMember.BackColor = System.Drawing.Color.DarkSlateGray;
            resources.ApplyResources(this.btnMember, "btnMember");
            this.btnMember.ForeColor = System.Drawing.Color.Transparent;
            this.btnMember.Name = "btnMember";
            this.btnMember.UseVisualStyleBackColor = false;
            this.btnMember.Click += new System.EventHandler(this.btnMember_Click);
            // 
            // btnBooks
            // 
            this.btnBooks.BackColor = System.Drawing.Color.DarkSlateGray;
            resources.ApplyResources(this.btnBooks, "btnBooks");
            this.btnBooks.ForeColor = System.Drawing.Color.Transparent;
            this.btnBooks.Name = "btnBooks";
            this.btnBooks.UseVisualStyleBackColor = false;
            this.btnBooks.Click += new System.EventHandler(this.btnBooks_Click);
            // 
            // staffHeader
            // 
            this.staffHeader.BackColor = System.Drawing.Color.DarkSlateGray;
            this.staffHeader.Controls.Add(this.guna2ControlBox1);
            this.staffHeader.Controls.Add(this.StafftxtSearch);
            this.staffHeader.Controls.Add(this.label1);
            resources.ApplyResources(this.staffHeader, "staffHeader");
            this.staffHeader.Name = "staffHeader";
            // 
            // guna2ControlBox1
            // 
            resources.ApplyResources(this.guna2ControlBox1, "guna2ControlBox1");
            this.guna2ControlBox1.FillColor = System.Drawing.Color.Salmon;
            this.guna2ControlBox1.IconColor = System.Drawing.Color.White;
            this.guna2ControlBox1.Name = "guna2ControlBox1";
            // 
            // StafftxtSearch
            // 
            resources.ApplyResources(this.StafftxtSearch, "StafftxtSearch");
            this.StafftxtSearch.Name = "StafftxtSearch";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Name = "label1";
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.Color.Gainsboro;
            this.pnlMain.Controls.Add(this.pnlOverdue);
            this.pnlMain.Controls.Add(this.pnlIssued);
            this.pnlMain.Controls.Add(this.pnlTotalBooks);
            this.pnlMain.Name = "pnlMain";
            // 
            // pnlOverdue
            // 
            this.pnlOverdue.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.pnlOverdue, "pnlOverdue");
            this.pnlOverdue.Name = "pnlOverdue";
            // 
            // pnlIssued
            // 
            this.pnlIssued.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.pnlIssued, "pnlIssued");
            this.pnlIssued.Name = "pnlIssued";
            // 
            // pnlTotalBooks
            // 
            this.pnlTotalBooks.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.pnlTotalBooks, "pnlTotalBooks");
            this.pnlTotalBooks.Name = "pnlTotalBooks";
            // 
            // issueBooks
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkSlateGray;
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.staffHeader);
            this.Controls.Add(this.pnlSidebar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "issueBooks";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.pnlSidebar.ResumeLayout(false);
            this.staffHeader.ResumeLayout(false);
            this.staffHeader.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2BorderlessForm guna2BorderlessForm1;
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
    }
}