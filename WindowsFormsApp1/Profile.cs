using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QRCoder;
using MySql.Data.MySqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace WindowsFormsApp1
{
    public partial class Profile : Form
    {


        public Profile()
        {
            InitializeComponent();
        }
       

        private void Profile_Load(object sender, EventArgs e)
        {
            takbo();
            showQrCode("https://neighbors102502-coder.github.io/receipt/");
            
        }

        private void showQrCode(string code)
        {
            QRCodeGenerator qrCodeGen = new QRCodeGenerator();
            QRCodeData codeData = qrCodeGen.CreateQrCode(code, QRCodeGenerator.ECCLevel.Q);
            QRCode qrCode = new QRCode(codeData);

            Bitmap qrCodeImage = qrCode.GetGraphic(5, Color.Black, Color.White, true);

            pictureBox2.Image = qrCodeImage;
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
                string query1 = "SELECT `postalcode` FROM `clients` WHERE `id` = @id";

                string query2 = "SELECT `current_flight` FROM `clients` WHERE `id` = @id"; // New query for address
                string query3 = "SELECT `date_of_flight` FROM `clients` WHERE `id` = @id"; // New query for address

                string query4 = "SELECT `seat_of_flight` FROM `clients` WHERE `id` = @id"; // New query for address
                string query5 = "SELECT `money` FROM `clients` WHERE `id` = @id"; // New query for address
                string query6 = "SELECT `fullname` FROM `clients` WHERE `id` = @id"; // New query for address


                MySqlCommand cmd = new MySqlCommand(query, db.Connection);
                MySqlCommand cmd1 = new MySqlCommand(query1, db.Connection);

                MySqlCommand cmd2 = new MySqlCommand(query2, db.Connection); // Command for address
                MySqlCommand cmd3 = new MySqlCommand(query3, db.Connection); // Command for address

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


                if (result != null && result != DBNull.Value && result1 != null && result1 != DBNull.Value && result1 != null && result1 != DBNull.Value && result3 != null && result3 != DBNull.Value && result4 != null && result4 != DBNull.Value && result5 != null && result5 != DBNull.Value && result6 != null && result6 != DBNull.Value )
                {
                    fullpangalan.Text = result.ToString();
                    tagasaan.Text = result1.ToString();
                    saanpapunta.Text = result2.ToString();
                    datenglakbay.Text = result3.ToString();

                    luklukan.Text = result4.ToString();
                    peramo.Text = result5.ToString();
                    pangalanulit.Text = result6.ToString();



                    fullpangalan.Visible = true;
                    tagasaan.Visible = true;
                    saanpapunta.Visible = true;
                    datenglakbay.Visible = true;
                    luklukan.Visible = true;
                    peramo.Visible = true;
                    pangalanulit.Visible = true;

                }
                else
                {
                    MessageBox.Show("No data found for the current user.");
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
            pictureBox2.Size = new Size(250, 250);
            pictureBox2.Location = new Point((this.ClientSize.Width - pictureBox2.Width) / 2, (this.ClientSize.Height - pictureBox2.Height) / 2);
            pictureBox5.Enabled = true;
            pictureBox5.Visible = true;
        }

        private void qrcode_Click(object sender, EventArgs e)
        {
            int loggedInId = WindowsFormsApp1.Form1.UserSession.ClientID;
            DBConnect db = new DBConnect();

            try
            {
                db.Open();

                // We pull the data directly from 'clients' based on the loggedInId 
                // and push it into the 'receipt' table columns a, b, c, and d.
                string query = @"UPDATE receipt 
                     SET 
                        a = (SELECT current_flight FROM clients WHERE id = @id),
                        b = (SELECT date_of_flight FROM clients WHERE id = @id),
                        c = (SELECT cost_of_flight FROM clients WHERE id = @id),
                        d = (SELECT seat_of_flight FROM clients WHERE id = @id)";

                MySqlCommand cmd = new MySqlCommand(query, db.Connection);
                cmd.Parameters.AddWithValue("@id", loggedInId);

                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Success: Receipt table updated with client data.");
                }
                else
                {
                    // If receipt table is totally empty, UPDATE won't work. 
                    // You would need an INSERT instead.
                    MessageBox.Show("Update failed. Ensure the receipt table has an existing row to update.");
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

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            pictureBox2.Location = new Point(307, 434);
            pictureBox2.Size = new Size(160, 156);
            pictureBox5.Enabled = false;
            pictureBox5.Visible = false;
        }

        private void labelpass_Click(object sender, EventArgs e)
        {

        }
    }
}
