using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace mozaika_suslin
{
    public partial class EmployeesForm : Form
    {
        private string connectionString = "Data Source=ADCLG1;Initial Catalog=Mozaika_Suslin;Integrated Security=True;Encrypt=False";
        private DataTable employeesTable;
        private SqlDataAdapter dataAdapter;
        private BindingSource bindingSource;

        public EmployeesForm()
        {
            InitializeComponent();
            LoadEmployees();
            LoadUsers();
        }

        private void LoadEmployees()
        {
            try
            {
                string query = @"SELECT s.*, u.электронная_почта as Email, u.роль as Роль
                                FROM Сотрудники s
                                INNER JOIN Пользователи u ON s.id_пользователя = u.id_пользователя
                                ORDER BY s.фио";

                employeesTable = new DataTable();
                dataAdapter = new SqlDataAdapter(query, connectionString);
                SqlCommandBuilder commandBuilder = new SqlCommandBuilder(dataAdapter);

                dataAdapter.Fill(employeesTable);
                bindingSource = new BindingSource();
                bindingSource.DataSource = employeesTable;

                dataGridViewEmployees.DataSource = bindingSource;
                ConfigureDataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadUsers()
        {
            try
            {
                string query = "SELECT id_пользователя, фио, электронная_почта FROM Пользователи";
                DataTable users = new DataTable();
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, connectionString))
                {
                    adapter.Fill(users);
                }

                comboBoxUsers.DataSource = users;
                comboBoxUsers.DisplayMember = "фио";
                comboBoxUsers.ValueMember = "id_пользователя";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки пользователей: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureDataGridView()
        {
            dataGridViewEmployees.AutoGenerateColumns = false;
            dataGridViewEmployees.Columns.Clear();

            dataGridViewEmployees.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "id_сотрудника",
                HeaderText = "ID",
                ReadOnly = true,
                Width = 50
            });

            dataGridViewEmployees.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "фио",
                HeaderText = "ФИО",
                Width = 200
            });

            dataGridViewEmployees.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "должность",
                HeaderText = "Должность",
                Width = 150
            });

            dataGridViewEmployees.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "телефон",
                HeaderText = "Телефон",
                Width = 120
            });

            dataGridViewEmployees.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "Email",
                HeaderText = "Email",
                Width = 150,
                ReadOnly = true
            });

            dataGridViewEmployees.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "Роль",
                HeaderText = "Роль",
                Width = 100,
                ReadOnly = true
            });

            dataGridViewEmployees.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "дата_приёма",
                HeaderText = "Дата приема",
                Width = 100
            });
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (comboBoxUsers.SelectedValue == null)
            {
                MessageBox.Show("Выберите пользователя", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = @"INSERT INTO Сотрудники (id_пользователя, фио, должность, телефон, банковские_реквизиты, дата_приёма)
                                   VALUES (@UserId, @FullName, @Position, @Phone, @BankDetails, @HireDate)";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserId", comboBoxUsers.SelectedValue);
                        command.Parameters.AddWithValue("@FullName", "Новый сотрудник");
                        command.Parameters.AddWithValue("@Position", "Сотрудник");
                        command.Parameters.AddWithValue("@Phone", "");
                        command.Parameters.AddWithValue("@BankDetails", "");
                        command.Parameters.AddWithValue("@HireDate", DateTime.Today);
                        command.ExecuteNonQuery();
                    }
                }
                LoadEmployees();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления сотрудника: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                dataAdapter.Update(employeesTable);
                MessageBox.Show("Изменения сохранены", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}