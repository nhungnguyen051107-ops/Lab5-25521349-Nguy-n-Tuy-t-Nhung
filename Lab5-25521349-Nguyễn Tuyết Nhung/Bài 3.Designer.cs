namespace Lab5_25521349_Nguyễn_Tuyết_Nhung
{
    partial class Bài_3
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblEmail, lblPass, lblTo, lblSub, lblBody;
        private System.Windows.Forms.TextBox txtEmail, txtPassword, txtTo, txtSubject;
        private System.Windows.Forms.Button btnLogin, btnRefresh, btnSend;
        private System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tpRead, tpCompose;
        private System.Windows.Forms.RichTextBox rtbContent, rtbBody;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblPass = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnLogin = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.listView1 = new System.Windows.Forms.ListView();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tpRead = new System.Windows.Forms.TabPage();
            this.rtbContent = new System.Windows.Forms.RichTextBox();
            this.tpCompose = new System.Windows.Forms.TabPage();
            this.lblTo = new System.Windows.Forms.Label();
            this.txtTo = new System.Windows.Forms.TextBox();
            this.lblSub = new System.Windows.Forms.Label();
            this.txtSubject = new System.Windows.Forms.TextBox();
            this.lblBody = new System.Windows.Forms.Label();
            this.rtbBody = new System.Windows.Forms.RichTextBox();
            this.btnSend = new System.Windows.Forms.Button();

            this.pnlTop.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tpRead.SuspendLayout();
            this.tpCompose.SuspendLayout();
            this.SuspendLayout();

            // pnlTop
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Height = 55;
            this.pnlTop.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblEmail, this.txtEmail, this.lblPass, this.txtPassword, this.btnLogin, this.btnRefresh
            });

            this.lblEmail.Text = "Email:";
            this.lblEmail.Location = new System.Drawing.Point(12, 18);
            this.lblEmail.AutoSize = true;

            this.txtEmail.Location = new System.Drawing.Point(55, 15);
            this.txtEmail.Size = new System.Drawing.Size(180, 23);

            this.lblPass.Text = "Mật khẩu:";
            this.lblPass.Location = new System.Drawing.Point(245, 18);
            this.lblPass.AutoSize = true;

            this.txtPassword.Location = new System.Drawing.Point(308, 15);
            this.txtPassword.Size = new System.Drawing.Size(140, 23);
            this.txtPassword.UseSystemPasswordChar = true;

            this.btnLogin.Text = "Đăng nhập";
            this.btnLogin.Location = new System.Drawing.Point(460, 13);
            this.btnLogin.Size = new System.Drawing.Size(90, 27);
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);

            this.btnRefresh.Text = "Làm mới";
            this.btnRefresh.Location = new System.Drawing.Point(560, 13);
            this.btnRefresh.Size = new System.Drawing.Size(85, 27);
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            // listView1
            this.listView1.Dock = System.Windows.Forms.DockStyle.Left;
            this.listView1.Width = 430;
            this.listView1.FullRowSelect = true;
            this.listView1.GridLines = true;
            this.listView1.View = System.Windows.Forms.View.Details;
            this.listView1.SelectedIndexChanged += new System.EventHandler(this.listView1_SelectedIndexChanged);

            // tabControl1
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Controls.Add(this.tpRead);
            this.tabControl1.Controls.Add(this.tpCompose);

            // Tab 1: Đọc thư
            this.tpRead.Text = "Đọc thư";
            this.tpRead.Padding = new System.Windows.Forms.Padding(6);
            this.tpRead.Controls.Add(this.rtbContent);
            this.rtbContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbContent.ReadOnly = true;
            this.rtbContent.BackColor = System.Drawing.Color.White;

            // Tab 2: Soạn thư
            this.tpCompose.Text = "Soạn thư";
            this.tpCompose.Padding = new System.Windows.Forms.Padding(10);
            this.tpCompose.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblTo, this.txtTo, this.lblSub, this.txtSubject, this.lblBody, this.rtbBody, this.btnSend
            });

            this.lblTo.Text = "Người nhận (To):";
            this.lblTo.Location = new System.Drawing.Point(12, 14);
            this.lblTo.AutoSize = true;

            this.txtTo.Location = new System.Drawing.Point(120, 11);
            this.txtTo.Size = new System.Drawing.Size(310, 23);

            this.lblSub.Text = "Tiêu đề:";
            this.lblSub.Location = new System.Drawing.Point(12, 46);
            this.lblSub.AutoSize = true;

            this.txtSubject.Location = new System.Drawing.Point(120, 43);
            this.txtSubject.Size = new System.Drawing.Size(310, 23);

            this.lblBody.Text = "Nội dung:";
            this.lblBody.Location = new System.Drawing.Point(12, 78);
            this.lblBody.AutoSize = true;

            this.rtbBody.Location = new System.Drawing.Point(12, 100);
            this.rtbBody.Size = new System.Drawing.Size(418, 260);

            this.btnSend.Text = "Gửi thư";
            this.btnSend.Location = new System.Drawing.Point(340, 370);
            this.btnSend.Size = new System.Drawing.Size(90, 30);
            this.btnSend.Click += new System.EventHandler(this.btnSend_Click);

            // Form Bài_3
            this.ClientSize = new System.Drawing.Size(900, 500);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.listView1);
            this.Controls.Add(this.pnlTop);
            this.Text = "Lab05_Bai03 - Email Client Đơn giản";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.tabControl1.ResumeLayout(false);
            this.tpRead.ResumeLayout(false);
            this.tpCompose.ResumeLayout(false);
            this.tpCompose.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}