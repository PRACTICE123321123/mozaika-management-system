using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace mozaika_suslin
{
    public partial class ProductsForm : Form
    {
        private string connectionString = "Data Source=ADCLG1;Initial Catalog=Mozaika_Suslin;Integrated Security=True;Encrypt=False";
        private DataTable productsTable;
        private SqlDataAdapter dataAdapter;
        private BindingSource bindingSource;

        public ProductsForm()
        {
            InitializeComponent();
            LoadProducts();
        }

        private void LoadProducts()
        {
            try
            {
                string query = @"SELECT * FROM Продукция ORDER BY артикул";

                productsTable = new DataTable();
                dataAdapter = new SqlDataAdapter(query, connectionString);
                SqlCommandBuilder commandBuilder = new SqlCommandBuilder(dataAdapter);

                dataAdapter.Fill(productsTable);
                bindingSource = new BindingSource();
                bindingSource.DataSource = productsTable;

                dataGridViewProducts.DataSource = bindingSource;
                ConfigureDataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureDataGridView()
        {
            dataGridViewProducts.AutoGenerateColumns = false;
            dataGridViewProducts.Columns.Clear();

            dataGridViewProducts.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "id_продукции",
                HeaderText = "ID",
                ReadOnly = true,
                Width = 50
            });

            dataGridViewProducts.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "артикул",
                HeaderText = "Артикул",
                Width = 100
            });

            dataGridViewProducts.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "наименование",
                HeaderText = "Наименование",
                Width = 200
            });

            dataGridViewProducts.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "минимальная_стоимость",
                HeaderText = "Мин. стоимость",
                Width = 100
            });

            dataGridViewProducts.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "себестоимость",
                HeaderText = "Себестоимость",
                Width = 100
            });

            dataGridViewProducts.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "количество_на_складе",
                HeaderText = "Остаток",
                Width = 80
            });
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            DataRow newRow = productsTable.NewRow();
            productsTable.Rows.Add(newRow);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewProducts.CurrentRow != null)
            {
                if (MessageBox.Show("Удалить выбранную продукцию?", "Подтверждение",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    bindingSource.RemoveCurrent();
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                dataAdapter.Update(productsTable);
                MessageBox.Show("Изменения сохранены", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnShowSpecification_Click(object sender, EventArgs e)
        {
            if (dataGridViewProducts.CurrentRow != null)
            {
                int productId = Convert.ToInt32(dataGridViewProducts.CurrentRow.Cells["id_продукции"].Value);
                string productName = dataGridViewProducts.CurrentRow.Cells["наименование"].Value.ToString();
                ProductSpecificationForm specForm = new ProductSpecificationForm(productId, productName);
                specForm.ShowDialog();
            }
        }
    }
}