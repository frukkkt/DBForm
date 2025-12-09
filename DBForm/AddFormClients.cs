using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace DBForm
{
    public partial class AddFormClients : Form
    {
        DataBase db = new DataBase();
        public AddFormClients()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                db.openConnection();
                var name = textBox1.Text;
                var last_name = textBox2.Text;
                var phone = textBox3.Text;
                var email = textBox4.Text;
                var passport = textBox5.Text;

                var addQuery = $"insert into Clients (FirstName, LastName, Phone, Email, PassportNumber) " +
                              $"values ('{name}', '{last_name}', '{phone}', '{email}', '{passport}')";

                var command = new SqlCommand(addQuery, db.GetConnection());
                command.ExecuteNonQuery();

                MessageBox.Show("Запись создана", "Сообщение", MessageBoxButtons.OK);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении записи:\n{ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                db.closeConnection();
            }
        }

        private void AddFormClients_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

// if(int.TryParse(textbox.text, out var_name))
//{

//}