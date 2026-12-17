using System.Net;
using System.Net.Mail;

namespace Lab5_25521349_Nguyễn_Tuyết_Nhung
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (SmtpClient smtpClient = new SmtpClient("127.0.0.1"))
            {
                string mailfrom = txtFrom.Text.ToString().Trim();
                string mailto = txtTo.Text.ToString().Trim();
                string password = txtPass.Text.ToString().Trim();
                var basicCredential = new NetworkCredential(mailfrom, password);
                using (MailMessage message = new MailMessage())
                {
                    MailAddress fromAddress = new MailAddress(mailfrom);
                    smtpClient.UseDefaultCredentials = false;
                    smtpClient.Credentials = basicCredential;
                    message.From = fromAddress;

                    message.Subject = txtSubject.Text.ToString().Trim();
                    // Set IsBodyHtml to true means you can send HTML email.

                    message.IsBodyHtml = true;
                    message.Body = txtBody.Text.ToString();

                    message.To.Add(mailto);

                    try
                    {

                        smtpClient.Send(message);
                        MessageBox.Show("Gửi mail thành công!");
                    }

                    catch (Exception ex)

                    {
                        MessageBox.Show("Lỗi " + ex.ToString());
                    }
                }
            }
        }
    }
}

