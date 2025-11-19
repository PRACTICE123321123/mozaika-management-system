using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace mozaika_suslin
{
    public partial class SettingsForm : Form
    {
        private string connectionString = "Data Source=ADCLG1;Initial Catalog=Mozaika_Suslin;Integrated Security=True;Encrypt=False";

        public SettingsForm()
        {
            InitializeComponent();
            LoadRoles();
            LoadSystemSettings();
        }

        private void LoadRoles()
        {
            try
            {
                string query = "SELECT * FROM Роли";
                DataTable roles = new DataTable();
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, connectionString))
                {
                    adapter.Fill(roles);
                }

                dataGridViewRoles.DataSource = roles;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки ролей: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadSystemSettings()
        {
            // Загрузка системных настроек (заглушка)
            textBoxCompanyName.Text = "Производственная компания 'Мозаика'";
            textBoxEmail.Text = "info@mozaika.ru";
            textBoxPhone.Text = "+7 (495) 123-45-67";
            numericUpDownSessionTimeout.Value = 60;
            checkBoxAutoBackup.Checked = true;
            numericUpDownBackupInterval.Value = 24;
        }

        private void btnAddRole_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "INSERT INTO Роли (наименование_роли, описание_роли) VALUES (@Name, @Description)";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Name", "Новая роль");
                        command.Parameters.AddWithValue("@Description", "Описание новой роли");
                        command.ExecuteNonQuery();
                    }
                }
                LoadRoles();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления роли: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSaveRoles_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable roles = (DataTable)dataGridViewRoles.DataSource;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM Роли", connection))
                    {
                        SqlCommandBuilder builder = new SqlCommandBuilder(adapter);
                        adapter.Update(roles);
                    }
                }
                MessageBox.Show("Роли сохранены", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения ролей: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSaveSettings_Click(object sender, EventArgs e)
        {
            try
            {
                // Сохранение системных настроек (заглушка)
                MessageBox.Show("Системные настройки сохранены", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения настроек: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBackup_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Backup files (*.bak)|*.bak";
                saveFileDialog.FileName = $"Mozaika_Backup_{DateTime.Now:yyyyMMdd_HHmmss}.bak";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        string query = $"BACKUP DATABASE Mozaika_Suslin TO DISK = '{saveFileDialog.FileName}'";

                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            command.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Резервная копия создана успешно", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка создания резервной копии: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRestore_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog openFileDialog = new OpenFileDialog();
                openFileDialog.Filter = "Backup files (*.bak)|*.bak";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    if (MessageBox.Show("Восстановление базы данных приведет к потере текущих данных. Продолжить?",
                        "Предупреждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    {
                        using (SqlConnection connection = new SqlConnection(connectionString))
                        {
                            connection.Open();

                            // Переводим БД в однопользовательский режим
                            string singleUserQuery = "ALTER DATABASE Mozaika_Suslin SET SINGLE_USER WITH ROLLBACK IMMEDIATE";
                            using (SqlCommand command = new SqlCommand(singleUserQuery, connection))
                            {
                                command.ExecuteNonQuery();
                            }

                            // Восстанавливаем из backup
                            string restoreQuery = $"RESTORE DATABASE Mozaika_Suslin FROM DISK = '{openFileDialog.FileName}' WITH REPLACE";
                            using (SqlCommand command = new SqlCommand(restoreQuery, connection))
                            {
                                command.ExecuteNonQuery();
                            }

                            // Возвращаем многопользовательский режим
                            string multiUserQuery = "ALTER DATABASE Mozaika_Suslin SET MULTI_USER";
                            using (SqlCommand command = new SqlCommand(multiUserQuery, connection))
                            {
                                command.ExecuteNonQuery();
                            }
                        }

                        MessageBox.Show("База данных восстановлена успешно", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка восстановления базы данных: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}