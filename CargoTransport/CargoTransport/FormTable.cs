using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace CargoTransport
{
    public partial class FormTable : Form
    {
        private string tableName;
        private string idColumn;
        private DataTable dataTable;
        private bool isAdmin = CurrentUser.IsAdmin;

        public FormTable(string tableName, string idColumn)
        {
            InitializeComponent();
            this.tableName = tableName;
            this.idColumn = idColumn;
            this.Text = tableName;
            LoadData();
            ApplyRoleRestrictions();
            ApplyGridDesign();
        }

        private void LoadData()
        {
            dataTable = DatabaseHelper.GetTable(tableName);
            dgvData.DataSource = dataTable;
            dgvData.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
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
            // Чередование цветов строк
            dgvData.AlternatingRowsDefaultCellStyle.BackColor = Color.LightCyan;
            // Цвет заголовков
            dgvData.ColumnHeadersDefaultCellStyle.BackColor = Color.Navy;
            dgvData.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvData.EnableHeadersVisualStyles = false;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            FormAddEdit form = new FormAddEdit(tableName, idColumn);
            if (form.ShowDialog() == DialogResult.OK)
                LoadData();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvData.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvData.CurrentRow.Cells[idColumn].Value);
            FormAddEdit form = new FormAddEdit(tableName, idColumn, id);
            if (form.ShowDialog() == DialogResult.OK)
                LoadData();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvData.CurrentRow == null) return;
            if (MessageBox.Show("Удалить запись?", "Подтверждение", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            int id = Convert.ToInt32(dgvData.CurrentRow.Cells[idColumn].Value);
            DatabaseHelper.ExecuteNonQuery($"DELETE FROM {tableName} WHERE {idColumn} = @id",
                new SqlParameter("@id", id));
            LoadData();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (dataTable != null)
            {
                DataView dv = dataTable.DefaultView;
                dv.RowFilter = $"{dataTable.Columns[1].ColumnName} LIKE '%{txtSearch.Text}%'";
                dgvData.DataSource = dv;
            }
        }

        private void InitializeComponent()
        {
            this.dgvData = new System.Windows.Forms.DataGridView();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvData)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvData
            // 
            this.dgvData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvData.Location = new System.Drawing.Point(12, 50);
            this.dgvData.Name = "dgvData";
            this.dgvData.RowHeadersWidth = 51;
            this.dgvData.Size = new System.Drawing.Size(860, 400);
            this.dgvData.TabIndex = 0;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(12, 460);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(100, 35);
            this.btnAdd.TabIndex = 1;
            this.btnAdd.Text = "Добавить";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(130, 460);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(100, 35);
            this.btnEdit.TabIndex = 2;
            this.btnEdit.Text = "Изменить";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(248, 460);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(100, 35);
            this.btnDelete.TabIndex = 3;
            this.btnDelete.Text = "Удалить";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(70, 15);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(200, 22);
            this.txtSearch.TabIndex = 4;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(52, 16);
            this.label1.TabIndex = 5;
            this.label1.Text = "Поиск:";
            // 
            // FormTable
            // 
            this.ClientSize = new System.Drawing.Size(884, 511);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.dgvData);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Таблица";
            ((System.ComponentModel.ISupportInitialize)(this.dgvData)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.DataGridView dgvData;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label label1;
    }
}