using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace DBForm
{
    public partial class AddPaymentForm : Form
    {
        DataBase db = new DataBase();

        public AddPaymentForm()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
        }

        private void AddPaymentForm_Load(object sender, EventArgs e)
        {
            LoadRentals();
            comboBoxMethod.Items.AddRange(new string[]
            {
                "Cash",
                "Card",
                "Bank Transfer",
                "Online"
            });
            comboBoxMethod.SelectedIndex = 0;

            dateTimePickerPayment.Value = DateTime.Now;
        }

        private void LoadRentals()
        {
            comboBoxRental.Items.Clear();
            db.openConnection();

            SqlCommand cmd = new SqlCommand(
                "SELECT RentalID FROM Rentals",
                db.GetConnection()
            );

            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                comboBoxRental.Items.Add(reader.GetInt32(0));
            }
            reader.Close();

            db.closeConnection();
        }

        private void comboBoxRental_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxRental.SelectedItem == null) return;

            int rentalId = (int)comboBoxRental.SelectedItem;

            db.openConnection();
            SqlCommand cmd = new SqlCommand(
                "SELECT TotalCost FROM Rentals WHERE RentalID=@id",
                db.GetConnection()
            );
            cmd.Parameters.AddWithValue("@id", rentalId);

            object result = cmd.ExecuteScalar();
            db.closeConnection();

            if (result != null)
            {
                textBoxAmount.Text = Convert.ToDecimal(result).ToString("0.00");
            }
        }

        private void buttonAddPayment_Click(object sender, EventArgs e)
        {
            if (comboBoxRental.SelectedItem == null)
            {
                MessageBox.Show("Выберите аренду", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrWhiteSpace(textBoxAmount.Text))
            {
                MessageBox.Show("Введите сумму", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int rentalId = (int)comboBoxRental.SelectedItem;
            decimal amount = Convert.ToDecimal(textBoxAmount.Text);
            string method = comboBoxMethod.SelectedItem.ToString();
            DateTime paymentDate = dateTimePickerPayment.Value;

            try
            {
                db.openConnection();

                string query = @"INSERT INTO Payments
                                (RentalID, PaymentDate, Amount, Method)
                                VALUES (@rental, @date, @amount, @method)";

                SqlCommand cmd = new SqlCommand(query, db.GetConnection());

                cmd.Parameters.AddWithValue("@rental", rentalId);
                cmd.Parameters.AddWithValue("@date", paymentDate);
                cmd.Parameters.AddWithValue("@amount", amount);
                cmd.Parameters.AddWithValue("@method", method);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Платёж добавлен", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                comboBoxRental.SelectedIndex = -1;
                textBoxAmount.Clear();
                comboBoxMethod.SelectedIndex = 0;
                dateTimePickerPayment.Value = DateTime.Now;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при добавлении платежа:\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
