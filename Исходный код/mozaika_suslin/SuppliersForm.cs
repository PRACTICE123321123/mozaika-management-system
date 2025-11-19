using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace mozaika_suslin
{
    public partial class SuppliersForm : Form
    {
        private string connectionString = "Data Source=ADCLG1;Initial Catalog=Mozaika_Suslin;Integrated Security=True;Encrypt=False";
        private DataTable suppliersTable;
        private SqlDataAdapter dataAdapter;

        public SuppliersForm()
        {
            InitializeComponent();
            LoadSuppliers();
        }

        private void LoadSuppliers()
        {
            try
            {
                string query = "SELECT * FROM Поставщики ORDER BY наименование";
                suppliersTable = new DataTable();
                dataAdapter = new SqlDataAdapter(query, connectionString);
                SqlCommandBuilder commandBuilder = new SqlCommandBuilder(dataAdapter);

                dataAdapter.Fill(suppliersTable);
                dataGridViewSuppliers.DataSource = suppliersTable;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки поставщиков: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                dataAdapter.Update(suppliersTable);
                MessageBox.Show("Изменения сохранены", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}