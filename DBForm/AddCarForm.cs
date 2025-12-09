using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace DBForm
{
    public partial class AddCarForm : Form
    {
        DataBase db = new DataBase();

        public AddCarForm()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
        }

        private void AddCarForm_Load(object sender, EventArgs e)
        {

        }


        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                string brand = textBox1.Text.Trim();
                string model = textBox2.Text.Trim();
                string vin = textBox3.Text.Trim();
                string license = textBox4.Text.Trim();
                string status = textBox5.Text.Trim();

                if (!int.TryParse(textBox6.Text, out int year))
                {
                    MessageBox.Show("Год выпуска должен быть числом", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (year < 1980 || year > DateTime.Now.Year)
                {
                    MessageBox.Show($"Год выпуска должен быть между 1980 и {DateTime.Now.Year}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (string.IsNullOrEmpty(brand) || string.IsNullOrEmpty(model) || string.IsNullOrEmpty(vin) || string.IsNullOrEmpty(license))
                {
                    MessageBox.Show("Поля Марка, Модель, VIN и Номер обязательны для заполнения", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (string.IsNullOrEmpty(status)) status = "Available";

                db.openConnection();
                string addQuery = "INSERT INTO Cars (Brand, Model, YearOfIssue, VIN, LicensePlate, Status) " +
                                  "VALUES (@brand, @model, @year, @vin, @license, @status)";
                SqlCommand command = new SqlCommand(addQuery, db.GetConnection());
                command.Parameters.AddWithValue("@brand", brand);
                command.Parameters.AddWithValue("@model", model);
                command.Parameters.AddWithValue("@year", year);
                command.Parameters.AddWithValue("@vin", vin);
                command.Parameters.AddWithValue("@license", license);
                command.Parameters.AddWithValue("@status", status);

                command.ExecuteNonQuery();

                MessageBox.Show("Автомобиль добавлен", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627) // Нарушение уникальности
                {
                    MessageBox.Show("VIN или номер автомобиля уже существует", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show($"Ошибка при добавлении автомобиля:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            finally
            {
                db.closeConnection();
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}
