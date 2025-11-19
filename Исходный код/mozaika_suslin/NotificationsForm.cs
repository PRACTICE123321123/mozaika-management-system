using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace mozaika_suslin
{
    public partial class NotificationsForm : Form
    {
        private string connectionString = "Data Source=ADCLG1;Initial Catalog=Mozaika_Suslin;Integrated Security=True;Encrypt=False";
        private Timer refreshTimer;

        public NotificationsForm()
        {
            InitializeComponent();
            LoadNotifications();
            SetupAutoRefresh();
        }

        private void SetupAutoRefresh()
        {
            refreshTimer = new Timer();
            refreshTimer.Interval = 30000; // 30 секунд
            refreshTimer.Tick += (s, e) => LoadNotifications();
            refreshTimer.Start();
        }

        private void LoadNotifications()
        {
            try
            {
                listViewNotifications.Items.Clear();

                // Уведомления о низких остатках материалов
                LoadLowStockNotifications();

                // Уведомления о заявках, ожидающих обработки
                LoadPendingOrdersNotifications();

                // Уведомления о предоплатах
                LoadPrepaymentNotifications();

                UpdateNotificationCount();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки уведомлений: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadLowStockNotifications()
        {
            string query = @"SELECT наименование, количество_на_складе, минимальный_остаток
                           FROM Материалы 
                           WHERE количество_на_складе < минимальный_остаток";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string materialName = reader.GetString(0);
                            int currentStock = reader.GetInt32(1);
                            int minStock = reader.GetInt32(2);

                            ListViewItem item = new ListViewItem("Низкий остаток");
                            item.SubItems.Add($"Материал '{materialName}': осталось {currentStock}, минимум {minStock}");
                            item.SubItems.Add(DateTime.Now.ToString("dd.MM.yyyy HH:mm"));
                            item.ForeColor = System.Drawing.Color.Red;
                            listViewNotifications.Items.Add(item);
                        }
                    }
                }
            }
        }

        private void LoadPendingOrdersNotifications()
        {
            string query = @"SELECT z.id_заявки, p.наименование_компании, z.дата_создания
                           FROM Заявки z
                           INNER JOIN Партнеры p ON z.id_партнера = p.id_партнера
                           WHERE z.статус = 'Новая' 
                           AND DATEDIFF(HOUR, z.дата_создания, GETDATE()) > 1";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int orderId = reader.GetInt32(0);
                            string partnerName = reader.GetString(1);
                            DateTime createDate = reader.GetDateTime(2);

                            ListViewItem item = new ListViewItem("Новая заявка");
                            item.SubItems.Add($"Заявка #{orderId} от {partnerName} ожидает обработки");
                            item.SubItems.Add(createDate.ToString("dd.MM.yyyy HH:mm"));
                            item.ForeColor = System.Drawing.Color.Blue;
                            listViewNotifications.Items.Add(item);
                        }
                    }
                }
            }
        }

        private void LoadPrepaymentNotifications()
        {
            string query = @"SELECT z.id_заявки, p.наименование_компании, z.дата_создания
                           FROM Заявки z
                           INNER JOIN Партнеры p ON z.id_партнера = p.id_партнера
                           WHERE z.статус = 'Ожидает предоплаты' 
                           AND DATEDIFF(HOUR, z.дата_создания, GETDATE()) > 24";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int orderId = reader.GetInt32(0);
                            string partnerName = reader.GetString(1);
                            DateTime createDate = reader.GetDateTime(2);

                            ListViewItem item = new ListViewItem("Ожидает предоплаты");
                            item.SubItems.Add($"Заявка #{orderId} от {partnerName} ожидает предоплаты более 24 часов");
                            item.SubItems.Add(createDate.ToString("dd.MM.yyyy HH:mm"));
                            item.ForeColor = System.Drawing.Color.Orange;
                            listViewNotifications.Items.Add(item);
                        }
                    }
                }
            }
        }

        private void UpdateNotificationCount()
        {
            int count = listViewNotifications.Items.Count;
            lblNotificationCount.Text = $"Всего уведомлений: {count}";

            if (count > 0)
            {
                lblNotificationCount.ForeColor = System.Drawing.Color.Red;
                lblNotificationCount.Font = new System.Drawing.Font(lblNotificationCount.Font, System.Drawing.FontStyle.Bold);
            }
            else
            {
                lblNotificationCount.ForeColor = System.Drawing.Color.Green;
                lblNotificationCount.Font = new System.Drawing.Font(lblNotificationCount.Font, System.Drawing.FontStyle.Regular);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadNotifications();
        }

        private void btnMarkAsRead_Click(object sender, EventArgs e)
        {
            if (listViewNotifications.SelectedItems.Count > 0)
            {
                foreach (ListViewItem item in listViewNotifications.SelectedItems)
                {
                    listViewNotifications.Items.Remove(item);
                }
                UpdateNotificationCount();
            }
        }

        private void btnClearAll_Click(object sender, EventArgs e)
        {
            if (listViewNotifications.Items.Count > 0)
            {
                if (MessageBox.Show("Очистить все уведомления?", "Подтверждение",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    listViewNotifications.Items.Clear();
                    UpdateNotificationCount();
                }
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            refreshTimer?.Stop();
            base.OnFormClosing(e);
        }

    }
}