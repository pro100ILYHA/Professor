using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace CargoTransport
{
    public partial class FormOrders : Form
    {
        private DataTable ordersTable;
        private bool isAdmin = CurrentUser.IsAdmin;

        public FormOrders()
        {
            InitializeComponent();
            LoadOrders();
            ApplyRoleRestrictions();
            ApplyGridDesign();
        }

        private void LoadOrders()
        {
            // ЗАПРОС SELECT с соединением 4 таблиц (Clients, Drivers, Vehicles, CargoTypes)
            string query = @"
                SELECT 
                    o.OrderID,
                    c.LastName + ' ' + c.FirstName AS Клиент,
                    d.LastName + ' ' + d.FirstName AS Водитель,
                    v.PlateNumber AS Транспорт,
                    ct.TypeName AS Тип_груза,
                    o.CargoName AS Груз,
                    o.Weight AS Вес_кг,
                    o.Price AS Цена,
                    FORMAT(o.OrderDate, 'dd.MM.yyyy') AS Дата,
                    o.Status AS Статус
                FROM Orders o
                INNER JOIN Clients c ON o.ClientID = c.ClientID
                INNER JOIN Drivers d ON o.DriverID = d.DriverID
                INNER JOIN Vehicles v ON o.VehicleID = v.VehicleID
                INNER JOIN CargoTypes ct ON o.CargoTypeID = ct.CargoTypeID";

            ordersTable = DatabaseHelper.ExecuteQuery(query);
            dgvOrders.DataSource = ordersTable;
            dgvOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void ApplyRoleRestrictions()
        {
            if (!isAdmin)
            {
                btnAdd.Enabled = false;
                btnEdit.Enabled = false;
                btnDelete.Enabled = false;
                btnAdd.BackColor = Color.LightGray;
                btnEdit.BackColor = Color.LightGray;
                btnDelete.BackColor = Color.LightGray;
            }
        }

        private void ApplyGridDesign()
        {
            // Эффект 1: Чередование цветов строк
            dgvOrders.AlternatingRowsDefaultCellStyle.BackColor = Color.LightYellow;

            // Эффект 2: Цветные заголовки
            dgvOrders.ColumnHeadersDefaultCellStyle.BackColor = Color.DarkBlue;
            dgvOrders.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvOrders.EnableHeadersVisualStyles = false;

            // Эффект 3: Подсветка строк по статусу
            dgvOrders.CellFormatting += (s, e) =>
            {
                if (e.RowIndex >= 0 && dgvOrders.Rows[e.RowIndex].Cells["Статус"].Value != null)
                {
                    string status = dgvOrders.Rows[e.RowIndex].Cells["Статус"].Value.ToString();
                    if (status == "Создан")
                        dgvOrders.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LightSalmon;
                    else if (status == "В пути")
                        dgvOrders.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LightGreen;
                }
            };
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            FormAddOrder form = new FormAddOrder();
            if (form.ShowDialog() == DialogResult.OK)
                LoadOrders();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvOrders.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvOrders.CurrentRow.Cells["OrderID"].Value);
            FormAddOrder form = new FormAddOrder(id);
            if (form.ShowDialog() == DialogResult.OK)
                LoadOrders();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvOrders.CurrentRow == null) return;
            if (MessageBox.Show("Удалить заказ?", "Подтверждение", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            int id = Convert.ToInt32(dgvOrders.CurrentRow.Cells["OrderID"].Value);
            DatabaseHelper.ExecuteNonQuery("DELETE FROM Orders WHERE OrderID = @id", new SqlParameter("@id", id));
            LoadOrders();
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            string status = cmbStatusFilter.SelectedItem?.ToString();
            if (!string.IsNullOrEmpty(status) && status != "Все")
            {
                DataView dv = ordersTable.DefaultView;
                dv.RowFilter = $"Статус = '{status}'";
                dgvOrders.DataSource = dv;
            }
            else
            {
                dgvOrders.DataSource = ordersTable;
            }
        }

        private void InitializeComponent()
        {
            this.dgvOrders = new System.Windows.Forms.DataGridView();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.cmbStatusFilter = new System.Windows.Forms.ComboBox();
            this.btnFilter = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvOrders
            // 
            this.dgvOrders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOrders.Location = new System.Drawing.Point(12, 50);
            this.dgvOrders.Name = "dgvOrders";
            this.dgvOrders.Size = new System.Drawing.Size(1060, 400);
            this.dgvOrders.TabIndex = 0;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(12, 460);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(100, 35);
            this.btnAdd.Text = "Добавить";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(120, 460);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(100, 35);
            this.btnEdit.Text = "Изменить";
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(228, 460);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(100, 35);
            this.btnDelete.Text = "Удалить";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // cmbStatusFilter
            // 
            this.cmbStatusFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatusFilter.Items.AddRange(new object[] { "Все", "Создан", "В пути", "Доставлен" });
            this.cmbStatusFilter.Location = new System.Drawing.Point(80, 15);
            this.cmbStatusFilter.Size = new System.Drawing.Size(120, 24);
            this.cmbStatusFilter.SelectedIndex = 0;
            // 
            // btnFilter
            // 
            this.btnFilter.Location = new System.Drawing.Point(210, 12);
            this.btnFilter.Size = new System.Drawing.Size(80, 30);
            this.btnFilter.Text = "Фильтр";
            this.btnFilter.Click += new System.EventHandler(this.btnFilter_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 18);
            this.label1.Text = "Статус:";
            // 
            // FormOrders
            // 
            this.ClientSize = new System.Drawing.Size(1084, 511);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnFilter);
            this.Controls.Add(this.cmbStatusFilter);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.dgvOrders);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Заказы - Грузоперевозки";
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.DataGridView dgvOrders;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.ComboBox cmbStatusFilter;
        private System.Windows.Forms.Button btnFilter;
        private System.Windows.Forms.Label label1;
    }
}