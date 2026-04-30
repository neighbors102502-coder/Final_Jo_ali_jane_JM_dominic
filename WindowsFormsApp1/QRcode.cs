using System;

using System.Drawing;
using System.IO;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using QRCoder;
using WindowsFormsApp1;

namespace Online_Hotel_Booking_Dashboards
{
    public partial class MyQRCode : Form
    {

        

        string connString = "server=localhost;database=hotel_db;uid=root;pwd=;";

        // ================= LOAD QR ON FORM =================
        
        // ================= GENERATE QR =================
        
        // ================= DOWNLOAD QR =================
       

       
        private void btnMyQrCode_Click(object sender, EventArgs e)
        {
            MyQRCode qrCodeForm = new MyQRCode();
            qrCodeForm.Show();
            this.Hide();
        }

        private void pictureBoxQRCode_Click(object sender, EventArgs e)
        {

        }
    }
}