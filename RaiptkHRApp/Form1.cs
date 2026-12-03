using Microsoft.Data.SqlClient;
using System;
using System.Windows.Forms;

namespace RaiptkHRApp
{
    public partial class LoginForm : Form
    {
        private bool _showPassword = false;

        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            lblError.Text = string.Empty;
            btnLogin.Enabled = false;
            btnTogglePassword.Enabled = false;
            Cursor = Cursors.WaitCursor;

            string login = txtLogin.Text?.Trim() ?? string.Empty;
            string password = txtPassword.Text ?? string.Empty;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                ShowError("⚠️ Введите логин и пароль", System.Drawing.Color.Orange);
                ResetControls();
                return;
            }

            try
            {
                UserSession? user = AuthService.Login(login, password);

                if (user != null)
                {
                    // ✅ Успешный вход
                    Program.CurrentUser = user;

                    var mainForm = new MainForm();
                    mainForm.Show();
                    this.Hide();
                }
                else
                {
                    // ❌ Ошибка авторизации
                    ShowError("⛔ Неверный логин или пароль", System.Drawing.Color.Red);

                    // Показываем подробное уведомление
                    MessageBox.Show(
                        this,
                        "❌ Авторизация не удалась!\n\n" +
                        "Проверьте:\n" +
                        "• Логин и пароль чувствительны к регистру\n" +
                        "• Раскладка клавиатуры (RU/EN)\n" +
                        "• Caps Lock\n\n" 
                        //"Тестовые учётные записи:\n" +
                        //"• endadministrator / 4K4nn4!\n" +
                        //"• admin / 123\n" +
                        //"• maria_k / qwerty"
                        ,
                        "Ошибка входа",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    txtPassword.Clear();
                    txtPassword.Focus();
                    txtPassword.SelectAll();
                }
            }
            catch (SqlException ex)
            {
                ShowError("🔌 Ошибка подключения к БД", System.Drawing.Color.DarkRed);

                MessageBox.Show(
                    this,
                    $"Не удалось подключиться к серверу.\n\n" +
                    $"Сервер: {DbConfig.ConnectionString.Split(';')[0].Replace("Data Source=", "")}\n" +
                    $"База: {DbConfig.ConnectionString.Split(';')[1].Replace("Initial Catalog=", "")}\n\n" +
                    $"Ошибка: {ex.Message}",
                    "Ошибка базы данных",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            catch (Exception ex)
            {
                ShowError("❌ Произошла ошибка", System.Drawing.Color.Red);

                MessageBox.Show(
                    this,
                    $"Непредвиденная ошибка:\n{ex.Message}",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                ResetControls();
            }
        }

        private void ShowError(string message, System.Drawing.Color color)
        {
            lblError.Text = message;
            lblError.ForeColor = color;
            lblError.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        }

        private void ResetControls()
        {
            btnLogin.Enabled = true;
            btnTogglePassword.Enabled = true;
            Cursor = Cursors.Default;
        }

        // 🔓 Кнопка "глазик": показать/скрыть пароль
        private void btnTogglePassword_Click(object sender, EventArgs e)
        {
            _showPassword = !_showPassword;
            txtPassword.PasswordChar = _showPassword ? '\0' : '●';
            btnTogglePassword.Text = _showPassword ? "🙈" : "👁";
            btnTogglePassword.ForeColor = _showPassword ?
                System.Drawing.Color.FromArgb(200, 0, 0) :
                System.Drawing.Color.FromArgb(100, 100, 100);
            txtPassword.Focus();
        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnLogin.PerformClick();
            }
        }

        private void txtLogin_TextChanged(object sender, EventArgs e) => lblError.Text = string.Empty;
        private void txtPassword_TextChanged(object sender, EventArgs e) => lblError.Text = string.Empty;

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }
    }
}