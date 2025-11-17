using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Collections.Generic;

namespace CRIMEFACE
{
    public partial class Form7 : Form
    {
        private readonly SqlConnection crirep = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=CRIMINAL;Integrated Security=True");
        private Timer blinkTimer = new Timer();
        private bool isBlinking = false;
        private Color blinkColor;
        private Color originalColor;

        public Form7()
        {
            InitializeComponent();
            blinkTimer.Interval = 500;
            blinkTimer.Tick += BlinkEffect;
        }

        private void Form7_Load(object sender, EventArgs e)
        {
            LoadCriminalRecords();
        }

        private void LoadCriminalRecords()
        {
            try
            {
                using (SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM CReport", crirep))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Loading Data: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (pictureBox1.Image == null)
            {
                MessageBox.Show("Please select an image to match.");
                return;
            }

            bool matchFound = false;

            try
            {
                using (SqlCommand cmd = new SqlCommand("SELECT CName, CDOB, CPlace, CTypes, CDetails, CFace FROM CReport", crirep))
                {
                    crirep.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        byte[] imgBytes = (byte[])reader["CFace"];
                        Image dbImage = ByteArrayToImage(imgBytes);

                        if (CompareImages(pictureBox1.Image, dbImage))
                        {
                            label3.Text = reader["CName"].ToString();
                            label4.Text = reader["CDOB"].ToString();
                            label5.Text = reader["CPlace"].ToString();
                            label6.Text = reader["CTypes"].ToString();
                            label7.Text = reader["CDetails"].ToString();

                            SetLightEffect(label6.Text);
                            MessageBox.Show("Criminal Match Found!");
                            matchFound = true;
                            break;
                        }
                    }

                    reader.Close();
                }

                if (!matchFound)
                {
                    MessageBox.Show("Criminal Match Not Found!");
                    ResetLightEffect();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Matching Image: " + ex.Message);
            }
            finally
            {
                if (crirep.State == ConnectionState.Open)
                    crirep.Close();
            }
        }

        private Image ByteArrayToImage(byte[] byteArray)
        {
            using (MemoryStream ms = new MemoryStream(byteArray))
            {
                return Image.FromStream(ms);
            }
        }

        private bool CompareImages(Image img1, Image img2)
        {
            using (Bitmap bmp1 = new Bitmap(img1))
            using (Bitmap bmp2 = new Bitmap(img2))
            {
                if (bmp1.Size != bmp2.Size)
                    return false;

                for (int x = 0; x < bmp1.Width; x++)
                {
                    for (int y = 0; y < bmp1.Height; y++)
                    {
                        if (bmp1.GetPixel(x, y) != bmp2.GetPixel(x, y))
                            return false;
                    }
                }
            }
            return true;
        }

        private void SetLightEffect(string crimeLevel)
        {
            blinkTimer.Stop();
            isBlinking = true;

            switch (crimeLevel)
            {
                case "Normal Criminal":
                    originalColor = Color.Green;
                    blinkColor = Color.Black;
                    pictureBox2.Size = new Size(60, 60);
                    break;

                case "Mid Criminal":
                    originalColor = Color.Yellow;
                    blinkColor = Color.Black;
                    pictureBox2.Size = new Size(50, 50);
                    break;

                case "Serious Criminal":
                    originalColor = Color.Red;
                    blinkColor = Color.Black;
                    pictureBox2.Size = new Size(80, 80);
                    break;

                default:
                    ResetLightEffect();
                    return;
            }

            pictureBox2.BackColor = originalColor;
            blinkTimer.Start();
        }

        private void BlinkEffect(object sender, EventArgs e)
        {
            pictureBox2.BackColor = isBlinking ? blinkColor : originalColor;
            isBlinking = !isBlinking;
        }

        private void ResetLightEffect()
        {
            blinkTimer.Stop();
            pictureBox2.BackColor = SystemColors.Control;
            pictureBox2.Size = new Size(50, 50);
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form5 F2 = new Form5();
            F2.Show();
        }
    }
}
