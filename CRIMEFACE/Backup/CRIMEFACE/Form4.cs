using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace CRIMEFACE
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "admin" && textBox2.Text == "admin")
            {
                MessageBox.Show("Login Done");
                Form4 F1 = this;
                Form8 F2 = new Form8();
                F1.Hide();
                F2.Show();
            }
            else
            {
                MessageBox.Show("Login Failed");

            }
        }
    }
}