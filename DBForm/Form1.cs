using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace DBForm
{
    enum RowState
    {
        Existed,
        New,
        Modified,
        ModifiedNew,
        Deleted
    }

    public partial class Form1 : Form
    {
        DataBase dB = new DataBase();

        int selectedRow;
        public Form1()
        {
            InitializeComponent();
        }

        private void CreateColums()
        {
            dataGridView_Clients.Columns.Add("ClientId", "id");
            dataGridView_Clients.Columns.Add("FirstName", "Имя");
            dataGridView_Clients.Columns.Add("LastName", "Фамилия");
            dataGridView_Clients.Columns.Add("Phone", "Телефон");
            dataGridView_Clients.Columns.Add("Email", "Почта");
            dataGridView_Clients.Columns.Add("PassportNumper", "Номер пасспорта");
            dataGridView_Clients.Columns.Add("IsNew", String.Empty);
        }

        private void ClearFields()
        {
            textBoxID.Text = "";
            textBoxName.Text = "";
            textBoxLastName.Text = "";
            textBoxPhone.Text = "";
            textBoxEmail.Text = "";
            textBoxPassport.Text = "";
        }

        private void ReadSingleRow(DataGridView dgw, IDataRecord record)
        {
            dgw.Rows.Add(record.GetInt32(0), record.GetString(1), record.GetString(2), record.GetString(3), record.GetString(4), record.GetString(5), RowState.ModifiedNew);
        }

        private void RefreshDataGrid(DataGridView dgw)
        {
            dgw.Rows.Clear();

            string queryString = $"select * from Clients";

            SqlCommand cmd = new SqlCommand(queryString, dB.GetConnection());

            dB.openConnection();
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                ReadSingleRow(dgw, reader);
            }
            reader.Close();

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CreateColums();
            RefreshDataGrid(dataGridView_Clients);
        }

        private void dataGridView_Clients_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            selectedRow = e.RowIndex;
            if(e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView_Clients.Rows[selectedRow];

                textBoxID.Text = row.Cells[0].Value.ToString();
                textBoxName.Text = row.Cells[1].Value.ToString();
                textBoxLastName.Text = row.Cells[2].Value.ToString();
                textBoxPhone.Text = row.Cells[3].Value.ToString();
                textBoxEmail.Text = row.Cells[4].Value.ToString();
                textBoxPassport.Text = row.Cells[5].Value.ToString();
            }
        }

        private void buttonUpgdate_Click(object sender, EventArgs e)
        {
            RefreshDataGrid(dataGridView_Clients);
            ClearFields();
        }

        private void buttonAddRow_Click(object sender, EventArgs e)
        {
            AddFormClients form = new AddFormClients();
            form.Show();
        }

        private void textBoxFinder_TextChanged(object sender, EventArgs e)
        {
            Search(dataGridView_Clients);
        }

        private void Search(DataGridView dgw)
        {
            dgw.Rows.Clear();
            string searchString = $"select * from Clients where concat (ClientID, FirstName, LastName, Phone, Email, PassportNumber) like '%" + textBoxFinder.Text + "%'";
            SqlCommand com = new SqlCommand(searchString, dB.GetConnection());
            dB.openConnection();

            SqlDataReader reader = com.ExecuteReader();
            
            while(reader.Read())
            {
                ReadSingleRow(dgw, reader);
            }
            reader.Close();
        }

        private void deleteRow()
        {
            // Проверяем, выбрана ли какая-либо строка
            if (dataGridView_Clients.CurrentCell == null)
            {
                return;
            }
            int index = dataGridView_Clients.CurrentCell.RowIndex;
            dataGridView_Clients.Rows[index].Visible = false;

            dataGridView_Clients.Rows[index].Cells[6].Value = RowState.Deleted;
            // Проверяем, является ли строка новой (пустой)
            if (dataGridView_Clients.Rows[index].Cells[0].Value.ToString() == String.Empty)
            {
            }
        }

        private void buttonDeleteRow_Click(object sender, EventArgs e)
        {
            deleteRow();
            ClearFields();
        }

        public void UpdateDB()
        {
            dB.openConnection();

            for (int index = 0; index < dataGridView_Clients.Rows.Count; index++)
            {
                var rowState = (RowState)dataGridView_Clients.Rows[index].Cells[6].Value;

                //if(rowState == RowState.Existed)
                //{
                //    continue;
                //}
                if (rowState == RowState.Deleted)
                {
                    var id = Convert.ToInt32(dataGridView_Clients.Rows[index].Cells[0].Value);
                    var deleteQuery = $"delete from Clients where ClientID = {id}";

                    var commang = new SqlCommand(deleteQuery, dB.GetConnection());
                    commang.ExecuteNonQuery();
                }
                if (rowState == RowState.Modified)
                {
                    var id = dataGridView_Clients.Rows[index].Cells[0].Value.ToString();
                    var name = dataGridView_Clients.Rows[index].Cells[1].Value.ToString();
                    var last_name = dataGridView_Clients.Rows[index].Cells[2].Value.ToString();
                    var phone = dataGridView_Clients.Rows[index].Cells[3].Value.ToString();
                    var email = dataGridView_Clients.Rows[index].Cells[4].Value.ToString();
                    var passport_number = dataGridView_Clients.Rows[index].Cells[5].Value.ToString();

                    var changeQuery = $"UPDATE Clients SET " +
                            $"FirstName = '{name}', " +
                            $"LastName = '{last_name}', " +
                            $"Phone = '{phone}', " +
                            $"Email = '{email}', " +
                            $"PassportNumber = '{passport_number}' " +
                            $"WHERE ClientID = '{id}';";

                    var command = new SqlCommand(changeQuery, dB.GetConnection());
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
            var selectedRowIndex = dataGridView_Clients.CurrentCell.RowIndex;

            var id = textBoxID.Text;
            var name = textBoxName.Text;
            var last_name = textBoxLastName.Text;
            var phone = textBoxPhone.Text;
            var email = textBoxEmail.Text;
            var passport_number = textBoxPassport.Text;

            if (dataGridView_Clients.Rows[selectedRowIndex].Cells[0].Value.ToString() != string.Empty)
            {
                dataGridView_Clients.Rows[selectedRowIndex].SetValues(id, name, last_name, phone, email, passport_number);
                dataGridView_Clients.Rows[selectedRowIndex].Cells[6].Value = RowState.Modified;
            }
            else
            {
                MessageBox.Show("ASDASD", "ASDASD", MessageBoxButtons.OK);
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
