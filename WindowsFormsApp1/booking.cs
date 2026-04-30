using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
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
            picdash.Cursor = Cursors.Hand;
            piclagout.Cursor = Cursors.Hand;
            picprofile.Cursor = Cursors.Hand;
        }


        string seat = "";




        private void booking_Load(object sender, EventArgs e)
        {
            takbo();
            

        }

        private void a1_CheckedChanged(object sender, EventArgs e)
        {
            seat = "A1"; upuan.Text = "" + seat;

        }

        private void b1_CheckedChanged(object sender, EventArgs e)
        {
            seat = "B1"; upuan.Text = "" + seat;

        }

        private void c1_CheckedChanged(object sender, EventArgs e)
        {
            seat = "C1"; upuan.Text = "" + seat;

        }

        private void d1_CheckedChanged(object sender, EventArgs e)
        {
            seat = "D1"; upuan.Text = "" + seat;

        }

        private void e1_CheckedChanged(object sender, EventArgs e)
        {
            seat = "E1"; upuan.Text = "" + seat;

        }

        private void f1_CheckedChanged(object sender, EventArgs e)
        {
            seat = "F1"; upuan.Text = "" + seat;

        }

        private void a2_CheckedChanged(object sender, EventArgs e)
        {
            seat = "A2"; upuan.Text = "" + seat;

        }

        private void b2_CheckedChanged(object sender, EventArgs e)
        {
            seat = "B2"; upuan.Text = "" + seat;

        }

        private void c2_CheckedChanged(object sender, EventArgs e)
        {
            seat = "C2"; upuan.Text = "" + seat;

        }

        private void d2_CheckedChanged(object sender, EventArgs e)
        {
            seat = "D2"; upuan.Text = "" + seat;

        }

        private void e2_CheckedChanged(object sender, EventArgs e)
        {
            seat = "E2"; upuan.Text = "" + seat;

        }

        private void f2_CheckedChanged(object sender, EventArgs e)
        {
            seat = "F2"; upuan.Text = "" + seat;

        }

        private void a3_CheckedChanged(object sender, EventArgs e)
        {
            seat = "A3"; upuan.Text = "" + seat;

        }

        private void b3_CheckedChanged(object sender, EventArgs e)
        {
            seat = "B3"; upuan.Text = "" + seat;

        }

        private void c3_CheckedChanged(object sender, EventArgs e)
        {
            seat = "C3"; upuan.Text = "" + seat;

        }

        private void d3_CheckedChanged(object sender, EventArgs e)
        {
            seat = "D3"; upuan.Text = "" + seat;

        }

        private void e3_CheckedChanged(object sender, EventArgs e)
        {
            seat = "E3"; upuan.Text = "" + seat;

        }

        private void f3_CheckedChanged(object sender, EventArgs e)
        {
            seat = "F3"; upuan.Text = "" + seat;

        }






        private void takbo()
        {

            //DITTOOOO SAAAA TAAASS NGGG DBCOONEECTT
            int currentId = WindowsFormsApp1.Form1.UserSession.ClientID;
            DBConnect db = new DBConnect();

            try
            {

                db.Open();

                string query = "SELECT `fullname` FROM `clients` WHERE `id` = @id";
                string query1 = "SELECT `username` FROM `clients` WHERE `id` = @id";

                string query2 = "SELECT `money` FROM `clients` WHERE `id` = @id"; // New query for address
                string query3 = "SELECT `mobilenum` FROM `clients` WHERE `id` = @id"; // New query for address

                string query4 = "SELECT `current_flight` FROM `clients` WHERE `id` = @id"; // New query for address
                string query5 = "SELECT `date_of_flight` FROM `clients` WHERE `id` = @id"; // New query for address
                string query6 = "SELECT `cost_of_flight` FROM `clients` WHERE `id` = @id"; // New query for address

                string query7 = "SELECT `seat_of_flight` FROM `clients` WHERE `id` = @id"; // New query for address

                MySqlCommand cmd = new MySqlCommand(query, db.Connection);
                MySqlCommand cmd1 = new MySqlCommand(query1, db.Connection);

                MySqlCommand cmd2 = new MySqlCommand(query2, db.Connection); // Command for address
                MySqlCommand cmd3 = new MySqlCommand(query3, db.Connection); // Command for address

                MySqlCommand cmd4 = new MySqlCommand(query4, db.Connection);
                MySqlCommand cmd5 = new MySqlCommand(query5, db.Connection);
                MySqlCommand cmd6 = new MySqlCommand(query6, db.Connection);

                MySqlCommand cmd7 = new MySqlCommand(query7, db.Connection);




                cmd.Parameters.AddWithValue("@id", currentId);
                cmd1.Parameters.AddWithValue("@id", currentId);

                cmd2.Parameters.AddWithValue("@id", currentId);
                cmd3.Parameters.AddWithValue("@id", currentId);

                cmd4.Parameters.AddWithValue("@id", currentId);
                cmd5.Parameters.AddWithValue("@id", currentId);
                cmd6.Parameters.AddWithValue("@id", currentId);

                cmd7.Parameters.AddWithValue("@id", currentId);



                object result = cmd.ExecuteScalar();   
                object result1 = cmd1.ExecuteScalar(); 

                object result2 = cmd2.ExecuteScalar();
                object result3 = cmd3.ExecuteScalar();

                object result4 = cmd4.ExecuteScalar();
                object result5 = cmd5.ExecuteScalar();
                object result6 = cmd6.ExecuteScalar();

                object result7 = cmd7.ExecuteScalar();

                if (result != null && result != DBNull.Value && result1 != null && result1 != DBNull.Value && result1 != null && result1 != DBNull.Value && result3 != null && result3 != DBNull.Value && result4 != null && result4 != DBNull.Value && result5 != null && result5 != DBNull.Value && result6 != null && result6 != DBNull.Value && result7 != null && result7  != DBNull.Value)
                {
                    pangalan.Text = result.ToString();
                    email.Text = result1.ToString();
                    pera.Text = result2.ToString();
                    phonenumber.Text = result3.ToString();

                    curentflightlabel.Text = result4.ToString();
                    dateoraraw.Text = result5.ToString();
                    money.Text = result6.ToString();

                    upuan.Text = result7.ToString();
                    

                    pangalan.Visible = true;
                    email.Visible = true;
                    pera.Visible = true;
                    phonenumber.Visible = true;
                    curentflightlabel.Visible = true;
                    dateoraraw.Visible = true;
                    money.Visible = true;
                    upuan.Visible = true;

                }
                else
                {
                    pangalan.Text = "No address found";
                    email.Text = "No fullname found";
                    pera.Text = "No money found";
                    phonenumber.Text = "No phone number found";
                    curentflightlabel.Text = "No current flight found";
                    dateoraraw.Text = "No date of flight found";
                    money.Text = "0.00";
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

        private void A1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void upuan_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {
            
            
            int loggedInId = WindowsFormsApp1.Form1.UserSession.ClientID; // Siguraduhing tama ang path
            DBConnect db = new DBConnect();
            

            try
            {
                db.Open();

                // Step 1: I-update ang Seat ng flight
                string query = "UPDATE clients SET seat_of_flight=@seat WHERE id=@id";
                MySqlCommand cmd = new MySqlCommand(query, db.Connection);
                cmd.Parameters.AddWithValue("@seat", upuan.Text);
                cmd.Parameters.AddWithValue("@id", loggedInId);

                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    // Step 2: Kunin ang kasalukuyang pera ng client
                    string query2 = "SELECT `money` FROM `clients` WHERE `id` = @id";
                    MySqlCommand cmd2 = new MySqlCommand(query2, db.Connection);
                    cmd2.Parameters.AddWithValue("@id", loggedInId);
                    object result2 = cmd2.ExecuteScalar();

                    if (result2 != null && result2 != DBNull.Value)
                    {
                        decimal currentMoney = Convert.ToDecimal(result2);
                        decimal flightCost = Convert.ToDecimal(money.Text);
                        decimal total = currentMoney - flightCost;

                        // Step 3: I-update ang bagong balance sa database
                        string query3 = "UPDATE clients SET money=@money WHERE id=@id";
                        MySqlCommand cmd3 = new MySqlCommand(query3, db.Connection);
                        cmd3.Parameters.AddWithValue("@id", loggedInId);
                        cmd3.Parameters.AddWithValue("@money", total);

                        // CRITICAL: Kailangan itong i-execute para pumasok sa database
                        cmd3.ExecuteNonQuery();

                        MessageBox.Show("Purchase successful. Remaining balance: " + total);

                        Profile profileForm = new Profile();
                        profileForm.Show();
                        this.Hide();
                    }
                }
                else
                {
                    MessageBox.Show("No changes were made. Please check if the ID is valid.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating record: " + ex.Message);
            }
            finally
            {
                db.Close();
            }





        }

        private void picdash_Click_1(object sender, EventArgs e)
        {
            Form1 dashboard = new Form1();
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
    }
}
