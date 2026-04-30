using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace WindowsFormsApp1
{
    public partial class home : Form
    {
        public home()
        {
            InitializeComponent();
            label1.Cursor = Cursors.Hand;
            label2.Cursor = Cursors.Hand;
            pictureBox1.Cursor = Cursors.Hand;
            pictureBox2.Cursor = Cursors.Hand;
            pictureBox3.Cursor = Cursors.Hand;
            pictureBox4.Cursor = Cursors.Hand;
            pictureBox5.Cursor = Cursors.Hand;
            picdash.Cursor = Cursors.Hand;
            piclagout.Cursor = Cursors.Hand;
            picprofile.Cursor = Cursors.Hand;

        }

        private void home_Load(object sender, EventArgs e)
        {
            takboooo();
        }

        private void takboooo()
        {
            //DITTOOOO SAAAA TAAASS NGGG DBCOONEECTT
            int currentId = WindowsFormsApp1.Form1.UserSession.ClientID;
            DBConnect db = new DBConnect();

            try
            {

                db.Open();

                string query = "SELECT `fullname` FROM `clients` WHERE `id` = @id";
                string query1 = "SELECT `current_flight` FROM `clients` WHERE `id` = @id";

                string query2 = "SELECT `money` FROM `clients` WHERE `id` = @id"; // New query for address
                

                MySqlCommand cmd = new MySqlCommand(query, db.Connection);
                MySqlCommand cmd1 = new MySqlCommand(query1, db.Connection);

                MySqlCommand cmd2 = new MySqlCommand(query2, db.Connection); // Command for address
                




                cmd.Parameters.AddWithValue("@id", currentId);
                cmd1.Parameters.AddWithValue("@id", currentId);

                cmd2.Parameters.AddWithValue("@id", currentId);
                



                object result = cmd.ExecuteScalar();
                object result1 = cmd1.ExecuteScalar();

                object result2 = cmd2.ExecuteScalar();
                

                if (result != null && result != DBNull.Value && result1 != null && result1 != DBNull.Value && result2 != null && result2 != DBNull.Value )
                {
                    pangalannn.Text = result.ToString();
                    trips.Text = result1.ToString();
                    moneymoney.Text = result2.ToString();
                   


                    pangalannn.Visible = true;
                    trips.Visible = true;
                    moneymoney.Visible = true;
                    

                }
                else
                {
                    pangalannn.Text = "No address found";
                    trips.Text = "No fullname found";
                    moneymoney.Text = "No money found";
                    
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error fetching address: " + ex.Message);
            }
            finally
            {
                db.Close();
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            dashleft.Visible = true;
            panel1.Visible = false;
            pictureBox3.Visible = true;
            pictureBox2.Visible = false;
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            dashleft.Visible = false;
            panel1.Visible = true;
            pictureBox2.Visible = true;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dashright_Click(object sender, EventArgs e)
        {

        }

        private void picsearch_Click(object sender, EventArgs e)
        {
            searchflight dashboard = new searchflight();
            dashboard.Show();
            this.Hide();
        }

        private void picdash_Click(object sender, EventArgs e)
        {
            
        }

        private void picbook_Click(object sender, EventArgs e)
        {
            booking dashboard = new booking();
            dashboard.Show();
            this.Hide();
        }

        private void picticket_Click(object sender, EventArgs e)
        {
            tickets dashboard = new tickets();
            dashboard.Show();
            this.Hide();
        }

        private void picprofile_Click(object sender, EventArgs e)
        {
            Payment dashboard = new Payment();
            dashboard.Show();
            this.Hide();
        }

        private void piclagout_Click(object sender, EventArgs e)
        {
            Form1 dashboard = new Form1();
            dashboard.Show();
            this.Hide();
        }



        private void label1_Click_1(object sender, EventArgs e)
        {
               
            searchflight dashboard = new searchflight();
            dashboard.Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            searchflight dashboard = new searchflight();
            dashboard.Show();
            this.Hide();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            Profile dashboard = new Profile();
            dashboard.Show();
        }

        private void picdash_Click_1(object sender, EventArgs e)
        {
            home dashboard = new home();
            dashboard.Show();
            this.Hide();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            Profile dashboard = new Profile();
            dashboard.Show();
            
        }

        private void picprofile_Click_1(object sender, EventArgs e)
        {
            Payment dashboard = new Payment();
            dashboard.Show();
            this.Hide();
        }

        private void piclagout_Click_1(object sender, EventArgs e)
        {
            Form1 dashboard = new Form1();
            dashboard.Show();
            this.Hide();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            Profile dashboard = new Profile();
            dashboard.Show();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}
