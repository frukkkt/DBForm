using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace DBForm
{

    public partial class Rates : Form
    {
        DataBase dB = new DataBase();
        int selectedRow;

        public Rates()
        {
            InitializeComponent();
        }

        private void Rates_Load(object sender, EventArgs e)
        {
            CreateColumns();
            RefreshDataGrid(dataGridView_Rates);
        }

        private void CreateColumns()
        {
            dataGridView_Rates.Columns.Add("RateID", "ID");
            dataGridView_Rates.Columns.Add("RateName", "Название тарифа");
            dataGridView_Rates.Columns.Add("PricePerDay", "Цена за день");
            dataGridView_Rates.Columns.Add("IsNew", string.Empty);
        }

        private void ClearFields()
        {
            textBoxID.Text = "";
            textBoxRateName.Text = "";
            textBoxPrice.Text = "";
        }

        private void ReadSingleRow(DataGridView dgw, IDataRecord record)
        {
            dgw.Rows.Add(
                record.GetInt32(0),
                record.GetString(1),
                record.GetDecimal(2),
                RowState.ModifiedNew
            );
        }

        private void RefreshDataGrid(DataGridView dgw)
        {
            dgw.Rows.Clear();
            string queryString = "SELECT * FROM Rates";
            SqlCommand cmd = new SqlCommand(queryString, dB.GetConnection());
            dB.openConnection();
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                ReadSingleRow(dgw, reader);
            }
            reader.Close();
        }

        private void dataGridView_Rates_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            selectedRow = e.RowIndex;
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView_Rates.Rows[selectedRow];
                textBoxID.Text = row.Cells[0].Value.ToString();
                textBoxRateName.Text = row.Cells[1].Value.ToString();
                textBoxPrice.Text = row.Cells[2].Value.ToString();
            }
        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            RefreshDataGrid(dataGridView_Rates);
            ClearFields();
        }

        private void buttonAddRow_Click(object sender, EventArgs e)
        {
            AddRateForm form = new AddRateForm();
            form.Show();
        }

        private void textBoxFinder_TextChanged(object sender, EventArgs e)
        {
            Search(dataGridView_Rates);
        }

        private void Search(DataGridView dgw)
        {
            dgw.Rows.Clear();
            string searchString = $"SELECT * FROM Rates WHERE CONCAT(RateID, RateName, PricePerDay) LIKE '%{textBoxFinder.Text}%'";
            SqlCommand com = new SqlCommand(searchString, dB.GetConnection());
            dB.openConnection();
            SqlDataReader reader = com.ExecuteReader();
            while (reader.Read())
            {
                ReadSingleRow(dgw, reader);
            }
            reader.Close();
        }

        private void deleteRow()
        {
            if (dataGridView_Rates.CurrentCell == null) return;

            int index = dataGridView_Rates.CurrentCell.RowIndex;
            dataGridView_Rates.Rows[index].Visible = false;
            dataGridView_Rates.Rows[index].Cells[3].Value = RowState.Deleted;
        }

        private void buttonDeleteRow_Click(object sender, EventArgs e)
        {
            deleteRow();
            ClearFields();
        }

        public void UpdateDB()
        {
            dB.openConnection();

            for (int index = 0; index < dataGridView_Rates.Rows.Count; index++)
            {
                var rowState = (RowState)dataGridView_Rates.Rows[index].Cells[3].Value;

                if (rowState == RowState.Deleted)
                {
                    if (int.TryParse(dataGridView_Rates.Rows[index].Cells[0].Value.ToString(), out int id))
                    {
                        string deleteQuery = "DELETE FROM Rates WHERE RateID = @id";
                        using (SqlCommand command = new SqlCommand(deleteQuery, dB.GetConnection()))
                        {
                            command.Parameters.AddWithValue("@id", id);
                            command.ExecuteNonQuery();
                        }
                    }
                }

                if (rowState == RowState.Modified)
                {
                    var idValue = dataGridView_Rates.Rows[index].Cells[0].Value.ToString();
                    var rateName = dataGridView_Rates.Rows[index].Cells[1].Value.ToString();
                    var priceValue = dataGridView_Rates.Rows[index].Cells[2].Value.ToString();

                    if (!int.TryParse(idValue, out int id))
                    {
                        MessageBox.Show($"Неверный ID в строке {index + 1}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        continue;
                    }

                    if (!decimal.TryParse(priceValue, out decimal price) || price <= 0)
                    {
                        MessageBox.Show($"Цена должна быть числом больше 0 в строке {index + 1}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        continue;
                    }

                    string updateQuery = "UPDATE Rates SET RateName = @rateName, PricePerDay = @price WHERE RateID = @id";
                    using (SqlCommand command = new SqlCommand(updateQuery, dB.GetConnection()))
                    {
                        command.Parameters.AddWithValue("@rateName", rateName);
                        command.Parameters.AddWithValue("@price", price);
                        command.Parameters.AddWithValue("@id", id);
                        command.ExecuteNonQuery();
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
            int selectedRowIndex = dataGridView_Rates.CurrentCell.RowIndex;

            var id = textBoxID.Text;
            var rateName = textBoxRateName.Text;
            var priceText = textBoxPrice.Text;

            if (!decimal.TryParse(priceText, out decimal price) || price <= 0)
            {
                MessageBox.Show("Цена должна быть числом больше 0", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (dataGridView_Rates.Rows[selectedRowIndex].Cells[0].Value.ToString() != string.Empty)
            {
                dataGridView_Rates.Rows[selectedRowIndex].SetValues(id, rateName, price);
                dataGridView_Rates.Rows[selectedRowIndex].Cells[3].Value = RowState.Modified;
            }
            else
            {
                MessageBox.Show("Строка пуста!", "Ошибка", MessageBoxButtons.OK);
            }
        }

        private void buttonChangeRow_Click(object sender, EventArgs e)
        {
            Change();
            UpdateDB();
            ClearFields();
        }
    }
}
