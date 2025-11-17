using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace CRIMEFACE
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Form1 F1 = this;
            Form5 F2 = new Form5();
            F1.Hide();
            F2.Show();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Form1 F1 = this;
            Form4 F2 = new Form4();
            F1.Hide();
            F2.Show();
        }
    }
}