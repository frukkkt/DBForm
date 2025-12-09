using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace DBForm
{

    public partial class Cars : Form
    {
        DataBase dB = new DataBase();
        int selectedRow;

        public Cars()
        {
            InitializeComponent();
        }

        private void Cars_Load(object sender, EventArgs e)
        {
            CreateColumns();
            RefreshDataGrid(dataGridView_Cars);
        }

        private void CreateColumns()
        {
            dataGridView_Cars.Columns.Add("CarID", "ID");
            dataGridView_Cars.Columns.Add("Brand", "Марка");
            dataGridView_Cars.Columns.Add("Model", "Модель");
            dataGridView_Cars.Columns.Add("YearOfIssue", "Год выпуска");
            dataGridView_Cars.Columns.Add("VIN", "VIN");
            dataGridView_Cars.Columns.Add("LicensePlate", "Номер");
            dataGridView_Cars.Columns.Add("Status", "Статус");
            dataGridView_Cars.Columns.Add("IsNew", string.Empty);
        }

        private void ClearFields()
        {
            textBoxID.Text = "";
            textBoxBrand.Text = "";
            textBoxModel.Text = "";
            textBoxYear.Text = "";
            textBoxVIN.Text = "";
            textBoxLicense.Text = "";
            textBoxStatus.Text = "";
        }

        private void ReadSingleRow(DataGridView dgw, IDataRecord record)
        {
            dgw.Rows.Add(
                record.GetInt32(0),
                record.GetString(1),
                record.GetString(2),
                record.GetInt32(3),
                record.GetString(4),
                record.GetString(5),
                record.GetString(6),
                RowState.ModifiedNew
            );
        }

        private void RefreshDataGrid(DataGridView dgw)
        {
            dgw.Rows.Clear();
            string queryString = "SELECT * FROM Cars";
            SqlCommand cmd = new SqlCommand(queryString, dB.GetConnection());
            dB.openConnection();
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                ReadSingleRow(dgw, reader);
            }
            reader.Close();
        }

        private void dataGridView_Cars_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            selectedRow = e.RowIndex;
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView_Cars.Rows[selectedRow];

                textBoxID.Text = row.Cells[0].Value.ToString();
                textBoxBrand.Text = row.Cells[1].Value.ToString();
                textBoxModel.Text = row.Cells[2].Value.ToString();
                textBoxYear.Text = row.Cells[3].Value.ToString();
                textBoxVIN.Text = row.Cells[4].Value.ToString();
                textBoxLicense.Text = row.Cells[5].Value.ToString();
                textBoxStatus.Text = row.Cells[6].Value.ToString();
            }
        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            RefreshDataGrid(dataGridView_Cars);
            ClearFields();
        }

        private void buttonAddRow_Click(object sender, EventArgs e)
        {
            AddCarForm form = new AddCarForm();
            form.Show();
        }

        private void textBoxFinder_TextChanged(object sender, EventArgs e)
        {
            Search(dataGridView_Cars);
        }

        private void Search(DataGridView dgw)
        {
            dgw.Rows.Clear();
            string searchString = $"SELECT * FROM Cars WHERE CONCAT(CarID, Brand, Model, YearOfIssue, VIN, LicensePlate, Status) LIKE '%{textBoxFinder.Text}%'";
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
            if (dataGridView_Cars.CurrentCell == null)
                return;

            int index = dataGridView_Cars.CurrentCell.RowIndex;
            dataGridView_Cars.Rows[index].Visible = false;
            dataGridView_Cars.Rows[index].Cells[7].Value = RowState.Deleted;
        }

        private void buttonDeleteRow_Click(object sender, EventArgs e)
        {
            deleteRow();
            ClearFields();
        }

        public void UpdateDB()
        {
            dB.openConnection();

            for (int index = 0; index < dataGridView_Cars.Rows.Count; index++)
            {
                var rowState = (RowState)dataGridView_Cars.Rows[index].Cells[7].Value;

                if (rowState == RowState.Deleted)
                {
                    var id = Convert.ToInt32(dataGridView_Cars.Rows[index].Cells[0].Value);
                    var deleteQuery = $"DELETE FROM Cars WHERE CarID = {id}";
                    var command = new SqlCommand(deleteQuery, dB.GetConnection());
                    command.ExecuteNonQuery();
                }

                if (rowState == RowState.Modified)
                {
                    var id = dataGridView_Cars.Rows[index].Cells[0].Value.ToString();
                    var brand = dataGridView_Cars.Rows[index].Cells[1].Value.ToString();
                    var model = dataGridView_Cars.Rows[index].Cells[2].Value.ToString();
                    var year = dataGridView_Cars.Rows[index].Cells[3].Value.ToString();
                    var vin = dataGridView_Cars.Rows[index].Cells[4].Value.ToString();
                    var license = dataGridView_Cars.Rows[index].Cells[5].Value.ToString();
                    var status = dataGridView_Cars.Rows[index].Cells[6].Value.ToString();

                    var updateQuery = $"UPDATE Cars SET Brand='{brand}', Model='{model}', YearOfIssue={year}, VIN='{vin}', LicensePlate='{license}', Status='{status}' WHERE CarID={id}";
                    var command = new SqlCommand(updateQuery, dB.GetConnection());
                    command.ExecuteNonQuery();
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
            int selectedRowIndex = dataGridView_Cars.CurrentCell.RowIndex;

            var id = textBoxID.Text;
            var brand = textBoxBrand.Text;
            var model = textBoxModel.Text;
            var year = textBoxYear.Text;
            var vin = textBoxVIN.Text;
            var license = textBoxLicense.Text;
            var status = textBoxStatus.Text;

            if (dataGridView_Cars.Rows[selectedRowIndex].Cells[0].Value.ToString() != string.Empty)
            {
                dataGridView_Cars.Rows[selectedRowIndex].SetValues(id, brand, model, year, vin, license, status);
                dataGridView_Cars.Rows[selectedRowIndex].Cells[7].Value = RowState.Modified;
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
