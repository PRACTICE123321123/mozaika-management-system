using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace mozaika_suslin
{
    public partial class OrderItemsForm : Form
    {
        private string connectionString = "Data Source=ADCLG1;Initial Catalog=Mozaika_Suslin;Integrated Security=True;Encrypt=False";
        private DataTable orderItemsTable;
        private SqlDataAdapter dataAdapter;
        private BindingSource bindingSource;
        private int orderId;

        public OrderItemsForm(int orderId)
        {
            InitializeComponent();
            this.orderId = orderId;
            LoadOrderItems();
            LoadProducts();
            UpdateOrderTotal();
        }

        private void LoadOrderItems()
        {
            try
            {
                string query = @"SELECT oi.id_записи, oi.id_продукции, p.наименование as Продукция, 
                                oi.количество, oi.стоимость_единицы,
                                (oi.количество * oi.стоимость_единицы) as Сумма
                                FROM Состав_заявки oi
                                INNER JOIN Продукция p ON oi.id_продукции = p.id_продукции
                                WHERE oi.id_заявки = @OrderId";

                orderItemsTable = new DataTable();
                dataAdapter = new SqlDataAdapter(query, connectionString);
                dataAdapter.SelectCommand.Parameters.AddWithValue("@OrderId", orderId);
                SqlCommandBuilder commandBuilder = new SqlCommandBuilder(dataAdapter);

                dataAdapter.Fill(orderItemsTable);
                bindingSource = new BindingSource();
                bindingSource.DataSource = orderItemsTable;

                dataGridViewOrderItems.DataSource = bindingSource;
                ConfigureDataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadProducts()
        {
            try
            {
                string query = "SELECT id_продукции, наименование, минимальная_стоимость FROM Продукция";
                DataTable products = new DataTable();
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, connectionString))
                {
                    adapter.Fill(products);
                }

                comboBoxProducts.DataSource = products;
                comboBoxProducts.DisplayMember = "наименование";
                comboBoxProducts.ValueMember = "id_продукции";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки продукции: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureDataGridView()
        {
            dataGridViewOrderItems.AutoGenerateColumns = false;
            dataGridViewOrderItems.Columns.Clear();

            dataGridViewOrderItems.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "id_записи",
                HeaderText = "ID",
                ReadOnly = true,
                Width = 50
            });

            dataGridViewOrderItems.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "Продукция",
                HeaderText = "Продукция",
                Width = 200,
                ReadOnly = true
            });

            dataGridViewOrderItems.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "количество",
                HeaderText = "Количество",
                Width = 100
            });

            dataGridViewOrderItems.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "стоимость_единицы",
                HeaderText = "Цена за ед.",
                Width = 100
            });

            dataGridViewOrderItems.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "Сумма",
                HeaderText = "Сумма",
                Width = 100,
                ReadOnly = true
            });
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (comboBoxProducts.SelectedValue == null || numericQuantity.Value <= 0)
            {
                MessageBox.Show("Выберите продукцию и укажите количество", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                DataRow productRow = ((DataRowView)comboBoxProducts.SelectedItem).Row;
                decimal price = Convert.ToDecimal(productRow["минимальная_стоимость"]);

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = @"INSERT INTO Состав_заявки (id_заявки, id_продукции, количество, стоимость_единицы)
                                   VALUES (@OrderId, @ProductId, @Quantity, @Price)";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@OrderId", orderId);
                        command.Parameters.AddWithValue("@ProductId", comboBoxProducts.SelectedValue);
                        command.Parameters.AddWithValue("@Quantity", numericQuantity.Value);
                        command.Parameters.AddWithValue("@Price", price);
                        command.ExecuteNonQuery();
                    }
                }
                LoadOrderItems();
                UpdateOrderTotal();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления продукции: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewOrderItems.CurrentRow != null)
            {
                if (MessageBox.Show("Удалить выбранную позицию?", "Подтверждение",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    int recordId = Convert.ToInt32(dataGridViewOrderItems.CurrentRow.Cells["id_записи"].Value);

                    try
                    {
                        using (SqlConnection connection = new SqlConnection(connectionString))
                        {
                            connection.Open();
                            string query = "DELETE FROM Состав_заявки WHERE id_записи = @RecordId";
                            using (SqlCommand command = new SqlCommand(query, connection))
                            {
                                command.Parameters.AddWithValue("@RecordId", recordId);
                                command.ExecuteNonQuery();
                            }
                        }
                        LoadOrderItems();
                        UpdateOrderTotal();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void UpdateOrderTotal()
        {
            decimal total = 0;
            foreach (DataRow row in orderItemsTable.Rows)
            {
                total += Convert.ToDecimal(row["Сумма"]);
            }
            lblTotal.Text = $"Общая сумма: {total:C}";
        }
    }
}