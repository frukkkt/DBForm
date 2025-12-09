using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace DBForm
{
    public partial class Payments : Form
    {
        DataBase db = new DataBase();
        int selectedRow;

        public Payments()
        {
            InitializeComponent();
        }

        private void Payments_Load(object sender, EventArgs e)
        {
            CreateColumns();
            RefreshDataGrid(dataGridView_Payments);
            LoadRentalIDs();
        }

        private void CreateColumns()
        {
            dataGridView_Payments.Columns.Add("PaymentID", "ID");
            dataGridView_Payments.Columns.Add("RentalID", "Аренда");
            dataGridView_Payments.Columns.Add("PaymentDate", "Дата");
            dataGridView_Payments.Columns.Add("Amount", "Сумма");
            dataGridView_Payments.Columns.Add("Method", "Метод");
            dataGridView_Payments.Columns.Add("IsNew", ""); // RowState
        }

        private void LoadRentalIDs()
        {
            comboBoxRentalID.Items.Clear();
            db.openConnection();
            SqlCommand cmd = new SqlCommand("SELECT RentalID FROM Rentals", db.GetConnection());
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
                comboBoxRentalID.Items.Add(reader.GetInt32(0));

            db.closeConnection();
        }

        private void ReadSingleRow(DataGridView dgw, IDataRecord record)
        {
            dgw.Rows.Add(
                record.GetInt32(0),     // PaymentID
                record.GetInt32(1),     // RentalID
                record.GetDateTime(2),  // PaymentDate
                record.GetDecimal(3),   // Amount
                record.GetString(4),    // Method
                RowState.ModifiedNew
            );
        }

        private void RefreshDataGrid(DataGridView dgw)
        {
            dgw.Rows.Clear();
            string query = "SELECT * FROM Payments";

            SqlCommand command = new SqlCommand(query, db.GetConnection());
            db.openConnection();
            SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
                ReadSingleRow(dgw, reader);

            reader.Close();
            db.closeConnection();
        }

        private void ClearFields()
        {
            textBoxID.Clear();
            comboBoxRentalID.SelectedIndex = -1;
            dateTimePickerPayment.Value = DateTime.Now;
            textBoxAmount.Clear();
            comboBoxMethod.SelectedIndex = -1;
        }

        private void dataGridView_Payments_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            selectedRow = e.RowIndex;

            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView_Payments.Rows[selectedRow];

                textBoxID.Text = row.Cells[0].Value.ToString();
                comboBoxRentalID.Text = row.Cells[1].Value.ToString();
                dateTimePickerPayment.Value = Convert.ToDateTime(row.Cells[2].Value);
                textBoxAmount.Text = row.Cells[3].Value.ToString();
                comboBoxMethod.Text = row.Cells[4].Value.ToString();
            }
        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            RefreshDataGrid(dataGridView_Payments);
            ClearFields();
        }

        private void buttonDeleteRow_Click(object sender, EventArgs e)
        {
            int index = dataGridView_Payments.CurrentCell.RowIndex;
            dataGridView_Payments.Rows[index].Visible = false;

            dataGridView_Payments.Rows[index].Cells[5].Value = RowState.Deleted;
            ClearFields();
        }

        private void Change()
        {
            if (dataGridView_Payments.CurrentCell == null) return;
            int selectedRowIndex = dataGridView_Payments.CurrentCell.RowIndex;

            int rentalId = int.Parse(comboBoxRentalID.Text);
            decimal.TryParse(textBoxAmount.Text, out decimal amount);

            dataGridView_Payments.Rows[selectedRowIndex].SetValues(
                textBoxID.Text,
                rentalId,
                dateTimePickerPayment.Value,
                amount,
                comboBoxMethod.Text
            );

            dataGridView_Payments.Rows[selectedRowIndex].Cells[5].Value = RowState.Modified;
        }

        private void buttonChangeRow_Click(object sender, EventArgs e)
        {
            Change();
            UpdateDB();
            ClearFields();
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            UpdateDB();
        }

        private void UpdateDB()
        {
            db.openConnection();

            for (int i = 0; i < dataGridView_Payments.Rows.Count; i++)
            {
                var rowState = (RowState)dataGridView_Payments.Rows[i].Cells[5].Value;

                if (rowState == RowState.Deleted)
                {
                    int id = Convert.ToInt32(dataGridView_Payments.Rows[i].Cells[0].Value);
                    string deleteQuery = $"DELETE FROM Payments WHERE PaymentID={id}";
                    new SqlCommand(deleteQuery, db.GetConnection()).ExecuteNonQuery();
                }

                if (rowState == RowState.Modified)
                {
                    int id = Convert.ToInt32(dataGridView_Payments.Rows[i].Cells[0].Value);
                    int rentalId = Convert.ToInt32(dataGridView_Payments.Rows[i].Cells[1].Value);
                    DateTime date = Convert.ToDateTime(dataGridView_Payments.Rows[i].Cells[2].Value);
                    decimal amount = Convert.ToDecimal(dataGridView_Payments.Rows[i].Cells[3].Value);
                    string method = dataGridView_Payments.Rows[i].Cells[4].Value.ToString();

                    string updateQuery = @"UPDATE Payments SET 
                        RentalID=@rental, PaymentDate=@date,
                        Amount=@amount, Method=@method
                        WHERE PaymentID=@id";

                    SqlCommand cmd = new SqlCommand(updateQuery, db.GetConnection());
                    cmd.Parameters.AddWithValue("@rental", rentalId);
                    cmd.Parameters.AddWithValue("@date", date);
                    cmd.Parameters.AddWithValue("@amount", amount);
                    cmd.Parameters.AddWithValue("@method", method);
                    cmd.Parameters.AddWithValue("@id", id);

                    cmd.ExecuteNonQuery();
                }
            }

            db.closeConnection();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            AddPaymentForm form = new AddPaymentForm();
            form.Show();
        }

        private void Search(DataGridView dgw)
        {
            dgw.Rows.Clear();
            string search = textBoxFinder.Text;

            string query = @"SELECT * FROM Payments
                             WHERE CAST(PaymentID AS NVARCHAR) LIKE @search
                                OR CAST(RentalID AS NVARCHAR) LIKE @search
                                OR CAST(PaymentDate AS NVARCHAR) LIKE @search
                                OR CAST(Amount AS NVARCHAR) LIKE @search
                                OR Method LIKE @search";

            SqlCommand cmd = new SqlCommand(query, db.GetConnection());
            cmd.Parameters.AddWithValue("@search", "%" + search + "%");

            db.openConnection();
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
                ReadSingleRow(dgw, reader);

            reader.Close();
            db.closeConnection();
        }

        private void textBoxFinder_TextChanged(object sender, EventArgs e)
        {
            Search(dataGridView_Payments);
        }
    }
}
