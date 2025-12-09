using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace DBForm
{
    public partial class AddRateForm : Form
    {
        DataBase db = new DataBase();

        public AddRateForm()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
        }

        private void AddRateForm_Load(object sender, EventArgs e)
        {

        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            string rateName = textBoxRateName.Text.Trim();
            string priceText = textBoxPrice.Text.Trim();

            if (string.IsNullOrEmpty(rateName))
            {
                MessageBox.Show("Название тарифа обязательно для заполнения", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!decimal.TryParse(priceText, out decimal price) || price <= 0)
            {
                MessageBox.Show("Цена за день должна быть числом больше 0", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                db.openConnection();
                string addQuery = "INSERT INTO Rates (RateName, PricePerDay) VALUES (@rateName, @price)";
                SqlCommand command = new SqlCommand(addQuery, db.GetConnection());
                command.Parameters.AddWithValue("@rateName", rateName);
                command.Parameters.AddWithValue("@price", price);

                command.ExecuteNonQuery();

                MessageBox.Show("Тариф добавлен", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Очистка полей после добавления
                textBoxRateName.Clear();
                textBoxPrice.Clear();
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Ошибка при добавлении тарифа:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                db.closeConnection();
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
