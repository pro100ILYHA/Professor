using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CargoTransport
{
    public partial class FormAddOrder : Form
    {
        private int? orderId = null;

        public FormAddOrder(int? orderId = null)
        {
            InitializeComponent();
            this.orderId = orderId;
            LoadComboBoxes();
            if (orderId != null) LoadOrderData();
            this.Text = orderId == null ? "Новый заказ" : "Редактирование заказа";
        }

        private void LoadComboBoxes()
        {
            // Клиенты
            DataTable clients = DatabaseHelper.GetTable("Clients");
            cmbClient.DisplayMember = "LastName";
            cmbClient.ValueMember = "ClientID";
            cmbClient.DataSource = clients;

            // Водители
            DataTable drivers = DatabaseHelper.GetTable("Drivers");
            cmbDriver.DisplayMember = "LastName";
            cmbDriver.ValueMember = "DriverID";
            cmbDriver.DataSource = drivers;

            // Транспорт
            DataTable vehicles = DatabaseHelper.GetTable("Vehicles");
            cmbVehicle.DisplayMember = "PlateNumber";
            cmbVehicle.ValueMember = "VehicleID";
            cmbVehicle.DataSource = vehicles;

            // НОВОЕ: Типы грузов
            DataTable cargoTypes = DatabaseHelper.GetTable("CargoTypes");
            cmbCargoType.DisplayMember = "TypeName";
            cmbCargoType.ValueMember = "CargoTypeID";
            cmbCargoType.DataSource = cargoTypes;

            // Статусы
            cmbStatus.Items.AddRange(new[] { "Создан", "В пути", "Доставлен" });
            cmbStatus.SelectedIndex = 0;
        }

        private void LoadOrderData()
        {
            DataTable dt = DatabaseHelper.ExecuteQuery("SELECT * FROM Orders WHERE OrderID = @id",
                new SqlParameter("@id", orderId));
            if (dt.Rows.Count > 0)
            {
                cmbClient.SelectedValue = dt.Rows[0]["ClientID"];
                cmbDriver.SelectedValue = dt.Rows[0]["DriverID"];
                cmbVehicle.SelectedValue = dt.Rows[0]["VehicleID"];
                cmbCargoType.SelectedValue = dt.Rows[0]["CargoTypeID"];  // НОВОЕ
                txtCargo.Text = dt.Rows[0]["CargoName"].ToString();
                numWeight.Value = Convert.ToDecimal(dt.Rows[0]["Weight"]);
                numPrice.Value = Convert.ToDecimal(dt.Rows[0]["Price"]);
                dtpDate.Value = Convert.ToDateTime(dt.Rows[0]["OrderDate"]);
                cmbStatus.SelectedItem = dt.Rows[0]["Status"].ToString();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (orderId == null)
            {
                try
                {
                    DatabaseHelper.ExecuteNonQuery(
                        "EXEC sp_AddOrderWithTransaction @ClientID, @DriverID, @VehicleID, @CargoTypeID, @CargoName, @Weight, @Price",
                        new SqlParameter("@ClientID", cmbClient.SelectedValue),
                        new SqlParameter("@DriverID", cmbDriver.SelectedValue),
                        new SqlParameter("@VehicleID", cmbVehicle.SelectedValue),
                        new SqlParameter("@CargoTypeID", cmbCargoType.SelectedValue),  // НОВЫЙ
                        new SqlParameter("@CargoName", txtCargo.Text),
                        new SqlParameter("@Weight", numWeight.Value),
                        new SqlParameter("@Price", numPrice.Value));
                    MessageBox.Show("Заказ добавлен");
                    DialogResult = DialogResult.OK;
                    Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message);
                }
            }
            else
            {
                DatabaseHelper.ExecuteNonQuery(
                    "UPDATE Orders SET ClientID=@c, DriverID=@d, VehicleID=@v, CargoTypeID=@ct, CargoName=@cn, Weight=@w, Price=@p, OrderDate=@od, Status=@s WHERE OrderID=@id",
                    new SqlParameter("@c", cmbClient.SelectedValue),
                    new SqlParameter("@d", cmbDriver.SelectedValue),
                    new SqlParameter("@v", cmbVehicle.SelectedValue),
                    new SqlParameter("@ct", cmbCargoType.SelectedValue),  // НОВЫЙ
                    new SqlParameter("@cn", txtCargo.Text),
                    new SqlParameter("@w", numWeight.Value),
                    new SqlParameter("@p", numPrice.Value),
                    new SqlParameter("@od", dtpDate.Value),
                    new SqlParameter("@s", cmbStatus.SelectedItem.ToString()),
                    new SqlParameter("@id", orderId));
                MessageBox.Show("Заказ обновлён");
                DialogResult = DialogResult.OK;
                Close();
            }
        }

        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();  // НОВЫЙ
            this.cmbClient = new System.Windows.Forms.ComboBox();
            this.cmbDriver = new System.Windows.Forms.ComboBox();
            this.cmbVehicle = new System.Windows.Forms.ComboBox();
            this.cmbCargoType = new System.Windows.Forms.ComboBox();  // НОВЫЙ
            this.txtCargo = new System.Windows.Forms.TextBox();
            this.numWeight = new System.Windows.Forms.NumericUpDown();
            this.numPrice = new System.Windows.Forms.NumericUpDown();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numWeight)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPrice)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(20, 20);
            this.label1.Size = new System.Drawing.Size(100, 23);
            this.label1.Text = "Клиент:";
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(20, 55);
            this.label2.Size = new System.Drawing.Size(100, 23);
            this.label2.Text = "Водитель:";
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(20, 90);
            this.label3.Size = new System.Drawing.Size(100, 23);
            this.label3.Text = "Транспорт:";
            // 
            // label4
            // 
            this.label4.Location = new System.Drawing.Point(20, 125);
            this.label4.Size = new System.Drawing.Size(100, 23);
            this.label4.Text = "Тип груза:";
            // 
            // label5
            // 
            this.label5.Location = new System.Drawing.Point(20, 160);
            this.label5.Size = new System.Drawing.Size(100, 23);
            this.label5.Text = "Наименование:";
            // 
            // label6
            // 
            this.label6.Location = new System.Drawing.Point(20, 195);
            this.label6.Size = new System.Drawing.Size(100, 23);
            this.label6.Text = "Вес (кг):";
            // 
            // label7
            // 
            this.label7.Location = new System.Drawing.Point(20, 230);
            this.label7.Size = new System.Drawing.Size(100, 23);
            this.label7.Text = "Цена (руб):";
            // 
            // label8
            // 
            this.label8.Location = new System.Drawing.Point(20, 265);
            this.label8.Size = new System.Drawing.Size(100, 23);
            this.label8.Text = "Статус:";
            // 
            // cmbClient
            // 
            this.cmbClient.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbClient.Location = new System.Drawing.Point(130, 17);
            this.cmbClient.Size = new System.Drawing.Size(200, 24);
            // 
            // cmbDriver
            // 
            this.cmbDriver.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDriver.Location = new System.Drawing.Point(130, 52);
            this.cmbDriver.Size = new System.Drawing.Size(200, 24);
            // 
            // cmbVehicle
            // 
            this.cmbVehicle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVehicle.Location = new System.Drawing.Point(130, 87);
            this.cmbVehicle.Size = new System.Drawing.Size(200, 24);
            // 
            // cmbCargoType
            // 
            this.cmbCargoType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCargoType.Location = new System.Drawing.Point(130, 122);
            this.cmbCargoType.Size = new System.Drawing.Size(200, 24);
            // 
            // txtCargo
            // 
            this.txtCargo.Location = new System.Drawing.Point(130, 157);
            this.txtCargo.Size = new System.Drawing.Size(200, 22);
            // 
            // numWeight
            // 
            this.numWeight.Location = new System.Drawing.Point(130, 192);
            this.numWeight.Maximum = 50000;
            this.numWeight.Size = new System.Drawing.Size(200, 22);
            // 
            // numPrice
            // 
            this.numPrice.Location = new System.Drawing.Point(130, 227);
            this.numPrice.Maximum = 1000000;
            this.numPrice.Size = new System.Drawing.Size(200, 22);
            // 
            // dtpDate
            // 
            this.dtpDate.Location = new System.Drawing.Point(130, 262);
            this.dtpDate.Size = new System.Drawing.Size(200, 22);
            // 
            // cmbStatus
            // 
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.Location = new System.Drawing.Point(130, 297);
            this.cmbStatus.Size = new System.Drawing.Size(200, 24);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(130, 345);
            this.btnSave.Size = new System.Drawing.Size(90, 35);
            this.btnSave.Text = "Сохранить";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(240, 345);
            this.btnCancel.Size = new System.Drawing.Size(90, 35);
            this.btnCancel.Text = "Отмена";
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            // 
            // FormAddOrder
            // 
            this.ClientSize = new System.Drawing.Size(380, 410);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.cmbStatus);
            this.Controls.Add(this.dtpDate);
            this.Controls.Add(this.numPrice);
            this.Controls.Add(this.numWeight);
            this.Controls.Add(this.txtCargo);
            this.Controls.Add(this.cmbCargoType);
            this.Controls.Add(this.cmbVehicle);
            this.Controls.Add(this.cmbDriver);
            this.Controls.Add(this.cmbClient);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Заказ";
            ((System.ComponentModel.ISupportInitialize)(this.numWeight)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPrice)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.ComboBox cmbClient;
        private System.Windows.Forms.ComboBox cmbDriver;
        private System.Windows.Forms.ComboBox cmbVehicle;
        private System.Windows.Forms.ComboBox cmbCargoType;
        private System.Windows.Forms.TextBox txtCargo;
        private System.Windows.Forms.NumericUpDown numWeight;
        private System.Windows.Forms.NumericUpDown numPrice;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
    }
}