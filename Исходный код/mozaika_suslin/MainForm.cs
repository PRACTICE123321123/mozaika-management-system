using System;
using System.Windows.Forms;

namespace mozaika_suslin
{
    public partial class MainForm : Form
    {
        private int currentUserId;
        private string currentUserName;
        private string currentUserRole;

        public MainForm(int userId, string userName, string userRole)
        {
            InitializeComponent();
            currentUserId = userId;
            currentUserName = userName;
            currentUserRole = userRole;
            InitializeInterface();
        }

        private void InitializeInterface()
        {
            lblUserInfo.Text = $"{currentUserName} ({currentUserRole})";
            ConfigureMenuByRole();
        }

        private void ConfigureMenuByRole()
        {
            // Администратор - все пункты доступны
            if (currentUserRole != "Администратор")
            {
                if (currentUserRole == "Менеджер")
                {
                    // Менеджеру недоступны некоторые пункты
                    сотрудникиToolStripMenuItem.Visible = false;
                    настройкиToolStripMenuItem.Visible = false;
                }
                else if (currentUserRole == "Мастер производства")
                {
                    // Мастеру доступны ограниченные функции
                    партнерыToolStripMenuItem.Visible = false;
                    заявкиToolStripMenuItem.Visible = false;
                    отчетыToolStripMenuItem.Visible = false;
                    настройкиToolStripMenuItem.Visible = false;
                }
            }
        }

        private void партнерыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenForm(new PartnersForm());
        }

        private void заявкиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenForm(new OrdersForm(currentUserId));
        }

        private void продукцияToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenForm(new ProductsForm());
        }

        private void материалыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenForm(new MaterialsForm());
        }

        private void сотрудникиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenForm(new EmployeesForm());
        }

        private void отчетыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenForm(new ReportsForm());
        }

        private void настройкиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenForm(new SettingsForm());
        }

        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void OpenForm(Form form)
        {
            form.MdiParent = this;
            form.WindowState = FormWindowState.Maximized;
            form.Show();
        }

        private void управлениеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            pictureBox1.Visible = false;
        }
    }
}