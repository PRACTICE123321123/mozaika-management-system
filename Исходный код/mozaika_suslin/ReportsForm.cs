using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Drawing;
using System.IO;
using System.Text;

namespace mozaika_suslin
{
    public partial class ReportsForm : Form
    {
        private string connectionString = "Data Source=ADCLG1;Initial Catalog=Mozaika_Suslin;Integrated Security=True;Encrypt=False";

        public ReportsForm()
        {
            InitializeComponent();
            LoadReportTypes();
        }

        private void LoadReportTypes()
        {
            comboBoxReportType.Items.AddRange(new string[] {
                "Отчет по продажам",
                "Статистика по партнерам",
                "Анализ производства",
                "Финансовая отчетность",
                "Остатки продукции на складе",
                "Движение материалов"
            });
            comboBoxReportType.SelectedIndex = 0;
        }

        private void btnGenerateReport_Click(object sender, EventArgs e)
        {
            string reportType = comboBoxReportType.SelectedItem.ToString();

            try
            {
                switch (reportType)
                {
                    case "Отчет по продажам":
                        GenerateSalesReport();
                        break;
                    case "Статистика по партнерам":
                        GeneratePartnersReport();
                        break;
                    case "Анализ производства":
                        GenerateProductionReport();
                        break;
                    case "Финансовая отчетность":
                        GenerateFinancialReport();
                        break;
                    case "Остатки продукции на складе":
                        GenerateProductsStockReport();
                        break;
                    case "Движение материалов":
                        GenerateMaterialsMovementReport();
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка генерации отчета: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GenerateSalesReport()
        {
            string query = @"SELECT 
                            DATEPART(MONTH, z.дата_создания) as Месяц,
                            DATEPART(YEAR, z.дата_создания) as Год,
                            COUNT(*) as Количество_заявок,
                            SUM(z.общая_стоимость) as Общая_сумма,
                            AVG(z.общая_стоимость) as Средний_чек
                            FROM Заявки z
                            WHERE z.статус IN ('Оплачена', 'Отгружено')
                            AND z.дата_создания BETWEEN @StartDate AND @EndDate
                            GROUP BY DATEPART(YEAR, z.дата_создания), DATEPART(MONTH, z.дата_создания)
                            ORDER BY Год, Месяц";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@StartDate", dateTimePickerStart.Value.Date);
                    command.Parameters.AddWithValue("@EndDate", dateTimePickerEnd.Value.Date.AddDays(1));

                    DataTable table = new DataTable();
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(table);
                    }

                    dataGridViewReport.DataSource = table;
                    ApplyReportStyling(table);
                    lblReportTitle.Text = $"Отчет по продажам за период: {dateTimePickerStart.Value:dd.MM.yyyy} - {dateTimePickerEnd.Value:dd.MM.yyyy}";
                }
            }
        }

        private void GeneratePartnersReport()
        {
            string query = @"SELECT 
                            p.наименование_компании as Партнер,
                            p.рейтинг as Рейтинг,
                            COUNT(z.id_заявки) as Количество_заявок,
                            SUM(z.общая_стоимость) as Общий_объем,
                            MAX(h.объём_продаж) as Макс_объем_продаж
                            FROM Партнеры p
                            LEFT JOIN Заявки z ON p.id_партнера = z.id_партнера
                            LEFT JOIN История_продаж h ON p.id_партнера = h.id_партнера
                            GROUP BY p.id_партнера, p.наименование_компании, p.рейтинг
                            ORDER BY Общий_объем DESC";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                DataTable table = new DataTable();
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                {
                    adapter.Fill(table);
                }

                dataGridViewReport.DataSource = table;
                ApplyReportStyling(table);
                lblReportTitle.Text = "Статистика по партнерам";
            }
        }

        private void GenerateProductionReport()
        {
            string query = @"SELECT 
                            pr.наименование as Продукция,
                            pr.количество_на_складе as Остаток,
                            pr.себестоимость,
                            pr.минимальная_стоимость,
                            COUNT(DISTINCT sp.id_материала) as Количество_материалов,
                            (SELECT COUNT(*) FROM Состав_заявки sz WHERE sz.id_продукции = pr.id_продукции) as Количество_в_заявках
                            FROM Продукция pr
                            LEFT JOIN Спецификация_продукции sp ON pr.id_продукции = sp.id_продукции
                            GROUP BY pr.id_продукции, pr.наименование, pr.количество_на_складе, pr.себестоимость, pr.минимальная_стоимость
                            ORDER BY Количество_в_заявках DESC";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                DataTable table = new DataTable();
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                {
                    adapter.Fill(table);
                }

                dataGridViewReport.DataSource = table;
                ApplyReportStyling(table);
                lblReportTitle.Text = "Анализ производства";
            }
        }

        private void GenerateFinancialReport()
        {
            string query = @"SELECT 
                            'Выручка от продаж' as Показатель,
                            SUM(z.общая_стоимость) as Сумма
                            FROM Заявки z
                            WHERE z.статус IN ('Оплачена', 'Отгружено')
                            AND z.дата_создания BETWEEN @StartDate AND @EndDate
                            UNION ALL
                            SELECT 
                            'Себестоимость продукции',
                            SUM(pr.себестоимость * sz.количество)
                            FROM Состав_заявки sz
                            INNER JOIN Заявки z ON sz.id_заявки = z.id_заявки
                            INNER JOIN Продукция pr ON sz.id_продукции = pr.id_продукции
                            WHERE z.статус IN ('Оплачена', 'Отгружено')
                            AND z.дата_создания BETWEEN @StartDate AND @EndDate
                            UNION ALL
                            SELECT 
                            'Валовая прибыль',
                            SUM(z.общая_стоимость) - SUM(pr.себестоимость * sz.количество)
                            FROM Заявки z
                            INNER JOIN Состав_заявки sz ON z.id_заявки = sz.id_заявки
                            INNER JOIN Продукция pr ON sz.id_продукции = pr.id_продукции
                            WHERE z.статус IN ('Оплачена', 'Отгружено')
                            AND z.дата_создания BETWEEN @StartDate AND @EndDate";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@StartDate", dateTimePickerStart.Value.Date);
                    command.Parameters.AddWithValue("@EndDate", dateTimePickerEnd.Value.Date.AddDays(1));

                    DataTable table = new DataTable();
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(table);
                    }

                    dataGridViewReport.DataSource = table;
                    ApplyReportStyling(table);
                    lblReportTitle.Text = "Финансовая отчетность";
                }
            }
        }

        private void GenerateProductsStockReport()
        {
            string query = @"SELECT 
                            артикул as Артикул,
                            наименование as Наименование,
                            количество_на_складе as Остаток,
                            минимальная_стоимость as Цена,
                            себестоимость,
                            (минимальная_стоимость - себестоимость) as Прибыль_на_единицу,
                            ((минимальная_стоимость - себестоимость) * количество_на_складе) as Общая_прибыль
                            FROM Продукция
                            ORDER BY количество_на_складе ASC";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                DataTable table = new DataTable();
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                {
                    adapter.Fill(table);
                }

                dataGridViewReport.DataSource = table;
                ApplyReportStyling(table);
                lblReportTitle.Text = "Остатки продукции на складе с аналитикой прибыли";
            }
        }

        private void GenerateMaterialsMovementReport()
        {
            string query = @"SELECT 
                            m.наименование as Материал,
                            m.количество_на_складе as Текущий_остаток,
                            m.минимальный_остаток as Мин_остаток,
                            p.наименование as Поставщик,
                            CASE 
                                WHEN m.количество_на_складе < m.минимальный_остаток THEN 'ТРЕБУЕТСЯ ЗАКАЗ'
                                ELSE 'НОРМА'
                            END as Статус
                            FROM Материалы m
                            INNER JOIN Поставщики p ON m.id_поставщика = p.id_поставщика
                            ORDER BY m.количество_на_складе ASC";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                DataTable table = new DataTable();
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                {
                    adapter.Fill(table);
                }

                dataGridViewReport.DataSource = table;
                ApplyReportStyling(table);
                lblReportTitle.Text = "Движение материалов";
            }
        }

        private void ApplyReportStyling(DataTable table)
        {
            // Очищаем существующие стили
            dataGridViewReport.AutoGenerateColumns = true;
            dataGridViewReport.DataSource = table;

            // Настраиваем внешний вид
            dataGridViewReport.BorderStyle = BorderStyle.None;
            dataGridViewReport.EnableHeadersVisualStyles = false;
            dataGridViewReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewReport.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            dataGridViewReport.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            // Стили для заголовков
            dataGridViewReport.ColumnHeadersDefaultCellStyle.BackColor = Color.SteelBlue;
            dataGridViewReport.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridViewReport.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // Стили для строк
            dataGridViewReport.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray;
            dataGridViewReport.RowsDefaultCellStyle.BackColor = Color.White;
            dataGridViewReport.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            // Особые стили для числовых колонок
            foreach (DataGridViewColumn column in dataGridViewReport.Columns)
            {
                if (column.Name.Contains("Стоимость") || column.Name.Contains("Цена") ||
                    column.Name.Contains("Сумма") || column.Name.Contains("себестоимость") ||
                    column.Name.Contains("Объем") || column.Name.Contains("Прибыль") ||
                    column.Name.Contains("Чек"))
                {
                    column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    column.DefaultCellStyle.Format = "N2";
                    column.DefaultCellStyle.ForeColor = Color.DarkGreen;
                    column.DefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                }

                if (column.Name.Contains("Количество") || column.Name.Contains("Остаток"))
                {
                    column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    column.DefaultCellStyle.Format = "N0";
                }

                // Автоподбор ширины для длинных текстов
                if (column.ValueType == typeof(string))
                {
                    column.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                }
            }

            // Добавляем подсветку для важных значений
            dataGridViewReport.CellFormatting += (s, e) =>
            {
                if (e.Value != null && e.ColumnIndex >= 0 && e.RowIndex >= 0)
                {
                    // Подсветка низких остатков красным
                    if (dataGridViewReport.Columns[e.ColumnIndex].Name.Contains("Остаток") &&
                        int.TryParse(e.Value.ToString(), out int stock))
                    {
                        if (stock < 50) // Порог для низких остатков
                        {
                            e.CellStyle.BackColor = Color.LightCoral;
                            e.CellStyle.ForeColor = Color.DarkRed;
                        }
                    }

                    // Подсветка высокой прибыли зеленым
                    if (dataGridViewReport.Columns[e.ColumnIndex].Name.Contains("Прибыль") &&
                        decimal.TryParse(e.Value.ToString(), out decimal profit) && profit > 10000)
                    {
                        e.CellStyle.BackColor = Color.LightGreen;
                        e.CellStyle.ForeColor = Color.DarkGreen;
                    }

                    // Подсветка статуса "ТРЕБУЕТСЯ ЗАКАЗ"
                    if (dataGridViewReport.Columns[e.ColumnIndex].Name.Contains("Статус") &&
                        e.Value.ToString() == "ТРЕБУЕТСЯ ЗАКАЗ")
                    {
                        e.CellStyle.BackColor = Color.LightCoral;
                        e.CellStyle.ForeColor = Color.DarkRed;
                        e.CellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                    }
                }
            };
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (dataGridViewReport.DataSource == null)
            {
                MessageBox.Show("Сначала сгенерируйте отчет", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "CSV files (*.csv)|*.csv";
                saveFileDialog.Title = "Экспорт отчета";
                saveFileDialog.FileName = $"Отчет_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    DataTable table = (DataTable)dataGridViewReport.DataSource;

                    // Используем правильную кодировку UTF-8 с BOM для русского языка
                    using (StreamWriter writer = new StreamWriter(saveFileDialog.FileName, false, Encoding.UTF8))
                    {
                        // Добавляем BOM для корректного отображения в Excel
                        byte[] bom = Encoding.UTF8.GetPreamble();
                        writer.BaseStream.Write(bom, 0, bom.Length);

                        // Заголовок отчета
                        writer.WriteLine($"Отчет: {lblReportTitle.Text}");
                        writer.WriteLine($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}");
                        writer.WriteLine();

                        // Заголовки колонок
                        for (int i = 0; i < table.Columns.Count; i++)
                        {
                            writer.Write($"\"{table.Columns[i].ColumnName}\"");
                            if (i < table.Columns.Count - 1) writer.Write(";");
                        }
                        writer.WriteLine();

                        // Данные
                        foreach (DataRow row in table.Rows)
                        {
                            for (int i = 0; i < table.Columns.Count; i++)
                            {
                                string value = row[i].ToString();
                                // Экранируем кавычки и добавляем их вокруг значения
                                value = value.Replace("\"", "\"\"");
                                writer.Write($"\"{value}\"");
                                if (i < table.Columns.Count - 1) writer.Write(";");
                            }
                            writer.WriteLine();
                        }

                        // Подвал с итогами (для финансовых отчетов)
                        if (table.Columns.Contains("Сумма") || table.Columns.Contains("Общая_сумма"))
                        {
                            writer.WriteLine();
                            decimal total = 0;
                            foreach (DataRow row in table.Rows)
                            {
                                if (table.Columns.Contains("Сумма") && decimal.TryParse(row["Сумма"].ToString(), out decimal sum))
                                    total += sum;
                                else if (table.Columns.Contains("Общая_сумма") && decimal.TryParse(row["Общая_сумма"].ToString(), out decimal totalSum))
                                    total += totalSum;
                            }
                            writer.WriteLine($"\"ИТОГО:\";\"{total:C}\"");
                        }
                    }

                    MessageBox.Show($"Отчет успешно экспортирован в файл:\n{saveFileDialog.FileName}", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка экспорта: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnQuickExport_Click(object sender, EventArgs e)
        {
            if (dataGridViewReport.DataSource == null)
            {
                MessageBox.Show("Сначала сгенерируйте отчет", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                // Создаем временный файл на рабочем столе
                string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                string fileName = Path.Combine(desktopPath, $"Отчет_Мозаика_{DateTime.Now:yyyyMMdd_HHmmss}.csv");

                DataTable table = (DataTable)dataGridViewReport.DataSource;

                using (StreamWriter writer = new StreamWriter(fileName, false, Encoding.UTF8))
                {
                    byte[] bom = Encoding.UTF8.GetPreamble();
                    writer.BaseStream.Write(bom, 0, bom.Length);

                    // Красивый заголовок
                    writer.WriteLine($"Производственная компания 'Мозаика'");
                    writer.WriteLine($"ОТЧЕТ: {lblReportTitle.Text}");
                    writer.WriteLine($"Период: {dateTimePickerStart.Value:dd.MM.yyyy} - {dateTimePickerEnd.Value:dd.MM.yyyy}");
                    writer.WriteLine($"Сформирован: {DateTime.Now:dd.MM.yyyy HH:mm}");
                    writer.WriteLine();

                    // Заголовки
                    for (int i = 0; i < table.Columns.Count; i++)
                    {
                        writer.Write($"{table.Columns[i].ColumnName}");
                        if (i < table.Columns.Count - 1) writer.Write(";");
                    }
                    writer.WriteLine();

                    // Данные
                    foreach (DataRow row in table.Rows)
                    {
                        for (int i = 0; i < table.Columns.Count; i++)
                        {
                            string value = row[i].ToString().Replace(";", ",");
                            writer.Write($"{value}");
                            if (i < table.Columns.Count - 1) writer.Write(";");
                        }
                        writer.WriteLine();
                    }

                    // Итоги
                    writer.WriteLine();
                    writer.WriteLine($"Всего записей: {table.Rows.Count}");
                }

                MessageBox.Show($"Отчет сохранен на рабочем столе:\n{fileName}", "Экспорт завершен",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка экспорта: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}