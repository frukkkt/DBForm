using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace DBForm
{

    public partial class Employees : Form
    {
        DataBase dB = new DataBase();
        int selectedRow;

        public Employees()
        {
            InitializeComponent();
        }

        private void Employees_Load(object sender, EventArgs e)
        {
            CreateColumns();
            RefreshDataGrid(dataGridView_Employees);
        }

        private void CreateColumns()
        {
            dataGridView_Employees.Columns.Add("EmployeeID", "ID");
            dataGridView_Employees.Columns.Add("FirstName", "Имя");
            dataGridView_Employees.Columns.Add("LastName", "Фамилия");
            dataGridView_Employees.Columns.Add("Position", "Должность");
            dataGridView_Employees.Columns.Add("IsNew", string.Empty);
        }

        private void ClearFields()
        {
            textBoxID.Text = "";
            textBoxFirstName.Text = "";
            textBoxLastName.Text = "";
            textBoxPosition.Text = "";
        }

        private void ReadSingleRow(DataGridView dgw, IDataRecord record)
        {
            dgw.Rows.Add(
                record.GetInt32(0),
                record.GetString(1),
                record.GetString(2),
                record.GetString(3),
                RowState.ModifiedNew
            );
        }

        private void RefreshDataGrid(DataGridView dgw)
        {
            dgw.Rows.Clear();
            string queryString = "SELECT * FROM Employees";
            SqlCommand cmd = new SqlCommand(queryString, dB.GetConnection());
            dB.openConnection();
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                ReadSingleRow(dgw, reader);
            }
            reader.Close();
        }

        private void dataGridView_Employees_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            selectedRow = e.RowIndex;
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView_Employees.Rows[selectedRow];
                textBoxID.Text = row.Cells[0].Value.ToString();
                textBoxFirstName.Text = row.Cells[1].Value.ToString();
                textBoxLastName.Text = row.Cells[2].Value.ToString();
                textBoxPosition.Text = row.Cells[3].Value.ToString();
            }
        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            RefreshDataGrid(dataGridView_Employees);
            ClearFields();
        }

        private void buttonAddRow_Click(object sender, EventArgs e)
        {
            AddEmployeeForm form = new AddEmployeeForm();
            form.Show();
        }

        private void textBoxFinder_TextChanged(object sender, EventArgs e)
        {
            Search(dataGridView_Employees);
        }

        private void Search(DataGridView dgw)
        {
            dgw.Rows.Clear();
            string searchString = $"SELECT * FROM Employees WHERE CONCAT(EmployeeID, FirstName, LastName, Position) LIKE '%{textBoxFinder.Text}%'";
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
            if (dataGridView_Employees.CurrentCell == null) return;

            int index = dataGridView_Employees.CurrentCell.RowIndex;
            dataGridView_Employees.Rows[index].Visible = false;
            dataGridView_Employees.Rows[index].Cells[4].Value = RowState.Deleted;
        }

        private void buttonDeleteRow_Click(object sender, EventArgs e)
        {
            deleteRow();
            ClearFields();
        }

        public void UpdateDB()
        {
            dB.openConnection();
            for (int index = 0; index < dataGridView_Employees.Rows.Count; index++)
            {
                var rowState = (RowState)dataGridView_Employees.Rows[index].Cells[4].Value;

                if (rowState == RowState.Deleted)
                {
                    var id = Convert.ToInt32(dataGridView_Employees.Rows[index].Cells[0].Value);
                    string deleteQuery = $"DELETE FROM Employees WHERE EmployeeID = {id}";
                    var command = new SqlCommand(deleteQuery, dB.GetConnection());
                    command.ExecuteNonQuery();
                }

                if (rowState == RowState.Modified)
                {
                    var id = dataGridView_Employees.Rows[index].Cells[0].Value.ToString();
                    var firstName = dataGridView_Employees.Rows[index].Cells[1].Value.ToString();
                    var lastName = dataGridView_Employees.Rows[index].Cells[2].Value.ToString();
                    var position = dataGridView_Employees.Rows[index].Cells[3].Value.ToString();

                    string updateQuery = $"UPDATE Employees SET FirstName='{firstName}', LastName='{lastName}', Position='{position}' WHERE EmployeeID={id}";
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
            int selectedRowIndex = dataGridView_Employees.CurrentCell.RowIndex;

            var id = textBoxID.Text;
            var firstName = textBoxFirstName.Text;
            var lastName = textBoxLastName.Text;
            var position = textBoxPosition.Text;

            if (dataGridView_Employees.Rows[selectedRowIndex].Cells[0].Value.ToString() != string.Empty)
            {
                dataGridView_Employees.Rows[selectedRowIndex].SetValues(id, firstName, lastName, position);
                dataGridView_Employees.Rows[selectedRowIndex].Cells[4].Value = RowState.Modified;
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
