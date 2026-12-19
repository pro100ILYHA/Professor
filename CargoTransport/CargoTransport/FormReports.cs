using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CargoTransport
{
    public partial class FormReports : Form
    {
        public FormReports()
        {
            InitializeComponent();
        }

        // ============================================
        // 1. АГРЕГАТНАЯ ФУНКЦИЯ SUM
        // ============================================
        private void btnTotalByClient_Click(object sender, EventArgs e)
        {
            string query = @"
                SELECT 
                    c.LastName + ' ' + c.FirstName AS Клиент,
                    COUNT(o.OrderID) AS Кол_во_заказов,
                    ISNULL(SUM(o.Price), 0) AS Общая_сумма
                FROM Clients c
                LEFT JOIN Orders o ON c.ClientID = o.ClientID
                GROUP BY c.LastName, c.FirstName";

            dgvReport.DataSource = DatabaseHelper.ExecuteQuery(query);
            lblInfo.Text = "📊 SUM(Price) - общая сумма заказов по каждому клиенту";
        }

        // ============================================
        // 2. АГРЕГАТНАЯ ФУНКЦИЯ AVG
        // ============================================
        private void btnAvgWeight_Click(object sender, EventArgs e)
        {
            string query = @"
                SELECT 
                    d.LastName + ' ' + d.FirstName AS Водитель,
                    COUNT(o.OrderID) AS Кол_во_рейсов,
                    ISNULL(AVG(o.Weight), 0) AS Средний_вес_кг
                FROM Drivers d
                LEFT JOIN Orders o ON d.DriverID = o.DriverID
                GROUP BY d.LastName, d.FirstName";

            dgvReport.DataSource = DatabaseHelper.ExecuteQuery(query);
            lblInfo.Text = "📊 AVG(Weight) - средний вес груза по каждому водителю";
        }

        // ============================================
        // 3. ХРАНИМАЯ ПРОЦЕДУРА (sp_GetOrdersByStatus)
        // ============================================
        private void btnActiveOrders_Click(object sender, EventArgs e)
        {
            dgvReport.DataSource = DatabaseHelper.ExecuteQuery("EXEC sp_GetOrdersByStatus 'В пути'");
            lblInfo.Text = "📦 Хранимая процедура: заказы со статусом 'В пути'";
        }

        // ============================================
        // 4. ХРАНИМАЯ ПРОЦЕДУРА С КУРСОРОМ (sp_CalculateDriverBonuses)
        // ============================================
        private void btnDriverBonuses_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery("EXEC sp_CalculateDriverBonuses");
                dgvReport.DataSource = dt;
                lblInfo.Text = "💰 Курсор: бонусы водителям (500 руб. за каждый заказ)";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message + "\n\nСначала создайте процедуру sp_CalculateDriverBonuses в БД");
            }
        }

        // ============================================
        // 5. ТРИГГЕР - ПОКАЗАТЬ ЛОГ ИЗМЕНЕНИЙ
        // ============================================
        private void btnShowTriggerLog_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(@"
                    SELECT 
                        LogID,
                        OrderID,
                        OldStatus,
                        NewStatus,
                        ChangeDate
                    FROM OrdersLog 
                    ORDER BY ChangeDate DESC");

                dgvReport.DataSource = dt;
                lblInfo.Text = "📋 Триггер: лог изменений статусов заказов (автоматически заполняется при UPDATE)";

                if (dt.Rows.Count == 0)
                {
                    lblInfo.Text = "⚠️ Лог пуст. Измените статус любого заказа в форме 'Заказы', чтобы триггер сработал.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message + "\n\nСначала создайте таблицу OrdersLog и триггер trg_OrderStatusLog");
            }
        }

        // ============================================
        // 6. ФУНКЦИЯ (fn_TotalByClient) - сумма по клиенту
        // ============================================
        private void btnFunctionTotal_Click(object sender, EventArgs e)
        {
            string clientId = Microsoft.VisualBasic.Interaction.InputBox(
                "Введите ID клиента:",
                "Функция fn_TotalByClient",
                "1");

            if (!string.IsNullOrEmpty(clientId) && int.TryParse(clientId, out int id))
            {
                try
                {
                    object result = DatabaseHelper.ExecuteScalar(
                        "SELECT dbo.fn_TotalByClient(@ClientID)",
                        new SqlParameter("@ClientID", id));

                    string clientName = DatabaseHelper.ExecuteScalar(
                        "SELECT LastName + ' ' + FirstName FROM Clients WHERE ClientID = @id",
                        new SqlParameter("@id", id))?.ToString() ?? "Неизвестный";

                    MessageBox.Show($"Клиент: {clientName}\n" +
                                    $"Общая сумма заказов: {result} руб.",
                                    "Результат функции fn_TotalByClient");

                    // Также показываем в таблице все заказы клиента
                    DataTable dt = DatabaseHelper.ExecuteQuery(
                        "SELECT * FROM Orders WHERE ClientID = @id",
                        new SqlParameter("@id", id));
                    dgvReport.DataSource = dt;
                    lblInfo.Text = $"📊 Функция fn_TotalByClient({id}) вернула сумму: {result} руб.";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message + "\n\nСначала создайте функцию fn_TotalByClient в БД");
                }
            }
        }

        // ============================================
        // 7. ТРАНЗАКЦИЯ - ТЕСТ (добавление заказа с ценой > 100000)
        // ============================================
        private void btnTestTransaction_Click(object sender, EventArgs e)
        {
            // Проверяем, есть ли данные для теста
            DataTable clients = DatabaseHelper.ExecuteQuery("SELECT TOP 1 ClientID FROM Clients");
            DataTable drivers = DatabaseHelper.ExecuteQuery("SELECT TOP 1 DriverID FROM Drivers");
            DataTable vehicles = DatabaseHelper.ExecuteQuery("SELECT TOP 1 VehicleID FROM Vehicles");
            DataTable cargoTypes = DatabaseHelper.ExecuteQuery("SELECT TOP 1 CargoTypeID FROM CargoTypes");

            if (clients.Rows.Count == 0 || drivers.Rows.Count == 0 || vehicles.Rows.Count == 0 || cargoTypes.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для теста. Добавьте клиента, водителя, транспорт и тип груза.");
                return;
            }

            int clientId = Convert.ToInt32(clients.Rows[0]["ClientID"]);
            int driverId = Convert.ToInt32(drivers.Rows[0]["DriverID"]);
            int vehicleId = Convert.ToInt32(vehicles.Rows[0]["VehicleID"]);
            int cargoTypeId = Convert.ToInt32(cargoTypes.Rows[0]["CargoTypeID"]);

            DialogResult answer = MessageBox.Show(
                "Транзакция: попытка добавить заказ с ценой 150 000 руб.\n" +
                "Правило: цена не может превышать 100 000 руб.\n\n" +
                "Ожидаемый результат: транзакция откатится (ROLLBACK) и заказ НЕ добавится.\n\n" +
                "Продолжить?",
                "Тест транзакции",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer == DialogResult.Yes)
            {
                try
                {
                    DatabaseHelper.ExecuteNonQuery(
                        "EXEC sp_AddOrderWithTransaction @ClientID, @DriverID, @VehicleID, @CargoTypeID, @CargoName, @Weight, @Price",
                        new SqlParameter("@ClientID", clientId),
                        new SqlParameter("@DriverID", driverId),
                        new SqlParameter("@VehicleID", vehicleId),
                        new SqlParameter("@CargoTypeID", cargoTypeId),
                        new SqlParameter("@CargoName", "Тестовый груз"),
                        new SqlParameter("@Weight", 1000),
                        new SqlParameter("@Price", 150000)); // Цена > 100000 - транзакция откатится

                    MessageBox.Show("Заказ добавился! (Это ошибка - транзакция не сработала)");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("✅ Транзакция сработала!\n\n" +
                                    "Ошибка: " + ex.Message + "\n\n" +
                                    "Заказ НЕ добавлен в базу данных (ROLLBACK выполнен).",
                                    "Результат теста транзакции",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);
                }

                // Показываем последние заказы
                DataTable dt = DatabaseHelper.ExecuteQuery("SELECT TOP 5 * FROM Orders ORDER BY OrderID DESC");
                dgvReport.DataSource = dt;
                lblInfo.Text = "💰 Тест транзакции: попытка добавить заказ за 150 000 руб. (должен быть откат)";
            }
        }

        private void InitializeComponent()
        {
            this.dgvReport = new System.Windows.Forms.DataGridView();
            this.btnTotalByClient = new System.Windows.Forms.Button();
            this.btnAvgWeight = new System.Windows.Forms.Button();
            this.btnActiveOrders = new System.Windows.Forms.Button();
            this.btnDriverBonuses = new System.Windows.Forms.Button();
            this.btnShowTriggerLog = new System.Windows.Forms.Button();
            this.btnFunctionTotal = new System.Windows.Forms.Button();
            this.btnTestTransaction = new System.Windows.Forms.Button();
            this.lblInfo = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).BeginInit();
            this.SuspendLayout();

            // dgvReport
            this.dgvReport.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReport.Location = new System.Drawing.Point(12, 80);
            this.dgvReport.Name = "dgvReport";
            this.dgvReport.Size = new System.Drawing.Size(960, 400);
            this.dgvReport.TabIndex = 0;

            // lblInfo
            this.lblInfo.AutoSize = true;
            this.lblInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Italic);
            this.lblInfo.Location = new System.Drawing.Point(12, 55);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(0, 18);
            this.lblInfo.ForeColor = System.Drawing.Color.Blue;

            // btnTotalByClient (SUM)
            this.btnTotalByClient.Location = new System.Drawing.Point(12, 12);
            this.btnTotalByClient.Size = new System.Drawing.Size(155, 35);
            this.btnTotalByClient.Text = "📊 Сумма по клиентам";
            this.btnTotalByClient.UseVisualStyleBackColor = true;
            this.btnTotalByClient.Click += new System.EventHandler(this.btnTotalByClient_Click);

            // btnAvgWeight (AVG)
            this.btnAvgWeight.Location = new System.Drawing.Point(175, 12);
            this.btnAvgWeight.Size = new System.Drawing.Size(155, 35);
            this.btnAvgWeight.Text = "⚖️ Средний вес по водителям";
            this.btnAvgWeight.UseVisualStyleBackColor = true;
            this.btnAvgWeight.Click += new System.EventHandler(this.btnAvgWeight_Click);

            // btnActiveOrders (хранимая процедура)
            this.btnActiveOrders.Location = new System.Drawing.Point(338, 12);
            this.btnActiveOrders.Size = new System.Drawing.Size(155, 35);
            this.btnActiveOrders.Text = "🚚 Активные заказы (В пути)";
            this.btnActiveOrders.UseVisualStyleBackColor = true;
            this.btnActiveOrders.Click += new System.EventHandler(this.btnActiveOrders_Click);

            // btnDriverBonuses (курсор)
            this.btnDriverBonuses.Location = new System.Drawing.Point(501, 12);
            this.btnDriverBonuses.Size = new System.Drawing.Size(155, 35);
            this.btnDriverBonuses.Text = "💰 Бонусы водителей (курсор)";
            this.btnDriverBonuses.UseVisualStyleBackColor = true;
            this.btnDriverBonuses.Click += new System.EventHandler(this.btnDriverBonuses_Click);

            // btnShowTriggerLog (триггер)
            this.btnShowTriggerLog.Location = new System.Drawing.Point(664, 12);
            this.btnShowTriggerLog.Size = new System.Drawing.Size(155, 35);
            this.btnShowTriggerLog.Text = "📋 Лог изменений (триггер)";
            this.btnShowTriggerLog.UseVisualStyleBackColor = true;
            this.btnShowTriggerLog.Click += new System.EventHandler(this.btnShowTriggerLog_Click);

            // btnFunctionTotal (функция)
            this.btnFunctionTotal.Location = new System.Drawing.Point(500, 50);
            this.btnFunctionTotal.Size = new System.Drawing.Size(155, 35);
            this.btnFunctionTotal.Text = "🔢 Сумма по клиенту (функция)";
            this.btnFunctionTotal.UseVisualStyleBackColor = true;
            this.btnFunctionTotal.Click += new System.EventHandler(this.btnFunctionTotal_Click);

            // btnTestTransaction (транзакция)
            this.btnTestTransaction.Location = new System.Drawing.Point(700, 50);
            this.btnTestTransaction.Size = new System.Drawing.Size(155, 35);
            this.btnTestTransaction.Text = "💸 Тест транзакции (цена > 100к)";
            this.btnTestTransaction.UseVisualStyleBackColor = true;
            this.btnTestTransaction.Click += new System.EventHandler(this.btnTestTransaction_Click);

            // FormReports
            this.ClientSize = new System.Drawing.Size(984, 511);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.btnTestTransaction);
            this.Controls.Add(this.btnFunctionTotal);
            this.Controls.Add(this.btnShowTriggerLog);
            this.Controls.Add(this.btnDriverBonuses);
            this.Controls.Add(this.btnActiveOrders);
            this.Controls.Add(this.btnAvgWeight);
            this.Controls.Add(this.btnTotalByClient);
            this.Controls.Add(this.dgvReport);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Отчёты - Грузоперевозки";
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.DataGridView dgvReport;
        private System.Windows.Forms.Button btnTotalByClient;
        private System.Windows.Forms.Button btnAvgWeight;
        private System.Windows.Forms.Button btnActiveOrders;
        private System.Windows.Forms.Button btnDriverBonuses;
        private System.Windows.Forms.Button btnShowTriggerLog;
        private System.Windows.Forms.Button btnFunctionTotal;
        private System.Windows.Forms.Button btnTestTransaction;
        private System.Windows.Forms.Label lblInfo;
    }
}