using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace CRIMEFACE
{
    public partial class Form6 : Form
    {
        SqlConnection crirep = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=CRIMINAL;Integrated Security=True");

        public Form6()
        {
            InitializeComponent();
        }

        private string generateSerialNum()
        {
            Random r = new Random();
            StringBuilder sb = new StringBuilder();
            string legalnums = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";

            for (int i = 0; i < 9; i++)
            {
                sb.Append(legalnums[r.Next(legalnums.Length)]);
            }
            return sb.ToString();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                textBox5.Text = openFileDialog1.FileName;
                pictureBox1.Image = Image.FromFile(textBox5.Text);
            }
        }

        private byte[] ImageToByteArray(Image image)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                image.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                return ms.ToArray();
            }
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            try
            {
                byte[] imgData = ImageToByteArray(pictureBox1.Image);

                crirep.Open();
                SqlCommand cmd = new SqlCommand("INSERT INTO CReport (CID,CName, CDOB,CGender,CDetails,CTypes,CPlace, CFace) VALUES (@ID,@name, @dob,@gender,@details,@types, @place,@face)", crirep);

                cmd.Parameters.AddWithValue("@ID", textBox1.Text);
                cmd.Parameters.AddWithValue("@name", textBox2.Text);
                cmd.Parameters.AddWithValue("@dob", textBox3.Text);
                cmd.Parameters.AddWithValue("@gender", comboBox1.Text);
                cmd.Parameters.AddWithValue("@details", comboBox2.Text);
                cmd.Parameters.AddWithValue("@types", comboBox3.Text);
                cmd.Parameters.AddWithValue("@place", textBox4.Text);
                cmd.Parameters.AddWithValue("@face", imgData);

                cmd.ExecuteNonQuery();
                crirep.Close();

                MessageBox.Show("Criminal Records Upload Done!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(" Error Uploading Data: " + ex.Message);
            }
        }

        private void Form6_Load(object sender, EventArgs e)
        {
            textBox1.Text = generateSerialNum();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form8 F2 = new Form8();
            F2.Show();
        }
    }
}
