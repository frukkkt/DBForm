using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DBForm
{
    public partial class Views : Form
    {
        public Views()
        {
            InitializeComponent();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            View_CarRentalCount form = new View_CarRentalCount();
            form.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ViewCar_Client form = new ViewCar_Client();
            form.Show();
        }

        private void Views_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            ViewEmployeeRental form = new ViewEmployeeRental();
            form.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            View_AvailableCars form = new View_AvailableCars();
            form.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            View_ClientPayments form = new View_ClientPayments();
            form.Show();
        }
    }
}
