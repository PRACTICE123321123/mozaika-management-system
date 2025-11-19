using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace mozaika_suslin
{
    public partial class ProductSpecificationForm : Form
    {
        private string connectionString = "Data Source=ADCLG1;Initial Catalog=Mozaika_Suslin;Integrated Security=True;Encrypt=False";
        private DataTable specificationTable;
        private SqlDataAdapter dataAdapter;
        private BindingSource bindingSource;
        private int productId;
        private string productName;

        public ProductSpecificationForm(int productId, string productName)
        {
            InitializeComponent();
            this.productId = productId;
            this.productName = productName;
            LoadSpecification();
            LoadMaterials();
            UpdateTitle();
        }

        private void UpdateTitle()
        {
            this.Text = $"Спецификация продукции: {productName}";
        }

        private void LoadSpecification()
        {
            try
            {
                string query = @"SELECT s.id_спецификации, m.id_материала, m.наименование as Материал, 
                                m.единица_измерения as Единица
                                FROM Спецификация_продукции s
                                INNER JOIN Материалы m ON s.id_материала = m.id_материала
                                WHERE s.id_продукции = @ProductId";

                specificationTable = new DataTable();
                dataAdapter = new SqlDataAdapter(query, connectionString);
                dataAdapter.SelectCommand.Parameters.AddWithValue("@ProductId", productId);
                SqlCommandBuilder commandBuilder = new SqlCommandBuilder(dataAdapter);

                dataAdapter.Fill(specificationTable);
                bindingSource = new BindingSource();
                bindingSource.DataSource = specificationTable;

                dataGridViewSpecification.DataSource = bindingSource;
                ConfigureDataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadMaterials()
        {
            try
            {
                string query = "SELECT id_материала, наименование FROM Материалы";
                DataTable materials = new DataTable();
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, connectionString))
                {
                    adapter.Fill(materials);
                }

                comboBoxMaterials.DataSource = materials;
                comboBoxMaterials.DisplayMember = "наименование";
                comboBoxMaterials.ValueMember = "id_материала";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки материалов: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureDataGridView()
        {
            dataGridViewSpecification.AutoGenerateColumns = false;
            dataGridViewSpecification.Columns.Clear();

            dataGridViewSpecification.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "id_спецификации",
                HeaderText = "ID",
                ReadOnly = true,
                Width = 50
            });

            dataGridViewSpecification.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "Материал",
                HeaderText = "Материал",
                Width = 250,
                ReadOnly = true
            });

            dataGridViewSpecification.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "Единица",
                HeaderText = "Ед. изм.",
                Width = 80,
                ReadOnly = true
            });
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (comboBoxMaterials.SelectedValue == null)
            {
                MessageBox.Show("Выберите материал", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = @"INSERT INTO Спецификация_продукции (id_продукции, id_материала)
                                   VALUES (@ProductId, @MaterialId)";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ProductId", productId);
                        command.Parameters.AddWithValue("@MaterialId", comboBoxMaterials.SelectedValue);
                        command.ExecuteNonQuery();
                    }
                }
                LoadSpecification();
            }
            catch (SqlException ex) when (ex.Number == 2627) // Ошибка уникальности
            {
                MessageBox.Show("Этот материал уже есть в спецификации", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления материала: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewSpecification.CurrentRow != null)
            {
                if (MessageBox.Show("Удалить выбранный материал из спецификации?", "Подтверждение",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    int specificationId = Convert.ToInt32(dataGridViewSpecification.CurrentRow.Cells["id_спецификации"].Value);

                    try
                    {
                        using (SqlConnection connection = new SqlConnection(connectionString))
                        {
                            connection.Open();
                            string query = "DELETE FROM Спецификация_продукции WHERE id_спецификации = @SpecId";
                            using (SqlCommand command = new SqlCommand(query, connection))
                            {
                                command.Parameters.AddWithValue("@SpecId", specificationId);
                                command.ExecuteNonQuery();
                            }
                        }
                        LoadSpecification();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}