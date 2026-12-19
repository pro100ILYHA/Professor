using System;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace CargoTransport
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in bytes)
                    sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string hashedInput = HashPassword(password);
            string query = "SELECT UserID, Login, Role FROM Users WHERE Login = @Login AND PasswordHash = @Password";

            DataTable dt = DatabaseHelper.ExecuteQuery(query,
                new SqlParameter("@Login", login),
                new SqlParameter("@Password", hashedInput));

            if (dt.Rows.Count == 0)
            {
                dt = DatabaseHelper.ExecuteQuery(query,
                    new SqlParameter("@Login", login),
                    new SqlParameter("@Password", password));
            }

            if (dt.Rows.Count == 1)
            {
                CurrentUser.UserID = Convert.ToInt32(dt.Rows[0]["UserID"]);
                CurrentUser.Login = dt.Rows[0]["Login"].ToString();
                CurrentUser.Role = dt.Rows[0]["Role"].ToString();

                MessageBox.Show($"Добро пожаловать, {CurrentUser.Login}!\nРоль: {CurrentUser.Role}");

                FormMain main = new FormMain();
                main.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (password.Length < 4)
            {
                MessageBox.Show("Пароль должен быть не менее 4 символов!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string hashed = HashPassword(password);

            try
            {
                DataTable check = DatabaseHelper.ExecuteQuery("SELECT COUNT(*) FROM Users WHERE Login = @Login",
                    new SqlParameter("@Login", login));

                if (Convert.ToInt32(check.Rows[0][0]) > 0)
                {
                    MessageBox.Show("Пользователь с таким логином уже существует!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Добавляем нового пользователя с ролью 'user'
                string query = "INSERT INTO Users (Login, PasswordHash, Role) VALUES (@Login, @Password, 'user')";
                DatabaseHelper.ExecuteNonQuery(query,
                    new SqlParameter("@Login", login),
                    new SqlParameter("@Password", hashed));

                MessageBox.Show("Регистрация успешна! Теперь вы можете войти.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtLogin.Clear();
                txtPassword.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка регистрации: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InitializeComponent()
        {
            this.txtLogin = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnLogin = new System.Windows.Forms.Button();
            this.btnRegister = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();

            this.txtLogin.Location = new System.Drawing.Point(120, 30);
            this.txtLogin.Size = new System.Drawing.Size(150, 22);

            this.txtPassword.Location = new System.Drawing.Point(120, 65);
            this.txtPassword.Size = new System.Drawing.Size(150, 22);
            this.txtPassword.UseSystemPasswordChar = true;

            this.btnLogin.Location = new System.Drawing.Point(80, 105);
            this.btnLogin.Size = new System.Drawing.Size(90, 30);
            this.btnLogin.Text = "Вход";
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);

            this.btnRegister.Location = new System.Drawing.Point(180, 105);
            this.btnRegister.Size = new System.Drawing.Size(90, 30);
            this.btnRegister.Text = "Регистрация";
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);

            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(40, 33);
            this.label1.Text = "Логин:";

            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(40, 68);
            this.label2.Text = "Пароль:";

            this.ClientSize = new System.Drawing.Size(300, 160);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnRegister);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.txtLogin);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Авторизация - Грузоперевозки";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.TextBox txtLogin;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}