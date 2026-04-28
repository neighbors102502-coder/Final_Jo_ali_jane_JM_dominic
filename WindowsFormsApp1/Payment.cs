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
    public partial class Payment : Form
    {
        public Payment()
        {
            InitializeComponent();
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

        private void picticket_Click(object sender, EventArgs e)
        {
            tickets dashboard = new tickets();
            dashboard.Show();
            this.Hide();
        }

        private void piclagout_Click(object sender, EventArgs e)
        {
            Form1 dashboard = new Form1();
            dashboard.Show();
            this.Hide();
        }
    }
}
