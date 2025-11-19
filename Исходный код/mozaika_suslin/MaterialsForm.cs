using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace mozaika_suslin
{
    public partial class MaterialsForm : Form
    {
        private string connectionString = "Data Source=ADCLG1;Initial Catalog=Mozaika_Suslin;Integrated Security=True;Encrypt=False";
        private DataTable materialsTable;
        private SqlDataAdapter dataAdapter;
        private BindingSource bindingSource;

        public MaterialsForm()
        {
            InitializeComponent();
            LoadMaterials();
            LoadSuppliers();
        }

        private void LoadMaterials()
        {
            try
            {
                string query = @"SELECT m.*, p.наименование as Поставщик 
                                FROM Материалы m
                                INNER JOIN Поставщики p ON m.id_поставщика = p.id_поставщика
                                ORDER BY m.наименование";

                materialsTable = new DataTable();
                dataAdapter = new SqlDataAdapter(query, connectionString);

                dataAdapter.Fill(materialsTable);
                bindingSource = new BindingSource();
                bindingSource.DataSource = materialsTable;

                dataGridViewMaterials.DataSource = bindingSource;
                ConfigureDataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadSuppliers()
        {
            try
            {
                string query = "SELECT id_поставщика, наименование FROM Поставщики";
                DataTable suppliers = new DataTable();
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, connectionString))
                {
                    adapter.Fill(suppliers);
                }

                comboBoxSuppliers.DataSource = suppliers;
                comboBoxSuppliers.DisplayMember = "наименование";
                comboBoxSuppliers.ValueMember = "id_поставщика";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки поставщиков: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureDataGridView()
        {
            dataGridViewMaterials.AutoGenerateColumns = false;
            dataGridViewMaterials.Columns.Clear();

            dataGridViewMaterials.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "id_материала",
                HeaderText = "ID",
                ReadOnly = true,
                Width = 50
            });

            dataGridViewMaterials.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "наименование",
                HeaderText = "Наименование",
                Width = 200
            });

            dataGridViewMaterials.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "Поставщик",
                HeaderText = "Поставщик",
                Width = 150,
                ReadOnly = true
            });

            dataGridViewMaterials.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "единица_измерения",
                HeaderText = "Ед. изм.",
                Width = 80
            });

            dataGridViewMaterials.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "стоимость",
                HeaderText = "Стоимость",
                Width = 100
            });

            dataGridViewMaterials.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "количество_на_складе",
                HeaderText = "Остаток",
                Width = 80
            });

            dataGridViewMaterials.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "минимальный_остаток",
                HeaderText = "Мин. остаток",
                Width = 90
            });
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (comboBoxSuppliers.SelectedValue == null)
            {
                MessageBox.Show("Выберите поставщика", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = @"INSERT INTO Материалы (id_поставщика, наименование, единица_измерения, стоимость, количество_на_складе, минимальный_остаток)
                                   VALUES (@SupplierId, @Name, @Unit, @Cost, @Quantity, @MinQuantity)";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@SupplierId", comboBoxSuppliers.SelectedValue);
                        command.Parameters.AddWithValue("@Name", "Новый материал");
                        command.Parameters.AddWithValue("@Unit", "шт.");
                        command.Parameters.AddWithValue("@Cost", 0);
                        command.Parameters.AddWithValue("@Quantity", 0);
                        command.Parameters.AddWithValue("@MinQuantity", 10);
                        command.ExecuteNonQuery();
                    }
                }
                LoadMaterials();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления материала: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnManageSuppliers_Click(object sender, EventArgs e)
        {
            SuppliersForm suppliersForm = new SuppliersForm();
            suppliersForm.ShowDialog();
            LoadSuppliers();
            LoadMaterials();
        }
    }
}