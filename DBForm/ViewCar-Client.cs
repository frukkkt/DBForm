using OfficeOpenXml;
using System;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Windows.Forms;



namespace DBForm
{
    public partial class ViewCar_Client : Form
    {
        DataBase db = new DataBase();
        DataTable table = new DataTable();

        public ViewCar_Client()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
        }

        private void ViewCar_Client_Load(object sender, EventArgs e)
        {
            LoadViewData();

        }

        private void LoadViewData()
        {
            try
            {
                db.openConnection();

                string query = "SELECT Brand, Model, FirstName, LastName, Phone FROM [Car-Client]";
                SqlDataAdapter adapter = new SqlDataAdapter(query, db.GetConnection());

                table.Clear();
                adapter.Fill(table);
                dataGridView_View.DataSource = table;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных: " + ex.Message);
            }
            finally
            {
                db.closeConnection();
            }
        }

        private void textBoxFinder_TextChanged(object sender, EventArgs e)
        {
            string f = textBoxFinder.Text.Trim().Replace("'", "''");

            if (string.IsNullOrEmpty(f))
            {
                table.DefaultView.RowFilter = "";
                return;
            }

            table.DefaultView.RowFilter =
                $"Brand LIKE '%{f}%' OR " +
                $"Model LIKE '%{f}%' OR " +
                $"FirstName LIKE '%{f}%' OR " +
                $"LastName LIKE '%{f}%' OR " +
                $"Phone LIKE '%{f}%'";
        }

        private void buttonExport_Click(object sender, EventArgs e)
        {
            if (table.DefaultView.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog save = new SaveFileDialog()
            {
                Filter = "Excel файлы (*.xlsx)|*.xlsx",
                Title = "Сохранить Excel",
                FileName = "Car-Client.xlsx"
            };

            if (save.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                using (ExcelPackage excel = new ExcelPackage())
                {
                    var sheet = excel.Workbook.Worksheets.Add("Car-Client");

                    // Заголовки
                    for (int c = 0; c < table.Columns.Count; c++)
                        sheet.Cells[1, c + 1].Value = table.Columns[c].ColumnName;

                    // Данные (только строки, которые соответствуют фильтру)
                    for (int r = 0; r < table.DefaultView.Count; r++)
                    {
                        for (int c = 0; c < table.Columns.Count; c++)
                        {
                            sheet.Cells[r + 2, c + 1].Value = table.DefaultView[r][c];
                        }
                    }

                    excel.SaveAs(new FileInfo(save.FileName));
                }

                MessageBox.Show("Экспорт завершён!", "Успех");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка экспорта: " + ex.Message);
            }
        }

    }
}
