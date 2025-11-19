using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Drawing;

namespace mozaika_suslin
{
    public partial class SalesHistoryForm : Form
    {
        private string connectionString = "Data Source=ADCLG1;Initial Catalog=Mozaika_Suslin;Integrated Security=True;Encrypt=False";
        private int partnerId;

        public SalesHistoryForm(int partnerId)
        {
            InitializeComponent();
            this.partnerId = partnerId;

            // Добавляем информацию о партнере в заголовок
            this.Text = $"История продаж партнера (ID: {partnerId})";

            LoadPartnerInfo();
            LoadSalesHistory();
        }

        private void LoadPartnerInfo()
        {
            try
            {
                string query = "SELECT наименование_компании FROM Партнеры WHERE id_партнера = @PartnerId";

                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@PartnerId", partnerId);
                    connection.Open();

                    var result = command.ExecuteScalar();
                    if (result != null)
                    {
                        lblPartnerInfo.Text = $"Партнер: {result.ToString()}";
                    }
                    else
                    {
                        lblPartnerInfo.Text = $"Партнер не найден (ID: {partnerId})";
                    }
                }
            }
            catch (Exception ex)
            {
                lblPartnerInfo.Text = $"Ошибка загрузки информации: {ex.Message}";
            }
        }

        private void LoadSalesHistory()
        {
            try
            {
                lblStatus.Text = "Загрузка данных...";
                Application.DoEvents();

                // Проверяем существование таблицы
                string checkTableQuery = @"
                SELECT COUNT(*) 
                FROM INFORMATION_SCHEMA.TABLES 
                WHERE TABLE_NAME = 'История_продаж'";

                // Проверяем существование партнера
                string checkPartnerQuery = "SELECT COUNT(*) FROM Партнеры WHERE id_партнера = @PartnerId";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Проверяем таблицу
                    using (SqlCommand checkTableCmd = new SqlCommand(checkTableQuery, connection))
                    {
                        int tableExists = (int)checkTableCmd.ExecuteScalar();
                        if (tableExists == 0)
                        {
                            lblStatus.Text = "Ошибка: Таблица 'История_продаж' не существует";
                            return;
                        }
                    }

                    // Проверяем партнера
                    using (SqlCommand checkPartnerCmd = new SqlCommand(checkPartnerQuery, connection))
                    {
                        checkPartnerCmd.Parameters.AddWithValue("@PartnerId", partnerId);
                        int partnerExists = (int)checkPartnerCmd.ExecuteScalar();
                        if (partnerExists == 0)
                        {
                            lblStatus.Text = $"Ошибка: Партнер с ID {partnerId} не найден";
                            return;
                        }
                    }

                    // Основной запрос
                    string mainQuery = @"
                    SELECT 
                        id_записи as [ID],
                        дата_продажи as [Дата продажи], 
                        объём_продаж as [Объем продаж], 
                        сумма_продажи as [Сумма продажи]
                    FROM История_продаж 
                    WHERE id_партнера = @PartnerId
                    ORDER BY дата_продажи DESC";

                    using (SqlCommand mainCommand = new SqlCommand(mainQuery, connection))
                    {
                        mainCommand.Parameters.AddWithValue("@PartnerId", partnerId);

                        DataTable table = new DataTable();
                        using (SqlDataAdapter adapter = new SqlDataAdapter(mainCommand))
                        {
                            adapter.Fill(table);
                        }

                        dataGridViewSalesHistory.DataSource = table;

                        if (table.Rows.Count == 0)
                        {
                            lblStatus.Text = "Нет данных о продажах для этого партнера";
                        }
                        else
                        {
                            lblStatus.Text = $"Загружено записей: {table.Rows.Count}";
                            ApplySalesHistoryStyling();
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                lblStatus.Text = $"Ошибка SQL: {sqlEx.Message}";
                MessageBox.Show($"SQL Error: {sqlEx.Message}\nNumber: {sqlEx.Number}", "SQL Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                lblStatus.Text = $"Ошибка: {ex.Message}";
                MessageBox.Show($"Error: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplySalesHistoryStyling()
        {
            if (dataGridViewSalesHistory.Columns.Count > 0)
            {
                dataGridViewSalesHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridViewSalesHistory.EnableHeadersVisualStyles = false;

                // Стили для заголовков
                dataGridViewSalesHistory.ColumnHeadersDefaultCellStyle.BackColor = Color.SteelBlue;
                dataGridViewSalesHistory.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                dataGridViewSalesHistory.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                dataGridViewSalesHistory.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                // Стили для данных
                dataGridViewSalesHistory.DefaultCellStyle.Font = new Font("Segoe UI", 9);
                dataGridViewSalesHistory.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray;

                // Форматирование числовых колонок
                foreach (DataGridViewColumn column in dataGridViewSalesHistory.Columns)
                {
                    if (column.HeaderText.Contains("Сумма") || column.HeaderText.Contains("Объем"))
                    {
                        column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                        column.DefaultCellStyle.Format = "N2";
                        column.DefaultCellStyle.ForeColor = Color.DarkGreen;
                    }

                    if (column.HeaderText.Contains("Дата"))
                    {
                        column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    }
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewSalesHistory.DataSource == null ||
                    ((DataTable)dataGridViewSalesHistory.DataSource).Rows.Count == 0)
                {
                    MessageBox.Show("Нет данных для экспорта", "Информация",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "CSV files (*.csv)|*.csv";
                saveFileDialog.FileName = $"История_продаж_партнера_{partnerId}_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    DataTable table = (DataTable)dataGridViewSalesHistory.DataSource;

                    using (System.IO.StreamWriter writer = new System.IO.StreamWriter(saveFileDialog.FileName, false, System.Text.Encoding.UTF8))
                    {
                        byte[] bom = System.Text.Encoding.UTF8.GetPreamble();
                        writer.BaseStream.Write(bom, 0, bom.Length);

                        // Заголовок
                        writer.WriteLine($"История продаж партнера (ID: {partnerId})");
                        writer.WriteLine($"Дата экспорта: {DateTime.Now:dd.MM.yyyy HH:mm}");
                        writer.WriteLine();

                        // Заголовки колонок
                        for (int i = 0; i < table.Columns.Count; i++)
                        {
                            writer.Write(table.Columns[i].ColumnName);
                            if (i < table.Columns.Count - 1) writer.Write(";");
                        }
                        writer.WriteLine();

                        // Данные
                        foreach (DataRow row in table.Rows)
                        {
                            for (int i = 0; i < table.Columns.Count; i++)
                            {
                                writer.Write(row[i].ToString());
                                if (i < table.Columns.Count - 1) writer.Write(";");
                            }
                            writer.WriteLine();
                        }
                    }

                    MessageBox.Show($"История продаж экспортирована в файл:\n{saveFileDialog.FileName}",
                        "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка экспорта: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadSalesHistory();
        }
    }
}