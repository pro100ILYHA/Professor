using System;
using System.Windows.Forms;

namespace CargoTransport
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
            CheckRole();
            lblUser.Text = $"{CurrentUser.Login} ({CurrentUser.Role})";
        }

        private void CheckRole()
        {
            if (!CurrentUser.IsAdmin)
            {
                btnUsers.Enabled = false;
                btnUsers.BackColor = System.Drawing.Color.LightGray;
            }
        }

        private void btnClients_Click(object sender, EventArgs e)
        {
            new FormTable("Clients", "ClientID").ShowDialog();
        }

        private void btnDrivers_Click(object sender, EventArgs e)
        {
            new FormTable("Drivers", "DriverID").ShowDialog();
        }

        private void btnVehicles_Click(object sender, EventArgs e)
        {
            new FormTable("Vehicles", "VehicleID").ShowDialog();
        }

        private void btnCargoTypes_Click(object sender, EventArgs e)
        {
            new FormTable("CargoTypes", "CargoTypeID").ShowDialog();
        }

        private void btnOrders_Click(object sender, EventArgs e)
        {
            new FormOrders().ShowDialog();
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            new FormTable("Users", "UserID").ShowDialog();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            new FormReports().ShowDialog();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            CurrentUser.UserID = 0;
            CurrentUser.Login = "";
            CurrentUser.Role = "";

            FormLogin login = new FormLogin();
            login.Show();
            this.Close();
        }

        private void InitializeComponent()
        {
            this.btnClients = new System.Windows.Forms.Button();
            this.btnDrivers = new System.Windows.Forms.Button();
            this.btnVehicles = new System.Windows.Forms.Button();
            this.btnCargoTypes = new System.Windows.Forms.Button();
            this.btnOrders = new System.Windows.Forms.Button();
            this.btnUsers = new System.Windows.Forms.Button();
            this.btnReports = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.lblUser = new System.Windows.Forms.Label();
            this.SuspendLayout();

            // btnClients
            this.btnClients.Location = new System.Drawing.Point(30, 60);
            this.btnClients.Name = "btnClients";
            this.btnClients.Size = new System.Drawing.Size(160, 50);
            this.btnClients.TabIndex = 0;
            this.btnClients.Text = "📋 Клиенты";
            this.btnClients.UseVisualStyleBackColor = true;
            this.btnClients.Click += new System.EventHandler(this.btnClients_Click);

            // btnDrivers
            this.btnDrivers.Location = new System.Drawing.Point(210, 60);
            this.btnDrivers.Name = "btnDrivers";
            this.btnDrivers.Size = new System.Drawing.Size(160, 50);
            this.btnDrivers.TabIndex = 1;
            this.btnDrivers.Text = "🚚 Водители";
            this.btnDrivers.UseVisualStyleBackColor = true;
            this.btnDrivers.Click += new System.EventHandler(this.btnDrivers_Click);

            // btnVehicles
            this.btnVehicles.Location = new System.Drawing.Point(390, 60);
            this.btnVehicles.Name = "btnVehicles";
            this.btnVehicles.Size = new System.Drawing.Size(160, 50);
            this.btnVehicles.TabIndex = 2;
            this.btnVehicles.Text = "🚛 Транспорт";
            this.btnVehicles.UseVisualStyleBackColor = true;
            this.btnVehicles.Click += new System.EventHandler(this.btnVehicles_Click);

            // btnCargoTypes (НОВАЯ КНОПКА)
            this.btnCargoTypes.Location = new System.Drawing.Point(570, 60);
            this.btnCargoTypes.Name = "btnCargoTypes";
            this.btnCargoTypes.Size = new System.Drawing.Size(160, 50);
            this.btnCargoTypes.TabIndex = 3;
            this.btnCargoTypes.Text = "🏷️ Типы грузов";
            this.btnCargoTypes.UseVisualStyleBackColor = true;
            this.btnCargoTypes.Click += new System.EventHandler(this.btnCargoTypes_Click);

            // btnOrders
            this.btnOrders.Location = new System.Drawing.Point(30, 130);
            this.btnOrders.Name = "btnOrders";
            this.btnOrders.Size = new System.Drawing.Size(160, 50);
            this.btnOrders.TabIndex = 4;
            this.btnOrders.Text = "📦 Заказы";
            this.btnOrders.UseVisualStyleBackColor = true;
            this.btnOrders.Click += new System.EventHandler(this.btnOrders_Click);

            // btnUsers
            this.btnUsers.Location = new System.Drawing.Point(210, 130);
            this.btnUsers.Name = "btnUsers";
            this.btnUsers.Size = new System.Drawing.Size(160, 50);
            this.btnUsers.TabIndex = 5;
            this.btnUsers.Text = "👥 Пользователи";
            this.btnUsers.UseVisualStyleBackColor = true;
            this.btnUsers.Click += new System.EventHandler(this.btnUsers_Click);

            // btnReports
            this.btnReports.Location = new System.Drawing.Point(390, 130);
            this.btnReports.Name = "btnReports";
            this.btnReports.Size = new System.Drawing.Size(160, 50);
            this.btnReports.TabIndex = 6;
            this.btnReports.Text = "📊 Отчёты";
            this.btnReports.UseVisualStyleBackColor = true;
            this.btnReports.Click += new System.EventHandler(this.btnReports_Click);

            // btnLogout
            this.btnLogout.Location = new System.Drawing.Point(30, 210);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(120, 40);
            this.btnLogout.TabIndex = 7;
            this.btnLogout.Text = "🚪 Выход";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);

            // lblUser
            this.lblUser.AutoSize = true;
            this.lblUser.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblUser.Location = new System.Drawing.Point(30, 20);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(0, 20);
            this.lblUser.TabIndex = 8;

            // FormMain
            this.ClientSize = new System.Drawing.Size(780, 280);
            this.Controls.Add(this.lblUser);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.btnReports);
            this.Controls.Add(this.btnUsers);
            this.Controls.Add(this.btnOrders);
            this.Controls.Add(this.btnCargoTypes);
            this.Controls.Add(this.btnVehicles);
            this.Controls.Add(this.btnDrivers);
            this.Controls.Add(this.btnClients);
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Грузоперевозки - Главное меню";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Button btnClients;
        private System.Windows.Forms.Button btnDrivers;
        private System.Windows.Forms.Button btnVehicles;
        private System.Windows.Forms.Button btnCargoTypes;
        private System.Windows.Forms.Button btnOrders;
        private System.Windows.Forms.Button btnUsers;
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Label lblUser;
    }
}