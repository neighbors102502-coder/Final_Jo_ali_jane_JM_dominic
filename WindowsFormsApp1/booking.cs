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

namespace WindowsFormsApp1
{
    public partial class booking : Form
    {
        public booking()
        {
            InitializeComponent();
            pictureBox1.Cursor = Cursors.Hand;
            pictureBox2.Cursor = Cursors.Hand;
            pictureBox3.Cursor = Cursors.Hand;
            pictureBox4.Cursor = Cursors.Hand;
            picbook.Cursor = Cursors.Hand;
            picdash.Cursor = Cursors.Hand;
            piclagout.Cursor = Cursors.Hand;
            picprofile.Cursor = Cursors.Hand;
            picsearch.Cursor = Cursors.Hand;
        }


        private void booking_Load(object sender, EventArgs e)
        {
            GetPassengerAddress();
            
        }

        private void GetPassengerAddress()
        {

            int currentId = WindowsFormsApp1.Form1.UserSession.ClientID;
            DBConnect db = new DBConnect();

            try
            {
                db.Open();

                string query = "SELECT `current_flight` FROM `clients` WHERE `id` = @id";
                string query1 = "SELECT `date_of_flight` FROM `clients` WHERE `id` = @id";
                string query2 = "SELECT `cost_of_flight` FROM `clients` WHERE `id` = @id";

                string query3 = "SELECT `fullname` FROM `clients` WHERE `id` = @id";
                string query4 = "SELECT `email` FROM `clients` WHERE `id` = @id";
                string query5 = "SELECT `phonenumber` FROM `clients` WHERE `id` = @id";
                string query6 = "SELECT `money` FROM `clients` WHERE `id` = @id";


                MySqlCommand cmd = new MySqlCommand(query, db.Connection);
                MySqlCommand cmd1 = new MySqlCommand(query1, db.Connection);
                MySqlCommand cmd2 = new MySqlCommand(query2, db.Connection);

                MySqlCommand cmd3 = new MySqlCommand(query3, db.Connection);
                MySqlCommand cmd4 = new MySqlCommand(query4, db.Connection);
                MySqlCommand cmd5 = new MySqlCommand(query5, db.Connection);
                MySqlCommand cmd6 = new MySqlCommand(query6, db.Connection);

                cmd.Parameters.AddWithValue("@id", currentId);
                cmd1.Parameters.AddWithValue("@id", currentId);
                cmd2.Parameters.AddWithValue("@id", currentId);

                cmd3.Parameters.AddWithValue("@id", currentId);
                cmd4.Parameters.AddWithValue("@id", currentId);
                cmd5.Parameters.AddWithValue("@id", currentId);
                cmd6.Parameters.AddWithValue("@id", currentId);

                object result = cmd.ExecuteScalar();   
                object result1 = cmd1.ExecuteScalar(); 
                object result2 = cmd2.ExecuteScalar(); 
                object result3 = cmd3.ExecuteScalar();
                object result4 = cmd4.ExecuteScalar();
                object result5 = cmd5.ExecuteScalar();
                object result6 = cmd6.ExecuteScalar();

                if (result != null && result != DBNull.Value && result1 != null && result1 != DBNull.Value && result2 != null && result2 != DBNull.Value)
                {
                    pangalan = result3.ToString();
                    email = result4.ToString();
                    phonenumber = result5.ToString();
                    money = result6.boolea();

                    curentflightlabel.Text = result.ToString();
                    dateoraraw.Text = result1.ToString();
                    money.Text = result2.ToString();

                    

                    lugar = curentflightlabel.Text;
                    araw = dateoraraw.Text;
                    presyo = money.Text;

                    a=pangalan.Text;
                    b=email.Text;
                    c=phonenumber.Text;
                    d=money.Text;

                }
                else
                {
                    curentflightlabel.Text = "No current flight found";
                    dateoraraw.Text = "No date found";
                    money.Text = "No cost found";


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

        private void picdash_Click(object sender, EventArgs e)
        {
            home dashboard = new home();
            dashboard.Show();
            this.Hide();
        }

        private void picsearch_Click(object sender, EventArgs e)
        {
            searchflight dashboard = new searchflight();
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

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            dashleft.Visible = false;
            panel1.Visible = true;
            pictureBox2.Visible = true;
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            dashleft.Visible = true;
            panel1.Visible = false;
            pictureBox3.Visible = true;
            pictureBox2.Visible = false;
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            Profile dashboard = new Profile();
            dashboard.Show();
        }
    }
}
