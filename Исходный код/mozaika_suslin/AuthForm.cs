using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Security.Cryptography;
using System.Text;

namespace mozaika_suslin
{
    public partial class AuthForm : Form
    {
        private string connectionString = "Data Source=ADCLG1;Initial Catalog=Mozaika_Suslin;Integrated Security=True;Encrypt=False";

        public AuthForm()
        {
            InitializeComponent();
        }

        // Простая хеш-функция для пароля (в реальном проекте используйте более безопасные методы)
        private string HashPassword(string password)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(password));

                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите email и пароль", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = @"SELECT u.id_пользователя, u.фио, u.роль, u.пароль 
                                   FROM Пользователи u 
                                   WHERE u.электронная_почта = @Email";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Email", email);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string storedPassword = reader.GetString(3);
                                string inputPasswordHash = HashPassword(password);

                                // Сравниваем хеши паролей
                                if (storedPassword == inputPasswordHash || storedPassword == password)
                                {
                                    int userId = reader.GetInt32(0);
                                    string userName = reader.GetString(1);
                                    string userRole = reader.GetString(2);

                                    MainForm mainForm = new MainForm(userId, userName, userRole);
                                    mainForm.Show();
                                    this.Hide();
                                }
                                else
                                {
                                    MessageBox.Show("Неверный пароль", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                            else
                            {
                                MessageBox.Show("Пользователь с таким email не найден", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка авторизации: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void linkLabelTestAccounts_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string testAccounts =
                "Тестовые учетные записи:\n\n" +
                "Администратор:\nadmin1@mail.ru / admin123\n\n" +
                "Менеджер:\nmanager1@mail.ru / manager123\n\n" +
                "Мастер:\nmaster1@mail.ru / master123\n\n" +
                "Партнер:\npartner1@mail.ru / partner123";

            MessageBox.Show(testAccounts, "Тестовые учетные записи", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}