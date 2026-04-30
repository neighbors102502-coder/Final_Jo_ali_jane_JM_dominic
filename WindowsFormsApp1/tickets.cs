using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class tickets : Form
    {
        public tickets()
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

        private void picbook_Click(object sender, EventArgs e)
        {
            booking dashboard = new booking();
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

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void tickets_Load(object sender, EventArgs e)
        {
            takbotakbo();
        }

        private void takbotakbo()
        {
            int loggedInId = WindowsFormsApp1.Form1.UserSession.ClientID;
            DBConnect db = new DBConnect();
            try
            {
                db.Open();

                // SELECT dapat dito para makuha ang data at maipakita sa DataGridView
                // Kukunin natin ang ticket details base sa code_of_client na match sa ID ng user
                string query = @"SELECT t.current_flight, t.seat_of_flight, t.date_of_flight 
                         FROM ticket t
                         INNER JOIN clients c ON t.code_of_client = c.code_of_client 
                         WHERE c.id = @id";

                MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);
                cmd.Parameters.AddWithValue("@id", loggedInId);

                MySql.Data.MySqlClient.MySqlDataAdapter adapter = new MySql.Data.MySqlClient.MySqlDataAdapter(cmd);
                System.Data.DataTable table = new System.Data.DataTable();
                adapter.Fill(table);

                // I-bind ang table sa DataGridView
                dataGridView1.DataSource = table;

                // I-set ang Header Text (Siguraduhin na ang columns ay nag-eexist sa SELECT query sa itaas)
                if (dataGridView1.Columns.Contains("current_flight"))
                    dataGridView1.Columns["current_flight"].HeaderText = "Flight";

                if (dataGridView1.Columns.Contains("seat_of_flight"))
                    dataGridView1.Columns["seat_of_flight"].HeaderText = "Seat Number";

                if (dataGridView1.Columns.Contains("date_of_flight"))
                    dataGridView1.Columns["date_of_flight"].HeaderText = "Departure Date";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error displaying tickets: " + ex.Message);
            }
            finally
            {
                db.Close();
            }
        }
    }
}
