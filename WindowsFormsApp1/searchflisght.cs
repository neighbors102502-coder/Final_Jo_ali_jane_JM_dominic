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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace WindowsFormsApp1
{

    

    public partial class searchflight : Form
    {
        public searchflight()
        {
            InitializeComponent();
            label10.Cursor = Cursors.Hand;
            label7.Cursor = Cursors.Hand;
            label8.Cursor = Cursors.Hand;
            label9.Cursor = Cursors.Hand;
            pictureBox1.Cursor = Cursors.Hand;
            pictureBox2.Cursor = Cursors.Hand;
            pictureBox3.Cursor = Cursors.Hand;
            pictureBox4.Cursor = Cursors.Hand;
            pictureBox5.Cursor = Cursors.Hand;
            picdash.Cursor = Cursors.Hand;
            piclagout.Cursor = Cursors.Hand;
            picprofile.Cursor = Cursors.Hand;
        }

        private void label8_Click(object sender, EventArgs e)
        {
            lugar = "Western Visayas";
            araw = "May - 08 - 2026 (10am)";
            presyo = "2800";
            UpdatePreviewLabels();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            lugar = "Metro Manila";
            araw = "April - 30 - 2026 (7am)";
            presyo = "2000";
            UpdatePreviewLabels();

        }

        private void label9_Click(object sender, EventArgs e)
        {
            lugar = "Davao Occidental";
            araw = "June - 21 - 2026 (5am)";
            presyo = "3500";
            UpdatePreviewLabels();

        }

        private void UpdatePreviewLabels()
        {

            kailanpupunta.Text = araw;
            saanpapunta.Text = lugar;
            etobayad.Text = presyo;

            from_address.Visible = true;
            kailanpupunta.Visible = true;
            saanpapunta.Visible = true;
            etobayad.Visible = true;
        }

        private void label10_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(saanpapunta.Text) || string.IsNullOrEmpty(kailanpupunta.Text))
            {
                MessageBox.Show("Please select a flight first.");
                return;
            }

            int loggedInId = WindowsFormsApp1.Form1.UserSession.ClientID;
            DBConnect db = new DBConnect();

            try
            {
                db.Open();

                // Simple UPDATE lang sa 'clients' table. 
                // Tinanggal ang JOIN sa 'ticket' dahil doon nanggagaling ang error.
                string query = @"UPDATE clients 
                         SET current_flight = @flight, 
                             date_of_flight = @date, 
                             cost_of_flight = @cost 
                         WHERE id = @id";

                MySqlCommand cmd = new MySqlCommand(query, db.Connection);

                // Siguraduhing galing sa preview labels ang values
                cmd.Parameters.AddWithValue("@flight", saanpapunta.Text);
                cmd.Parameters.AddWithValue("@date", kailanpupunta.Text);
                cmd.Parameters.AddWithValue("@cost", etobayad.Text);
                cmd.Parameters.AddWithValue("@id", loggedInId);

                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Flight information updated successfully!");

                    // Lipat na sa Booking Form para sa Seat Selection
                    booking bookingForm = new booking();
                    bookingForm.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("No record found for ID: " + loggedInId);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }
            finally
            {
                db.Close();
            }

        }
        

        private void searchflight_Load(object sender, EventArgs e)
        {

            GetPassengerAddress();
            kailanpupunta.Text = araw;
            saanpapunta.Text = lugar;


        }


        private void GetPassengerAddress()
        {

            int currentId = WindowsFormsApp1.Form1.UserSession.ClientID;
            DBConnect db = new DBConnect();

            try
            {
                db.Open();

                string query = "SELECT `postalcode` FROM `clients` WHERE `id` = @id";
                string query1 = "SELECT `fullname` FROM `clients` WHERE `id` = @id";

                MySqlCommand cmd = new MySqlCommand(query, db.Connection);
                MySqlCommand cmd1 = new MySqlCommand(query1, db.Connection);

                cmd.Parameters.AddWithValue("@id", currentId);
                cmd1.Parameters.AddWithValue("@id", currentId);

                object result = cmd.ExecuteScalar();   // Fetches address
                object result1 = cmd1.ExecuteScalar(); // Fetches fullname (Corrected from 'cmd' to 'cmd1')

                if (result != null && result != DBNull.Value && result1 != null && result1 != DBNull.Value)
                {
                    from_address.Text = result.ToString();
                    passanger.Text = result1.ToString();

                    // Ensure they are visible when loaded
                    from_address.Visible = true;
                    passanger.Visible = true;
                }
                else
                {
                    from_address.Text = "No address found";
                    passanger.Text = "No fullname found";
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

        private void pictureBox3_Click_1(object sender, EventArgs e)
        {
            dashleft.Visible = false;
            panel1.Visible = true;
            pictureBox2.Visible = true;
        }

        private void picdash_Click(object sender, EventArgs e)
        {
            home dashboard = new home();
            dashboard.Show();
            this.Hide();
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

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            Profile dashboard = new Profile();
            dashboard.Show();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }


        string lugar = "";
        string araw = "";   
        string presyo = "";
        

        

        
        

        private void date_Click(object sender, EventArgs e)
        {

        }

        

        

        

        private void from_address_Click(object sender, EventArgs e)
        {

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
    }
}
