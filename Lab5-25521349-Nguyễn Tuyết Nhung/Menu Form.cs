using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Lab5_25521349_Nguyễn_Tuyết_Nhung
{
    public partial class Menu_Form : Form
    {
        public Menu_Form()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 bai1 = new Form1();
            bai1.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Bài_2 bai2 = new Bài_2();
            bai2.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Bài_3 bai3 = new Bài_3();
            bai3.Show();
        }
    }
}
