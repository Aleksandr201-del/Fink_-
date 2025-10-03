using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using FirebirdSql.Data.FirebirdClient;

namespace ProductPurchaseViewer
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            // Автозагрузка при запуске
            BtnLoadAll_Click(null, null);
        }

        private string GetConnectionString()
        {
            return @"database=localhost:C:\BASE\ZACHET.FDB;
                   user=SYSDBA;password=masterkey;
                   charset=utf8;";
        }

        private void BtnLoadAll_Click(object sender, EventArgs e)
        {
            try
            {
                lblStatus.Text = "Подключаемся к базе данных...";
                lblStatus.ForeColor = Color.Blue;
                Application.DoEvents();

                using (FbConnection connection = new FbConnection(GetConnectionString()))
                {
                    connection.Open();
                    lblStatus.Text = "Подключение успешно! Загружаем данные...";

                    // Загрузка продуктов
                    LoadProducts(connection);

                    // Загрузка закупок
                    LoadPurchases(connection);

                    // Загрузка представления
                    LoadAverageView(connection);

                    lblStatus.Text = $"Данные успешно загружены! База: C:\\BASE\\ZACHET.FDB";
                    lblStatus.ForeColor = Color.Green;
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Ошибка подключения!";
                lblStatus.ForeColor = Color.Red;
                MessageBox.Show($"Ошибка подключения к базе данных:\n{ex.Message}\n\n" +
                              "Проверьте:\n" +
                              "1. Существует ли файл C:\\BASE\\ZACHET.FDB\n" +
                              "2. Запущен ли сервер Firebird\n" +
                              "3. Правильность логина и пароля",
                              "Ошибка подключения",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadProducts(FbConnection connection)
        {
            string query = "SELECT * FROM products ORDER BY product_name";
            DataTable dataTable = new DataTable();
            FbDataAdapter adapter = new FbDataAdapter(query, connection);
            adapter.Fill(dataTable);
            dataGridProducts.DataSource = dataTable;
        }

        private void LoadPurchases(FbConnection connection)
        {
            string query = @"SELECT p.*, pr.product_name, pr.category 
                           FROM purchases p 
                           JOIN products pr ON p.product_id = pr.product_id 
                           ORDER BY p.purchase_date DESC";
            DataTable dataTable = new DataTable();
            FbDataAdapter adapter = new FbDataAdapter(query, connection);
            adapter.Fill(dataTable);
            dataGridPurchases.DataSource = dataTable;
        }

        private void LoadAverageView(FbConnection connection)
        {
            string query = @"SELECT 
                            product_id as ""ID"",
                            product_name as ""Продукт"",
                            category as ""Категория"",
                            unit_of_measure as ""Ед_изм"",
                            purchase_count as ""Закупок"",
                            CAST(average_amount AS NUMERIC(10,2)) as ""Средняя_сумма"",
                            CAST(total_purchased AS NUMERIC(10,2)) as ""Общая_сумма"",
                            CAST(total_quantity AS NUMERIC(10,2)) as ""Общее_колво""
                        FROM average_purchase_amount
                        ORDER BY total_purchased DESC";

            DataTable dataTable = new DataTable();
            FbDataAdapter adapter = new FbDataAdapter(query, connection);
            adapter.Fill(dataTable);
            dataGridAverage.DataSource = dataTable;

            // Форматирование столбцов
            if (dataGridAverage.Columns.Count > 0)
            {
                dataGridAverage.Columns["Средняя_сумма"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleRight;
                dataGridAverage.Columns["Общая_сумма"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleRight;
                dataGridAverage.Columns["Общее_колво"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleRight;
                dataGridAverage.Columns["Закупок"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;

                dataGridAverage.Columns["Средняя_сумма"].DefaultCellStyle.Format = "N2";
                dataGridAverage.Columns["Общая_сумма"].DefaultCellStyle.Format = "N2";
            }
        }
    }
}