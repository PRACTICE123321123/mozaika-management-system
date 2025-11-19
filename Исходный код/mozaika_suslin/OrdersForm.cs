using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace mozaika_suslin
{
    public partial class OrdersForm : Form
    {
        private string connectionString = "Data Source=ADCLG1;Initial Catalog=Mozaika_Suslin;Integrated Security=True;Encrypt=False";
        private DataTable ordersTable;
        private SqlDataAdapter dataAdapter;
        private BindingSource bindingSource;
        private int currentUserId;

        public OrdersForm(int userId)
        {
            InitializeComponent();
            currentUserId = userId;
            LoadOrders();
            LoadPartners();
        }

        private void LoadOrders()
        {
            try
            {
                string query = @"SELECT z.id_заявки, p.наименование_компании as Партнер, 
                                z.дата_создания, z.статус, z.общая_стоимость,
                                z.дата_предоплаты, z.дата_полной_оплаты
                                FROM Заявки z
                                INNER JOIN Партнеры p ON z.id_партнера = p.id_партнера
                                ORDER BY z.дата_создания DESC";

                ordersTable = new DataTable();
                dataAdapter = new SqlDataAdapter(query, connectionString);
                SqlCommandBuilder commandBuilder = new SqlCommandBuilder(dataAdapter);

                dataAdapter.Fill(ordersTable);
                bindingSource = new BindingSource();
                bindingSource.DataSource = ordersTable;

                dataGridViewOrders.DataSource = bindingSource;
                ConfigureDataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadPartners()
        {
            try
            {
                string query = "SELECT id_партнера, наименование_компании FROM Партнеры";
                DataTable partners = new DataTable();
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, connectionString))
                {
                    adapter.Fill(partners);
                }
                comboBoxPartners.DataSource = partners;
                comboBoxPartners.DisplayMember = "наименование_компании";
                comboBoxPartners.ValueMember = "id_партнера";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки партнеров: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureDataGridView()
        {
            dataGridViewOrders.AutoGenerateColumns = false;
            dataGridViewOrders.Columns.Clear();

            dataGridViewOrders.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "id_заявки",
                HeaderText = "№",
                ReadOnly = true,
                Width = 50
            });

            dataGridViewOrders.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "Партнер",
                HeaderText = "Партнер",
                Width = 200,
                ReadOnly = true
            });

            dataGridViewOrders.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "дата_создания",
                HeaderText = "Дата создания",
                Width = 120,
                ReadOnly = true
            });

            dataGridViewOrders.Columns.Add(new DataGridViewComboBoxColumn()
            {
                DataPropertyName = "статус",
                HeaderText = "Статус",
                Width = 120,
                DataSource = new string[] { "Новая", "В обработке", "Ожидает предоплаты", "Оплачена", "В производстве", "Готово", "Отгружено", "Отменена" }
            });

            dataGridViewOrders.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "общая_стоимость",
                HeaderText = "Стоимость",
                Width = 100,
                ReadOnly = true
            });
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (comboBoxPartners.SelectedValue == null)
            {
                MessageBox.Show("Выберите партнера", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = @"INSERT INTO Заявки (id_партнера, id_сотрудника, дата_создания, статус, общая_стоимость)
                                   VALUES (@PartnerId, @EmployeeId, GETDATE(), 'Новая', 0)";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@PartnerId", comboBoxPartners.SelectedValue);
                        command.Parameters.AddWithValue("@EmployeeId", currentUserId);
                        command.ExecuteNonQuery();
                    }
                }
                LoadOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка создания заявки: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnShowOrderItems_Click(object sender, EventArgs e)
        {
            if (dataGridViewOrders.CurrentRow != null)
            {
                int orderId = Convert.ToInt32(dataGridViewOrders.CurrentRow.Cells["id_заявки"].Value);
                OrderItemsForm itemsForm = new OrderItemsForm(orderId);
                itemsForm.ShowDialog();
                LoadOrders(); // Обновляем данные после закрытия формы состава заявки
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                dataAdapter.Update(ordersTable);
                MessageBox.Show("Изменения сохранены", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}