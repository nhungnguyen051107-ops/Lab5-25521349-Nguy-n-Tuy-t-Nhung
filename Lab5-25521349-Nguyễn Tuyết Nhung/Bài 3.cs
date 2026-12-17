using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Mail;
using System.Windows.Forms;
using MailKit;
using MailKit.Net.Imap;
using MailKit.Security;
using MimeKit;

namespace Lab5_25521349_Nguyễn_Tuyết_Nhung
{
    public partial class Bài_3 : Form
    {
        private readonly List<MimeMessage> _messages = new List<MimeMessage>();
        private string _email = "", _password = "";

        public Bài_3()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            _email = txtEmail.Text.Trim();
            _password = txtPassword.Text.Trim();
            if (string.IsNullOrEmpty(_email) || string.IsNullOrEmpty(_password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ email và mật khẩu.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            LoadInbox();
        }

        private void LoadInbox()
        {
            listView1.Items.Clear();
            _messages.Clear();
            rtbContent.Clear();

            if (listView1.Columns.Count == 0)
            {
                listView1.Columns.Add("Tiêu đề", 180);
                listView1.Columns.Add("From", 140);
                listView1.Columns.Add("Thời gian", 105);
            }

            try
            {
                using (var client = new ImapClient())
                {
                    client.Connect("127.0.0.1", 143, SecureSocketOptions.None);
                    client.Authenticate(_email, _password);
                    client.Inbox.Open(FolderAccess.ReadOnly);

                    for (int i = client.Inbox.Count - 1; i >= 0; i--)
                    {
                        var msg = client.Inbox.GetMessage(i);
                        _messages.Add(msg);

                        var item = new ListViewItem(msg.Subject ?? "(Không tiêu đề)");
                        item.SubItems.Add(msg.From.ToString());
                        item.SubItems.Add(msg.Date.LocalDateTime.ToString("dd/MM/yyyy HH:mm"));
                        listView1.Items.Add(item);
                    }
                    client.Disconnect(true);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối IMAP: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView1.SelectedIndices.Count == 0) return;
            var msg = _messages[listView1.SelectedIndices[0]];
            rtbContent.Text = msg.TextBody ?? msg.HtmlBody ?? "(Không có nội dung)";
            tabControl1.SelectedTab = tpRead;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(_email)) LoadInbox();
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_email) || string.IsNullOrEmpty(_password))
            {
                MessageBox.Show("Vui lòng đăng nhập trước khi gửi thư.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string to = txtTo.Text.Trim();
            try { _ = new MailAddress(to); }
            catch
            {
                MessageBox.Show("Địa chỉ email người nhận không hợp lệ.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSubject.Text))
            {
                MessageBox.Show("Vui lòng nhập tiêu đề thư.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var smtp = new SmtpClient("127.0.0.1", 25))
                using (var msg = new MailMessage(_email, to, txtSubject.Text.Trim(), rtbBody.Text))
                {
                    smtp.UseDefaultCredentials = false;
                    smtp.Credentials = new NetworkCredential(_email, _password);
                    smtp.Send(msg);
                }

                MessageBox.Show("Gửi mail thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtTo.Clear();
                txtSubject.Clear();
                rtbBody.Clear();
                tabControl1.SelectedTab = tpRead;
                LoadInbox();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gửi mail thất bại:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}