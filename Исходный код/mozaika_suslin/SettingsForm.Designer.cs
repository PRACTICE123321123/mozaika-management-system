using System;
using System.Drawing;
using System.Windows.Forms;

namespace mozaika_suslin
{
    partial class SettingsForm
    {
        private System.ComponentModel.IContainer components = null;

        private TabControl tabControl1;
        private TabPage tabPageRoles;
        private TabPage tabPageSystem;
        private DataGridView dataGridViewRoles;
        private Panel panel2;
        private Button btnAddRole;
        private Button btnSaveRoles;
        private GroupBox groupBox1;
        private TextBox textBoxCompanyName;
        private Label label4;
        private TextBox textBoxEmail;
        private Label label5;
        private TextBox textBoxPhone;
        private Label label6;
        private NumericUpDown numericUpDownSessionTimeout;
        private Label label7;
        private CheckBox checkBoxAutoBackup;
        private NumericUpDown numericUpDownBackupInterval;
        private Label label8;
        private Button btnSaveSettings;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SettingsForm));
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPageRoles = new System.Windows.Forms.TabPage();
            this.dataGridViewRoles = new System.Windows.Forms.DataGridView();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnSaveRoles = new System.Windows.Forms.Button();
            this.btnAddRole = new System.Windows.Forms.Button();
            this.tabPageSystem = new System.Windows.Forms.TabPage();
            this.btnSaveSettings = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label4 = new System.Windows.Forms.Label();
            this.textBoxCompanyName = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.textBoxEmail = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.textBoxPhone = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.numericUpDownSessionTimeout = new System.Windows.Forms.NumericUpDown();
            this.checkBoxAutoBackup = new System.Windows.Forms.CheckBox();
            this.label8 = new System.Windows.Forms.Label();
            this.numericUpDownBackupInterval = new System.Windows.Forms.NumericUpDown();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.tabControl1.SuspendLayout();
            this.tabPageRoles.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewRoles)).BeginInit();
            this.panel2.SuspendLayout();
            this.tabPageSystem.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownSessionTimeout)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownBackupInterval)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPageRoles);
            this.tabControl1.Controls.Add(this.tabPageSystem);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(800, 500);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPageRoles
            // 
            this.tabPageRoles.Controls.Add(this.dataGridViewRoles);
            this.tabPageRoles.Controls.Add(this.panel2);
            this.tabPageRoles.Location = new System.Drawing.Point(4, 24);
            this.tabPageRoles.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.tabPageRoles.Name = "tabPageRoles";
            this.tabPageRoles.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.tabPageRoles.Size = new System.Drawing.Size(792, 472);
            this.tabPageRoles.TabIndex = 0;
            this.tabPageRoles.Text = "Управление ролями";
            this.tabPageRoles.UseVisualStyleBackColor = true;
            // 
            // dataGridViewRoles
            // 
            this.dataGridViewRoles.AllowDrop = true;
            this.dataGridViewRoles.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewRoles.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewRoles.GridColor = System.Drawing.Color.Gray;
            this.dataGridViewRoles.Location = new System.Drawing.Point(4, 50);
            this.dataGridViewRoles.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.dataGridViewRoles.Name = "dataGridViewRoles";
            this.dataGridViewRoles.Size = new System.Drawing.Size(784, 419);
            this.dataGridViewRoles.TabIndex = 1;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(171)))), ((int)(((byte)(207)))), ((int)(((byte)(206)))));
            this.panel2.Controls.Add(this.pictureBox1);
            this.panel2.Controls.Add(this.btnSaveRoles);
            this.panel2.Controls.Add(this.btnAddRole);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(4, 3);
            this.panel2.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(784, 47);
            this.panel2.TabIndex = 0;
            // 
            // btnSaveRoles
            // 
            this.btnSaveRoles.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(111)))), ((int)(((byte)(148)))));
            this.btnSaveRoles.Location = new System.Drawing.Point(140, 10);
            this.btnSaveRoles.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnSaveRoles.Name = "btnSaveRoles";
            this.btnSaveRoles.Size = new System.Drawing.Size(120, 30);
            this.btnSaveRoles.TabIndex = 1;
            this.btnSaveRoles.Text = "Сохранить роли";
            this.btnSaveRoles.UseVisualStyleBackColor = false;
            this.btnSaveRoles.Click += new System.EventHandler(this.btnSaveRoles_Click);
            // 
            // btnAddRole
            // 
            this.btnAddRole.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(111)))), ((int)(((byte)(148)))));
            this.btnAddRole.Location = new System.Drawing.Point(10, 10);
            this.btnAddRole.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnAddRole.Name = "btnAddRole";
            this.btnAddRole.Size = new System.Drawing.Size(120, 30);
            this.btnAddRole.TabIndex = 0;
            this.btnAddRole.Text = "Добавить роль";
            this.btnAddRole.UseVisualStyleBackColor = false;
            this.btnAddRole.Click += new System.EventHandler(this.btnAddRole_Click);
            // 
            // tabPageSystem
            // 
            this.tabPageSystem.Controls.Add(this.pictureBox2);
            this.tabPageSystem.Controls.Add(this.btnSaveSettings);
            this.tabPageSystem.Controls.Add(this.groupBox1);
            this.tabPageSystem.Location = new System.Drawing.Point(4, 24);
            this.tabPageSystem.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.tabPageSystem.Name = "tabPageSystem";
            this.tabPageSystem.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.tabPageSystem.Size = new System.Drawing.Size(792, 472);
            this.tabPageSystem.TabIndex = 1;
            this.tabPageSystem.Text = "Системные настройки";
            this.tabPageSystem.UseVisualStyleBackColor = true;
            // 
            // btnSaveSettings
            // 
            this.btnSaveSettings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(111)))), ((int)(((byte)(148)))));
            this.btnSaveSettings.Location = new System.Drawing.Point(126, 336);
            this.btnSaveSettings.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnSaveSettings.Name = "btnSaveSettings";
            this.btnSaveSettings.Size = new System.Drawing.Size(170, 26);
            this.btnSaveSettings.TabIndex = 2;
            this.btnSaveSettings.Text = "Сохранить настройки";
            this.btnSaveSettings.UseVisualStyleBackColor = false;
            this.btnSaveSettings.Click += new System.EventHandler(this.btnSaveSettings_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(171)))), ((int)(((byte)(207)))), ((int)(((byte)(206)))));
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.textBoxCompanyName);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.textBoxEmail);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.textBoxPhone);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.numericUpDownSessionTimeout);
            this.groupBox1.Controls.Add(this.checkBoxAutoBackup);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.numericUpDownBackupInterval);
            this.groupBox1.Location = new System.Drawing.Point(20, 30);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.groupBox1.Size = new System.Drawing.Size(400, 300);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Основные настройки";
            // 
            // label4
            // 
            this.label4.Location = new System.Drawing.Point(20, 30);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(120, 20);
            this.label4.TabIndex = 0;
            this.label4.Text = "Название компании:";
            // 
            // textBoxCompanyName
            // 
            this.textBoxCompanyName.Location = new System.Drawing.Point(150, 30);
            this.textBoxCompanyName.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.textBoxCompanyName.Name = "textBoxCompanyName";
            this.textBoxCompanyName.Size = new System.Drawing.Size(200, 23);
            this.textBoxCompanyName.TabIndex = 1;
            // 
            // label5
            // 
            this.label5.Location = new System.Drawing.Point(20, 70);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(120, 20);
            this.label5.TabIndex = 2;
            this.label5.Text = "Email:";
            // 
            // textBoxEmail
            // 
            this.textBoxEmail.Location = new System.Drawing.Point(150, 70);
            this.textBoxEmail.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.textBoxEmail.Name = "textBoxEmail";
            this.textBoxEmail.Size = new System.Drawing.Size(200, 23);
            this.textBoxEmail.TabIndex = 3;
            // 
            // label6
            // 
            this.label6.Location = new System.Drawing.Point(20, 110);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(120, 20);
            this.label6.TabIndex = 4;
            this.label6.Text = "Телефон:";
            // 
            // textBoxPhone
            // 
            this.textBoxPhone.Location = new System.Drawing.Point(150, 110);
            this.textBoxPhone.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.textBoxPhone.Name = "textBoxPhone";
            this.textBoxPhone.Size = new System.Drawing.Size(200, 23);
            this.textBoxPhone.TabIndex = 5;
            // 
            // label7
            // 
            this.label7.Location = new System.Drawing.Point(20, 150);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(120, 20);
            this.label7.TabIndex = 6;
            this.label7.Text = "Таймаут сессии (мин):";
            // 
            // numericUpDownSessionTimeout
            // 
            this.numericUpDownSessionTimeout.Location = new System.Drawing.Point(150, 150);
            this.numericUpDownSessionTimeout.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.numericUpDownSessionTimeout.Maximum = new decimal(new int[] {
            480,
            0,
            0,
            0});
            this.numericUpDownSessionTimeout.Minimum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numericUpDownSessionTimeout.Name = "numericUpDownSessionTimeout";
            this.numericUpDownSessionTimeout.Size = new System.Drawing.Size(80, 23);
            this.numericUpDownSessionTimeout.TabIndex = 7;
            this.numericUpDownSessionTimeout.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // checkBoxAutoBackup
            // 
            this.checkBoxAutoBackup.Location = new System.Drawing.Point(20, 190);
            this.checkBoxAutoBackup.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.checkBoxAutoBackup.Name = "checkBoxAutoBackup";
            this.checkBoxAutoBackup.Size = new System.Drawing.Size(150, 20);
            this.checkBoxAutoBackup.TabIndex = 8;
            this.checkBoxAutoBackup.Text = "Автоматическое резервное копирование";
            // 
            // label8
            // 
            this.label8.Location = new System.Drawing.Point(20, 220);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(120, 20);
            this.label8.TabIndex = 9;
            this.label8.Text = "Интервал копирования (ч):";
            // 
            // numericUpDownBackupInterval
            // 
            this.numericUpDownBackupInterval.Location = new System.Drawing.Point(150, 220);
            this.numericUpDownBackupInterval.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.numericUpDownBackupInterval.Maximum = new decimal(new int[] {
            168,
            0,
            0,
            0});
            this.numericUpDownBackupInterval.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDownBackupInterval.Name = "numericUpDownBackupInterval";
            this.numericUpDownBackupInterval.Size = new System.Drawing.Size(80, 23);
            this.numericUpDownBackupInterval.TabIndex = 10;
            this.numericUpDownBackupInterval.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // pictureBox1
            // 
            this.pictureBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(736, 6);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(44, 35);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 19;
            this.pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox2.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(744, 3);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(44, 35);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 19;
            this.pictureBox2.TabStop = false;
            // 
            // SettingsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 500);
            this.Controls.Add(this.tabControl1);
            this.Font = new System.Drawing.Font("Comic Sans MS", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "SettingsForm";
            this.Text = "Настройки системы";
            this.tabControl1.ResumeLayout(false);
            this.tabPageRoles.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewRoles)).EndInit();
            this.panel2.ResumeLayout(false);
            this.tabPageSystem.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownSessionTimeout)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownBackupInterval)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);

        }

        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
    }
}