using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace DBForm
{

    public partial class Rentals : Form
    {
        DataBase dB = new DataBase();
        int selectedRow;

        public Rentals()
        {
            InitializeComponent();
        }

        private void Rentals_Load(object sender, EventArgs e)
        {
            CreateColumns();
            RefreshDataGrid(dataGridView_Rentals);
            LoadComboBoxes();
        }

        private void CreateColumns()
        {
            dataGridView_Rentals.Columns.Add("RentalID", "ID");
            dataGridView_Rentals.Columns.Add("ClientID", "Клиент");
            dataGridView_Rentals.Columns.Add("CarID", "Автомобиль");
            dataGridView_Rentals.Columns.Add("RateID", "Тариф");
            dataGridView_Rentals.Columns.Add("EmployeeID", "Кассир");
            dataGridView_Rentals.Columns.Add("StartDate", "Дата начала");
            dataGridView_Rentals.Columns.Add("EndDate", "Дата окончания");
            dataGridView_Rentals.Columns.Add("TotalCost", "Итоговая стоимость");
            dataGridView_Rentals.Columns.Add("Status", "Статус");
            dataGridView_Rentals.Columns.Add("IsNew", string.Empty);
        }

        private void ClearFields()
        {
            textBoxID.Clear();
            comboBoxClient.SelectedIndex = -1;
            comboBoxCar.SelectedIndex = -1;
            comboBoxRate.SelectedIndex = -1;
            comboBoxEmployee.SelectedIndex = -1;
            dateTimePickerStart.Value = DateTime.Now;
            dateTimePickerEnd.Value = DateTime.Now;
            textBoxTotalCost.Clear();
            textBoxStatus.Clear();
        }

        private void ReadSingleRow(DataGridView dgw, IDataRecord record)
        {
            dgw.Rows.Add(
                record.GetInt32(0), // RentalID
                record.GetInt32(1), // ClientID
                record.GetInt32(2), // CarID
                record.GetInt32(3), // RateID
                record.GetInt32(4), // EmployeeID
                record.GetDateTime(5), // StartDate
                record.IsDBNull(6) ? null : (object)record.GetDateTime(6), // EndDate
                record.IsDBNull(7) ? 0 : record.GetDecimal(7), // TotalCost
                record.GetString(8), // Status
                RowState.ModifiedNew
            );
        }

        private void RefreshDataGrid(DataGridView dgw)
        {
            dgw.Rows.Clear();
            string query = "SELECT * FROM Rentals";
            SqlCommand cmd = new SqlCommand(query, dB.GetConnection());
            dB.openConnection();
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                ReadSingleRow(dgw, reader);
            }
            reader.Close();
        }

        private void LoadComboBoxes()
        {
            // Загрузка клиентов
            comboBoxClient.Items.Clear();
            string queryClients = "SELECT ClientID, FirstName + ' ' + LastName AS Name FROM Clients";
            SqlCommand cmdClients = new SqlCommand(queryClients, dB.GetConnection());
            dB.openConnection();
            SqlDataReader reader = cmdClients.ExecuteReader();
            while (reader.Read())
            {
                comboBoxClient.Items.Add(new { ID = reader.GetInt32(0), Name = reader.GetString(1) });
            }
            reader.Close();
            dB.closeConnection();

            // Аналогично загрузка Car, Rate, Employee
            // comboBoxCar, comboBoxRate, comboBoxEmployee
        }

        private void dataGridView_Rentals_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            selectedRow = e.RowIndex;
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView_Rentals.Rows[selectedRow];
                textBoxID.Text = row.Cells[0].Value.ToString();
                comboBoxClient.SelectedValue = row.Cells[1].Value;
                comboBoxCar.SelectedValue = row.Cells[2].Value;
                comboBoxRate.SelectedValue = row.Cells[3].Value;
                comboBoxEmployee.SelectedValue = row.Cells[4].Value;
                dateTimePickerStart.Value = Convert.ToDateTime(row.Cells[5].Value);
                if (row.Cells[6].Value != null)
                    dateTimePickerEnd.Value = Convert.ToDateTime(row.Cells[6].Value);
                textBoxTotalCost.Text = row.Cells[7].Value.ToString();
                textBoxStatus.Text = row.Cells[8].Value.ToString();
            }
        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            RefreshDataGrid(dataGridView_Rentals);
            ClearFields();
        }

        private void buttonDeleteRow_Click(object sender, EventArgs e)
        {
            if (dataGridView_Rentals.CurrentCell == null) return;
            int index = dataGridView_Rentals.CurrentCell.RowIndex;
            dataGridView_Rentals.Rows[index].Visible = false;
            dataGridView_Rentals.Rows[index].Cells[9].Value = RowState.Deleted;
            ClearFields();
        }

        private void UpdateDB()
        {
            dB.openConnection();

            for (int i = 0; i < dataGridView_Rentals.Rows.Count; i++)
            {
                var rowState = (RowState)dataGridView_Rentals.Rows[i].Cells[9].Value;

                if (rowState == RowState.Deleted)
                {
                    try
                    {
                        int id = Convert.ToInt32(dataGridView_Rentals.Rows[i].Cells[0].Value);
                        string deleteQuery = $"DELETE FROM Rentals WHERE RentalID=@id";
                        using (SqlCommand cmd = new SqlCommand(deleteQuery, dB.GetConnection()))
                        {
                            cmd.Parameters.AddWithValue("@id", id);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Не удалось удалить запись: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }

                if (rowState == RowState.Modified)
                {
                    try
                    {
                        int id = Convert.ToInt32(dataGridView_Rentals.Rows[i].Cells[0].Value);
                        int clientId = Convert.ToInt32(dataGridView_Rentals.Rows[i].Cells[1].Value);
                        int carId = Convert.ToInt32(dataGridView_Rentals.Rows[i].Cells[2].Value);
                        int rateId = Convert.ToInt32(dataGridView_Rentals.Rows[i].Cells[3].Value);
                        int employeeId = Convert.ToInt32(dataGridView_Rentals.Rows[i].Cells[4].Value);
                        DateTime startDate = Convert.ToDateTime(dataGridView_Rentals.Rows[i].Cells[5].Value);
                        object endDate = dataGridView_Rentals.Rows[i].Cells[6].Value ?? DBNull.Value;
                        decimal totalCost = Convert.ToDecimal(dataGridView_Rentals.Rows[i].Cells[7].Value);
                        string status = dataGridView_Rentals.Rows[i].Cells[8].Value.ToString();

                        string updateQuery = @"UPDATE Rentals SET 
                    ClientID=@client, CarID=@car, RateID=@rate, EmployeeID=@employee, 
                    StartDate=@start, EndDate=@end, TotalCost=@cost, Status=@status
                    WHERE RentalID=@id";

                        using (SqlCommand cmd = new SqlCommand(updateQuery, dB.GetConnection()))
                        {
                            cmd.Parameters.AddWithValue("@client", clientId);
                            cmd.Parameters.AddWithValue("@car", carId);
                            cmd.Parameters.AddWithValue("@rate", rateId);
                            cmd.Parameters.AddWithValue("@employee", employeeId);
                            cmd.Parameters.AddWithValue("@start", startDate);
                            cmd.Parameters.AddWithValue("@end", endDate);
                            cmd.Parameters.AddWithValue("@cost", totalCost);
                            cmd.Parameters.AddWithValue("@status", status);
                            cmd.Parameters.AddWithValue("@id", id);

                            cmd.ExecuteNonQuery();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Не удалось обновить запись: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }

            dB.closeConnection();
        }



        private void buttonSave_Click(object sender, EventArgs e)
        {
            UpdateDB();
        }

        private void Change()
        {
            if (dataGridView_Rentals.CurrentCell == null) return;

            int selectedRowIndex = dataGridView_Rentals.CurrentCell.RowIndex;

            int clientId = comboBoxClient.SelectedValue != null ? Convert.ToInt32(comboBoxClient.SelectedValue) : 0;
            int carId = comboBoxCar.SelectedValue != null ? Convert.ToInt32(comboBoxCar.SelectedValue) : 0;
            int rateId = comboBoxRate.SelectedValue != null ? Convert.ToInt32(comboBoxRate.SelectedValue) : 0;
            int employeeId = comboBoxEmployee.SelectedValue != null ? Convert.ToInt32(comboBoxEmployee.SelectedValue) : 0;

            DateTime startDate = dateTimePickerStart.Value;
            // Для nullable EndDate, если нужно
            DateTime? endDate = dateTimePickerEnd.Checked ? dateTimePickerEnd.Value : (DateTime?)null;

            decimal.TryParse(textBoxTotalCost.Text, out decimal totalCost);
            string status = textBoxStatus.Text.Trim();

            dataGridView_Rentals.Rows[selectedRowIndex].SetValues(
                textBoxID.Text, clientId, carId, rateId, employeeId,
                startDate, endDate, totalCost, status
            );

            // Помечаем строку как изменённую
            dataGridView_Rentals.Rows[selectedRowIndex].Cells[9].Value = RowState.Modified;
        }


        private void buttonChangeRow_Click(object sender, EventArgs e)
        {
            Change();
            UpdateDB();
            ClearFields();
        }
        private void buttonAddRow_Click(object sender, EventArgs e)
        {
            AddRentalForm form = new AddRentalForm();
            form.Show();
        }

        private void Search(DataGridView dgw)
        {
            dgw.Rows.Clear();
            string searchText = textBoxFinder.Text;

            string query = @"SELECT * FROM Rentals 
                     WHERE CAST(RentalID AS NVARCHAR) LIKE @search 
                     OR CAST(ClientID AS NVARCHAR) LIKE @search
                     OR CAST(CarID AS NVARCHAR) LIKE @search
                     OR CAST(RateID AS NVARCHAR) LIKE @search
                     OR CAST(EmployeeID AS NVARCHAR) LIKE @search
                     OR CAST(StartDate AS NVARCHAR) LIKE @search
                     OR CAST(EndDate AS NVARCHAR) LIKE @search
                     OR CAST(TotalCost AS NVARCHAR) LIKE @search
                     OR Status LIKE @search";

            SqlCommand cmd = new SqlCommand(query, dB.GetConnection());
            cmd.Parameters.AddWithValue("@search", "%" + searchText + "%");

            dB.openConnection();
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                ReadSingleRow(dgw, reader);
            }
            reader.Close();
            dB.closeConnection();
        }
        private void textBoxFinder_TextChanged(object sender, EventArgs e)
        {
            Search(dataGridView_Rentals);
        }
    }
}
