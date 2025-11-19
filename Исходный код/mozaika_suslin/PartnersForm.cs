using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace mozaika_suslin
{
    public partial class PartnersForm : Form
    {
        private string connectionString = "Data Source=ADCLG1;Initial Catalog=Mozaika_Suslin;Integrated Security=True;Encrypt=False";
        private DataTable partnersTable;
        private SqlDataAdapter dataAdapter;
        private BindingSource bindingSource;

        public PartnersForm()
        {
            InitializeComponent();
            LoadPartners();
        }

        private void LoadPartners()
        {
            try
            {
                string query = @"SELECT * FROM Партнеры ORDER BY наименование_компании";

                partnersTable = new DataTable();
                dataAdapter = new SqlDataAdapter(query, connectionString);
                SqlCommandBuilder commandBuilder = new SqlCommandBuilder(dataAdapter);

                dataAdapter.Fill(partnersTable);
                bindingSource = new BindingSource();
                bindingSource.DataSource = partnersTable;

                dataGridViewPartners.DataSource = bindingSource;
                ConfigureDataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureDataGridView()
        {
            dataGridViewPartners.AutoGenerateColumns = false;
            dataGridViewPartners.Columns.Clear();

            dataGridViewPartners.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "id_партнера",
                HeaderText = "ID",
                ReadOnly = true,
                Width = 50
            });

            dataGridViewPartners.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "наименование_компании",
                HeaderText = "Наименование компании",
                Width = 200
            });

            dataGridViewPartners.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "инн",
                HeaderText = "ИНН",
                Width = 100
            });

            dataGridViewPartners.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "фио_директора",
                HeaderText = "ФИО директора",
                Width = 150
            });

            dataGridViewPartners.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "телефон",
                HeaderText = "Телефон",
                Width = 100
            });

            dataGridViewPartners.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "email",
                HeaderText = "Email",
                Width = 150
            });

            dataGridViewPartners.Columns.Add(new DataGridViewComboBoxColumn()
            {
                DataPropertyName = "рейтинг",
                HeaderText = "Рейтинг",
                Width = 100,
                DataSource = new string[] { "Низкий", "Стандартный", "Высокий", "Премьер" }
            });
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                // Создаем новую строку с корректными временными значениями
                DataRow newRow = partnersTable.NewRow();

                // Устанавливаем временные значения для обязательных полей
                newRow["наименование_компании"] = "Новый партнер";
                newRow["юридический_адрес"] = "Адрес не указан";
                newRow["инн"] = GenerateTemporaryINN(); // Генерируем временный ИНН
                newRow["фио_директора"] = "ФИО не указано";
                newRow["телефон"] = "+70000000000";
                newRow["email"] = "email@example.com";
                newRow["рейтинг"] = "Стандартный";

                partnersTable.Rows.Add(newRow);

                // Автоматически переходим к редактированию названия компании
                dataGridViewPartners.CurrentCell = dataGridViewPartners.Rows[dataGridViewPartners.Rows.Count - 1].Cells["наименование_компании"];
                dataGridViewPartners.BeginEdit(true);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании нового партнера: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Метод для генерации временного ИНН
        private string GenerateTemporaryINN()
        {
            Random random = new Random();
            return "temp" + random.Next(100000, 999999).ToString();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewPartners.CurrentRow != null)
            {
                if (MessageBox.Show("Удалить выбранного партнера?", "Подтверждение",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        bindingSource.RemoveCurrent();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                // Валидация данных перед сохранением
                if (ValidatePartnerData())
                {
                    dataAdapter.Update(partnersTable);
                    MessageBox.Show("Изменения сохранены", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627) // Ошибка уникальности (duplicate key)
                {
                    MessageBox.Show("Ошибка: Партнер с таким ИНН уже существует в системе.", "Ошибка уникальности", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Метод для валидации данных партнеров
        private bool ValidatePartnerData()
        {
            foreach (DataRow row in partnersTable.Rows)
            {
                if (row.RowState == DataRowState.Added || row.RowState == DataRowState.Modified)
                {
                    // Проверяем обязательные поля
                    if (string.IsNullOrEmpty(row["наименование_компании"]?.ToString()))
                    {
                        MessageBox.Show("Поле 'Наименование компании' является обязательным для заполнения.", "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }

                    if (string.IsNullOrEmpty(row["инн"]?.ToString()))
                    {
                        MessageBox.Show("Поле 'ИНН' является обязательным для заполнения.", "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }

                    if (string.IsNullOrEmpty(row["фио_директора"]?.ToString()))
                    {
                        MessageBox.Show("Поле 'ФИО директора' является обязательным для заполнения.", "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }

                    // Проверяем формат ИНН (должен быть 10 или 12 цифр)
                    string inn = row["инн"].ToString();
                    if (inn.StartsWith("temp"))
                    {
                        MessageBox.Show("Пожалуйста, замените временный ИНН на действительный номер ИНН.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }

                    if (!System.Text.RegularExpressions.Regex.IsMatch(inn, @"^\d{10}$|^\d{12}$"))
                    {
                        MessageBox.Show("ИНН должен содержать 10 или 12 цифр.", "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }
            }
            return true;
        }

        private void btnShowSalesHistory_Click(object sender, EventArgs e)
        {
            if (dataGridViewPartners.CurrentRow != null)
            {
                try
                {
                    // Проверяем, что у нас есть правильное значение ID
                    if (dataGridViewPartners.CurrentRow.Cells["id_партнера"].Value == null)
                    {
                        MessageBox.Show("Не удалось получить ID партнера. Выберите партнера и попробуйте снова.",
                            "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    int partnerId = Convert.ToInt32(dataGridViewPartners.CurrentRow.Cells["id_партнера"].Value);

                    // Проверяем, что ID валидный
                    if (partnerId <= 0)
                    {
                        MessageBox.Show("Некорректный ID партнера.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // Выводим отладочную информацию
                    string partnerName = dataGridViewPartners.CurrentRow.Cells["наименование_компании"].Value?.ToString() ?? "Неизвестно";
                    MessageBox.Show($"Открываем историю продаж для:\nПартнер: {partnerName}\nID: {partnerId}",
                        "Отладочная информация", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    SalesHistoryForm historyForm = new SalesHistoryForm(partnerId);
                    historyForm.ShowDialog();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при открытии истории продаж: {ex.Message}\n\nStack Trace:\n{ex.StackTrace}",
                        "Критическая ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Выберите партнера из таблицы", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // Обработчик события для проверки данных при редактировании
        private void dataGridViewPartners_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (dataGridViewPartners.Columns[e.ColumnIndex].Name == "инн" && e.FormattedValue != null)
            {
                string inn = e.FormattedValue.ToString();
                if (!string.IsNullOrEmpty(inn) && !inn.StartsWith("temp"))
                {
                    if (!System.Text.RegularExpressions.Regex.IsMatch(inn, @"^\d{10}$|^\d{12}$"))
                    {
                        dataGridViewPartners.Rows[e.RowIndex].ErrorText = "ИНН должен содержать 10 или 12 цифр";
                        e.Cancel = true;
                    }
                }
            }
        }

        private void dataGridViewPartners_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            // Очищаем сообщение об ошибке
            dataGridViewPartners.Rows[e.RowIndex].ErrorText = null;
        }
    }
}