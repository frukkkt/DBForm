using OfficeOpenXml;
using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Windows.Forms;

namespace DBForm
{
    public partial class View_ClientPayments : Form
    {
        DataBase db = new DataBase();
        DataTable table = new DataTable();

        public View_ClientPayments()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
        }

        private void View_ClientPayments_Load(object sender, EventArgs e)
        {
            LoadViewData();
        }

        private void LoadViewData()
        {
            try
            {
                db.openConnection();
                string query = @"SELECT TOP (1000) [ClientID], [LastName], [FirstName], [TotalPaid]
                                 FROM [CarRentalDB].[dbo].[View_ClientPayments]";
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

            // Преобразуем числовые колонки в строку для поиска
            table.DefaultView.RowFilter =
                $"Convert(ClientID, 'System.String') LIKE '%{f}%' OR " +
                $"LastName LIKE '%{f}%' OR " +
                $"FirstName LIKE '%{f}%' OR " +
                $"Convert(TotalPaid, 'System.String') LIKE '%{f}%'";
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
                FileName = "ClientPayments.xlsx"
            };

            if (save.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                using (ExcelPackage excel = new ExcelPackage())
                {
                    var sheet = excel.Workbook.Worksheets.Add("ClientPayments");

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
