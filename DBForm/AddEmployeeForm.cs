using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace DBForm
{
    public partial class AddEmployeeForm : Form
    {
        DataBase db = new DataBase();

        public AddEmployeeForm()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
        }

        private void AddEmployeeForm_Load(object sender, EventArgs e)
        {

        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            string firstName = textBoxFirstName.Text.Trim();
            string lastName = textBoxLastName.Text.Trim();
            string position = textBoxPosition.Text.Trim();

            if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName) || string.IsNullOrEmpty(position))
            {
                MessageBox.Show("Поля Имя, Фамилия и Должность обязательны для заполнения", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                db.openConnection();
                string addQuery = "INSERT INTO Employees (FirstName, LastName, Position) VALUES (@firstName, @lastName, @position)";
                SqlCommand command = new SqlCommand(addQuery, db.GetConnection());
                command.Parameters.AddWithValue("@firstName", firstName);
                command.Parameters.AddWithValue("@lastName", lastName);
                command.Parameters.AddWithValue("@position", position);

                command.ExecuteNonQuery();

                MessageBox.Show("Сотрудник добавлен", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Очистка полей после добавления
                textBoxFirstName.Clear();
                textBoxLastName.Clear();
                textBoxPosition.Clear();
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Ошибка при добавлении сотрудника:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                db.closeConnection();
            }
        }
    }
}
