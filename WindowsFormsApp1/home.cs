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
            picbook.Cursor = Cursors.Hand;
            picdash.Cursor = Cursors.Hand;
            piclagout.Cursor = Cursors.Hand;
            picprofile.Cursor = Cursors.Hand;
            picsearch.Cursor = Cursors.Hand;

        }

        private void home_Load(object sender, EventArgs e)
        {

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
            tickets dashboard = new tickets();
            dashboard.Show();
            this.Hide();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            Profile dashboard = new Profile();
            dashboard.Show();
        }
    }
}
