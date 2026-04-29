using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace WindowsFormsApp1
{
    



    public partial class Signup : Form
    {
        
       

        public Signup()
        {
            InitializeComponent();
            textBox3.UseSystemPasswordChar = true;
            textBox2.UseSystemPasswordChar = true;
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            
            

            Form1 form = new Form1();
            form.Show();
            this.Hide();


        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string email = textBox1.Text.Trim();

            //i use chatgpt to validate only the email address using regex pattern for @gmail.com domain (hindi ko mememorize yan)
            if (Regex.IsMatch(email, @"^[^@\s]+@gmail\.com$"))
            {
            }
            else
            {
                MessageBox.Show("Please enter a valid @gmail.com address.");
                return;
            }

            string username = textBox1.Text.Trim();
            string password = textBox2.Text.Trim();
            string cpass = textBox3.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }
            if (password != cpass)
            {
                MessageBox.Show("Password mismatch!");
                return;
            }

            DBConnect db = new DBConnect();
            try
            {
                db.Open();
                string query = "INSERT INTO clients (username, password) VALUES (@username, @password)";
                MySqlCommand cmd = new MySqlCommand(query, db.Connection);
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@password", password);

                cmd.ExecuteNonQuery();

                // CRITICAL FIX: Grab the new ID from the DB and save it to the global session
                long newlyCreatedId = cmd.LastInsertedId;
                UserSession.ClientID = Convert.ToInt32(newlyCreatedId);

                MessageBox.Show("Registered! Your ID is: " + UserSession.ClientID);


                // Open the fill-up/profile form AFTER saving the ID
                TemporaryProfile profileForm = new TemporaryProfile();
                profileForm.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                db.Close();
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            pictureBox1.Visible = false;
            pictureBox2.Visible = true;
            textBox3.UseSystemPasswordChar = false;
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            pictureBox1.Visible = true;
            pictureBox2.Visible = false;
            textBox3.UseSystemPasswordChar = true;
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            pictureBox3.Visible = false;
            pictureBox4.Visible = true;
            textBox2.UseSystemPasswordChar = true;
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            pictureBox3.Visible = true;
            pictureBox4.Visible = false;
            textBox2.UseSystemPasswordChar = false;
        }

        private void Signup_Load(object sender, EventArgs e)
        {

        }
    }
    public static class UserSession
    {
        public static int ClientID { get; set; }
    }

}
