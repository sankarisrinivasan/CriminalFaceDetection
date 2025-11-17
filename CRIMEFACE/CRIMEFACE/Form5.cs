using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace CRIMEFACE
{
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }

       
        private void pictureBox1_Click(object sender, EventArgs e)
        {
           
        }
        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Form5 F1 = this;
            Form2 F2 = new Form2();
            F1.Hide();
            F2.Show();

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            Form5 F1 = this;
            Form3 F2 = new Form3();
            F1.Hide();
            F2.Show();
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 F2 = new Form1();
            F2.Show();
        }
    }
}