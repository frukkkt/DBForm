using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DBForm
{
    public partial class Tables : Form
    {
        public Tables()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Rates form = new Rates();
            form.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Cars form = new Cars();
            form.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Employees form = new Employees();
            form.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Payments form = new Payments();
            form.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Rentals form = new Rentals();
            form.Show();
        }
    }
}
