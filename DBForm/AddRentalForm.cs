using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace DBForm
{
    public partial class AddRentalForm : Form
    {
        DataBase db = new DataBase();

        public AddRentalForm()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
        }

        private void AddRentalForm_Load(object sender, EventArgs e)
        {
            LoadComboBoxes();
            dateTimePickerStart.Value = DateTime.Now;
            dateTimePickerEnd.Value = DateTime.Now;
            textBoxStatus.Text = "Active";
        }

        private void LoadComboBoxes()
        {
            // Загрузка клиентов
            comboBoxClient.Items.Clear();
            db.openConnection();
            SqlCommand cmdClients = new SqlCommand("SELECT ClientID, FirstName + ' ' + LastName AS Name FROM Clients", db.GetConnection());
            SqlDataReader reader = cmdClients.ExecuteReader();
            while (reader.Read())
            {
                comboBoxClient.Items.Add(new ComboBoxItem(reader.GetString(1), reader.GetInt32(0)));
            }
            reader.Close();

            // Загрузка автомобилей
            SqlCommand cmdCars = new SqlCommand("SELECT CarID, Brand + ' ' + Model AS CarName FROM Cars", db.GetConnection());
            reader = cmdCars.ExecuteReader();
            while (reader.Read())
            {
                comboBoxCar.Items.Add(new ComboBoxItem(reader.GetString(1), reader.GetInt32(0)));
            }
            reader.Close();

            // Загрузка тарифов
            SqlCommand cmdRates = new SqlCommand("SELECT RateID, RateName FROM Rates", db.GetConnection());
            reader = cmdRates.ExecuteReader();
            while (reader.Read())
            {
                comboBoxRate.Items.Add(new ComboBoxItem(reader.GetString(1), reader.GetInt32(0)));
            }
            reader.Close();

            // Загрузка кассиров
            SqlCommand cmdEmployees = new SqlCommand("SELECT EmployeeID, FirstName + ' ' + LastName AS Name FROM Employees", db.GetConnection());
            reader = cmdEmployees.ExecuteReader();
            while (reader.Read())
            {
                comboBoxEmployee.Items.Add(new ComboBoxItem(reader.GetString(1), reader.GetInt32(0)));
            }
            reader.Close();
            db.closeConnection();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            if (comboBoxClient.SelectedItem == null ||
                comboBoxCar.SelectedItem == null ||
                comboBoxRate.SelectedItem == null ||
                comboBoxEmployee.SelectedItem == null)
            {
                MessageBox.Show("Все поля должны быть выбраны", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int clientId = ((ComboBoxItem)comboBoxClient.SelectedItem).Value;
            int carId = ((ComboBoxItem)comboBoxCar.SelectedItem).Value;
            int rateId = ((ComboBoxItem)comboBoxRate.SelectedItem).Value;
            int employeeId = ((ComboBoxItem)comboBoxEmployee.SelectedItem).Value;
            DateTime startDate = dateTimePickerStart.Value;
            DateTime? endDate = dateTimePickerEnd.Checked ? (DateTime?)dateTimePickerEnd.Value : null;
            string status = textBoxStatus.Text.Trim();
            decimal totalCost = 0;
            decimal.TryParse(textBoxTotalCost.Text, out totalCost);

            try
            {
                db.openConnection();
                string insertQuery = @"INSERT INTO Rentals 
                            (ClientID, CarID, RateID, EmployeeID, StartDate, EndDate, TotalCost, Status) 
                            VALUES (@client, @car, @rate, @employee, @start, @end, @cost, @status)";

                SqlCommand command = new SqlCommand(insertQuery, db.GetConnection());
                command.Parameters.AddWithValue("@client", clientId);
                command.Parameters.AddWithValue("@car", carId);
                command.Parameters.AddWithValue("@rate", rateId);
                command.Parameters.AddWithValue("@employee", employeeId);
                command.Parameters.AddWithValue("@start", startDate);
                command.Parameters.AddWithValue("@end", (object)endDate ?? DBNull.Value);
                command.Parameters.AddWithValue("@cost", totalCost);   // ← добавили сюда
                command.Parameters.AddWithValue("@status", status);

                command.ExecuteNonQuery();

                MessageBox.Show("Аренда добавлена", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Очистка полей для новой записи
                comboBoxClient.SelectedIndex = -1;
                comboBoxCar.SelectedIndex = -1;
                comboBoxRate.SelectedIndex = -1;
                comboBoxEmployee.SelectedIndex = -1;
                dateTimePickerStart.Value = DateTime.Now;
                dateTimePickerEnd.Value = DateTime.Now;
                textBoxStatus.Text = "Active";
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Ошибка при добавлении аренды:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                db.closeConnection();
            }
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
        private void CalculateTotalCost()
        {
            if (comboBoxRate.SelectedItem == null) return;

            int days = 1;
            if (dateTimePickerEnd.Checked)
            {
                days = (dateTimePickerEnd.Value.Date - dateTimePickerStart.Value.Date).Days;
                if (days <= 0) days = 1; // минимум 1 день
            }

            // Получаем цену за день из Rates
            db.openConnection();
            string query = "SELECT PricePerDay FROM Rates WHERE RateID=@rateId";
            SqlCommand cmd = new SqlCommand(query, db.GetConnection());
            cmd.Parameters.AddWithValue("@rateId", ((ComboBoxItem)comboBoxRate.SelectedItem).Value);
            object result = cmd.ExecuteScalar();
            db.closeConnection();

            if (result != null)
            {
                decimal pricePerDay = Convert.ToDecimal(result);
                textBoxTotalCost.Text = (pricePerDay * days).ToString("0.00");
            }
        }

        private void comboBoxRate_SelectedIndexChanged(object sender, EventArgs e)
        {
            CalculateTotalCost();
        }

        private void dateTimePickerStart_ValueChanged(object sender, EventArgs e)
        {
            CalculateTotalCost();
        }

        private void dateTimePickerEnd_ValueChanged(object sender, EventArgs e)
        {
            CalculateTotalCost();
        }
    }

    // Вспомогательный класс для отображения в ComboBox
    public class ComboBoxItem
    {
        public string Text { get; set; }
        public int Value { get; set; }

        public ComboBoxItem(string text, int value)
        {
            Text = text;
            Value = value;
        }

        public override string ToString()
        {
            return Text;
        }
    }

}
