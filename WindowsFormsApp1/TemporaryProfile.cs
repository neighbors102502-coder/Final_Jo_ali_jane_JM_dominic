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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using static WindowsFormsApp1.Form1;

namespace WindowsFormsApp1
{
    public partial class TemporaryProfile : Form
    {

        public TemporaryProfile()
        {
            InitializeComponent();
            label1.Cursor = Cursors.Hand;

        }


        private void m_check_Click(object sender, EventArgs e)
        {
            

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
         
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
          

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        

        private void label1_Click(object sender, EventArgs e)
        {

            string val1 = textBox1.Text;
            string val2 = textBox2.Text;
            string val3 = textBox3.Text;
            string name = textBox1.Text;
            string address = textBox4.Text;
            string postal = textBox2.Text;
            string mobile = textBox3.Text;
            string finalGender = "";

            if (checkBox1.Checked) 
            {
                finalGender = "F";
              
               
            }
            else if (checkBox2.Checked) 
            {
                finalGender = "M";
                
              
            }
            else
            {
                MessageBox.Show("Please select a gender before submitting.");
                return;
            }

            int loggedInId = WindowsFormsApp1.UserSession.ClientID;
            DBConnect db = new DBConnect();
            try
            {
                db.Open();

                string query = "UPDATE clients SET fullname=@name, gender=@gender, address=@address, " +
                               "postalcode=@postal, mobilenum=@mobile WHERE id=@id";

                MySqlCommand cmd = new MySqlCommand(query, db.Connection);

                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@gender", finalGender);
                cmd.Parameters.AddWithValue("@address", address);
                cmd.Parameters.AddWithValue("@postal", postal);
                cmd.Parameters.AddWithValue("@mobile", mobile);

                cmd.Parameters.AddWithValue("@id", loggedInId);

                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Account details updated successfully for Client ID: " + loggedInId);
                    home profileForm = new home();
                    profileForm.Show();
                    this.Hide();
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

            if (string.IsNullOrWhiteSpace(val1) ||
                string.IsNullOrWhiteSpace(val2) ||
                string.IsNullOrWhiteSpace(val3))
            {
                MessageBox.Show("Please enter all the required fields.");
                return; 
            }

           

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void m_notcheck_Click(object sender, EventArgs e)
        {
          
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void TemporaryProfile_Load(object sender, EventArgs e)
        {

        }

        public static class UserSession
        {
            public static int ClientID { get; set; }
        }
    }
}
