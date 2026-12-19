using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CargoTransport
{
    public partial class FormAddEdit : Form
    {
        private string tableName;
        private string idColumn;
        private int? editId = null;
        private DataTable schema;

        public FormAddEdit(string tableName, string idColumn, int? editId = null)
        {
            InitializeComponent();
            this.tableName = tableName;
            this.idColumn = idColumn;
            this.editId = editId;
            this.Text = editId == null ? $"Добавление в {tableName}" : $"Редактирование {tableName}";
            LoadSchema();
            if (editId != null) LoadData();
        }

        private void LoadSchema()
        {
            schema = DatabaseHelper.ExecuteQuery($"SELECT * FROM {tableName} WHERE 1=0");
            int y = 12;
            foreach (DataColumn col in schema.Columns)
            {
                if (col.ColumnName == idColumn) continue;

                Label lbl = new Label();
                lbl.Text = col.ColumnName;
                lbl.Location = new System.Drawing.Point(12, y);
                lbl.Size = new System.Drawing.Size(100, 23);

                TextBox txt = new TextBox();
                txt.Name = "txt_" + col.ColumnName;
                txt.Location = new System.Drawing.Point(120, y);
                txt.Size = new System.Drawing.Size(250, 22);
                txt.Tag = col;

                this.Controls.Add(lbl);
                this.Controls.Add(txt);
                y += 35;
            }

            btnSave.Location = new System.Drawing.Point(120, y + 10);
            btnCancel.Location = new System.Drawing.Point(220, y + 10);
            this.Height = y + 80;
        }

        private void LoadData()
        {
            DataTable dt = DatabaseHelper.ExecuteQuery($"SELECT * FROM {tableName} WHERE {idColumn} = @id",
                new SqlParameter("@id", editId));
            if (dt.Rows.Count > 0)
            {
                foreach (DataColumn col in schema.Columns)
                {
                    if (col.ColumnName == idColumn) continue;
                    TextBox txt = this.Controls.Find("txt_" + col.ColumnName, true)[0] as TextBox;
                    txt.Text = dt.Rows[0][col.ColumnName].ToString();
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (editId == null)
                {
                    // INSERT
                    string columns = "";
                    string values = "";
                    foreach (DataColumn col in schema.Columns)
                    {
                        if (col.ColumnName == idColumn) continue;
                        columns += $"[{col.ColumnName}], ";
                        TextBox txt = this.Controls.Find("txt_" + col.ColumnName, true)[0] as TextBox;
                        values += $"@{col.ColumnName}, ";
                    }
                    columns = columns.TrimEnd(',', ' ');
                    values = values.TrimEnd(',', ' ');

                    string query = $"INSERT INTO {tableName} ({columns}) VALUES ({values})";
                    var parameters = new List<SqlParameter>();
                    foreach (DataColumn col in schema.Columns)
                    {
                        if (col.ColumnName == idColumn) continue;
                        TextBox txt = this.Controls.Find("txt_" + col.ColumnName, true)[0] as TextBox;
                        parameters.Add(new SqlParameter($"@{col.ColumnName}", txt.Text));
                    }
                    DatabaseHelper.ExecuteNonQuery(query, parameters.ToArray());
                }
                else
                {
                    // UPDATE
                    string setClause = "";
                    foreach (DataColumn col in schema.Columns)
                    {
                        if (col.ColumnName == idColumn) continue;
                        TextBox txt = this.Controls.Find("txt_" + col.ColumnName, true)[0] as TextBox;
                        setClause += $"[{col.ColumnName}] = @{col.ColumnName}, ";
                    }
                    setClause = setClause.TrimEnd(',', ' ');

                    string query = $"UPDATE {tableName} SET {setClause} WHERE {idColumn} = @id";
                    var parameters = new List<SqlParameter>();
                    foreach (DataColumn col in schema.Columns)
                    {
                        if (col.ColumnName == idColumn) continue;
                        TextBox txt = this.Controls.Find("txt_" + col.ColumnName, true)[0] as TextBox;
                        parameters.Add(new SqlParameter($"@{col.ColumnName}", txt.Text));
                    }
                    parameters.Add(new SqlParameter("@id", editId));
                    DatabaseHelper.ExecuteNonQuery(query, parameters.ToArray());
                }
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void InitializeComponent()
        {
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnSave
            // 
            this.btnSave.Text = "Сохранить";
            this.btnSave.Size = new System.Drawing.Size(90, 30);
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Text = "Отмена";
            this.btnCancel.Size = new System.Drawing.Size(90, 30);
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // FormAddEdit
            // 
            this.ClientSize = new System.Drawing.Size(400, 300);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}