namespace Lab5_25521349_Nguyễn_Tuyết_Nhung
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            button1 = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtFrom = new TextBox();
            txtPass = new TextBox();
            txtSubject = new TextBox();
            txtBody = new TextBox();
            txtTo = new TextBox();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(12, 26);
            button1.Name = "button1";
            button1.Size = new Size(94, 46);
            button1.TabIndex = 0;
            button1.Text = "SEND";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(125, 26);
            label1.Name = "label1";
            label1.Size = new Size(46, 20);
            label1.TabIndex = 1;
            label1.Text = "From:";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(125, 69);
            label2.Name = "label2";
            label2.Size = new Size(28, 20);
            label2.TabIndex = 2;
            label2.Text = "To:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(498, 26);
            label3.Name = "label3";
            label3.Size = new Size(73, 20);
            label3.TabIndex = 3;
            label3.Text = "Password:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(33, 131);
            label4.Name = "label4";
            label4.Size = new Size(61, 20);
            label4.TabIndex = 4;
            label4.Text = "Subject:";
            label4.Click += label4_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(33, 173);
            label5.Name = "label5";
            label5.Size = new Size(46, 20);
            label5.TabIndex = 5;
            label5.Text = "Body:";
            // 
            // txtFrom
            // 
            txtFrom.Location = new Point(181, 23);
            txtFrom.Name = "txtFrom";
            txtFrom.Size = new Size(275, 27);
            txtFrom.TabIndex = 6;
            // 
            // txtPass
            // 
            txtPass.Location = new Point(577, 23);
            txtPass.Name = "txtPass";
            txtPass.Size = new Size(261, 27);
            txtPass.TabIndex = 7;
            // 
            // txtSubject
            // 
            txtSubject.Location = new Point(125, 128);
            txtSubject.Name = "txtSubject";
            txtSubject.Size = new Size(713, 27);
            txtSubject.TabIndex = 8;
            // 
            // txtBody
            // 
            txtBody.Location = new Point(125, 173);
            txtBody.Multiline = true;
            txtBody.Name = "txtBody";
            txtBody.ScrollBars = ScrollBars.Vertical;
            txtBody.Size = new Size(713, 265);
            txtBody.TabIndex = 9;
            // 
            // txtTo
            // 
            txtTo.Location = new Point(181, 66);
            txtTo.Name = "txtTo";
            txtTo.Size = new Size(275, 27);
            txtTo.TabIndex = 10;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(865, 450);
            Controls.Add(txtTo);
            Controls.Add(txtBody);
            Controls.Add(txtSubject);
            Controls.Add(txtPass);
            Controls.Add(txtFrom);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button1);
            Name = "Form1";
            Text = "Bài 1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtFrom;
        private TextBox txtPass;
        private TextBox txtSubject;
        private TextBox txtBody;
        private TextBox txtTo;
    }
}
