using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace RaiptkHRApp
{
    public partial class EmployeeForm : Form
    {
        private int _employeeId;
        private readonly string _scanFolderPath = @"C:\RAIPTK_Docs\Scans\";

        // Поля для вкладки "Документы"
        private DataGridView _gridDocs;
        private Button _btnAddDoc, _btnEditDoc, _btnDeleteDoc;
        private Panel _panelDocButtons;

        // Поля для вкладки "Сканы"
        private ListBox _listScans;
        private Button _btnUploadScan, _btnViewScan, _btnDeleteScan;
        private Label _lblScanInfo;
        private Panel _panelScanButtons;

        public EmployeeForm(int employeeId = 0)
        {
            _employeeId = employeeId;
            InitializeComponent();
            InitializeTabPageDocuments();
            InitializeTabPageScans();
            LoadDepartments();

            if (_employeeId > 0)
            {
                LoadEmployeeData();
                LoadEmployeeDocuments();
                LoadEmployeeScans();
                Text = "Редактирование сотрудника";
            }
            else
            {
                Text = "Добавление сотрудника";
                tabControl1.TabPages.Remove(tabPageDocuments);
                tabControl1.TabPages.Remove(tabPageScans);
            }
        }

        #region Инициализация вкладок

        private void InitializeTabPageDocuments()
        {
            _gridDocs = new DataGridView();
            _gridDocs.Dock = DockStyle.Fill;
            _gridDocs.ReadOnly = true;
            _gridDocs.AllowUserToAddRows = false;
            _gridDocs.AllowUserToDeleteRows = false;
            _gridDocs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _gridDocs.RowHeadersVisible = true;
            _gridDocs.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _gridDocs.BackgroundColor = Color.White;
            _gridDocs.Name = "gridEmployeeDocs";
            _gridDocs.CellDoubleClick += GridDocs_CellDoubleClick;

            _btnAddDoc = CreateButton("➕ Добавить", Color.FromArgb(0, 120, 215), BtnAddDoc_Click);
            _btnEditDoc = CreateButton("✏️ Редактировать", Color.FromArgb(100, 100, 100), BtnEditDoc_Click);
            _btnEditDoc.Enabled = false;
            _btnDeleteDoc = CreateButton("🗑️ Удалить", Color.FromArgb(200, 0, 0), BtnDeleteDoc_Click);
            _btnDeleteDoc.Enabled = false;

            _panelDocButtons = new Panel();
            _panelDocButtons.Dock = DockStyle.Bottom;
            _panelDocButtons.Height = 50;
            _panelDocButtons.Padding = new Padding(10, 10, 10, 5);
            _panelDocButtons.Controls.Add(_btnAddDoc);
            _panelDocButtons.Controls.Add(_btnEditDoc);
            _panelDocButtons.Controls.Add(_btnDeleteDoc);

            _gridDocs.SelectionChanged += GridDocs_SelectionChanged;

            tabPageDocuments.Controls.Clear();
            tabPageDocuments.Controls.Add(_panelDocButtons);
            tabPageDocuments.Controls.Add(_gridDocs);
        }

        private void InitializeTabPageScans()
        {
            _listScans = new ListBox();
            _listScans.Dock = DockStyle.Fill;
            _listScans.Font = new Font("Segoe UI", 10F);
            _listScans.FormattingEnabled = true;
            _listScans.Name = "listScans";
            _listScans.SelectedIndexChanged += ListScans_SelectedIndexChanged;

            _btnUploadScan = CreateButton("📤 Загрузить", Color.FromArgb(0, 120, 215), BtnUploadScan_Click);
            _btnViewScan = CreateButton("👁 Просмотр", Color.FromArgb(100, 100, 100), BtnViewScan_Click);
            _btnViewScan.Enabled = true;
            _btnDeleteScan = CreateButton("🗑️ Удалить", Color.FromArgb(200, 0, 0), BtnDeleteScan_Click);
            _btnDeleteScan.Enabled = true;

            _lblScanInfo = new Label();
            _lblScanInfo.AutoSize = true;
            _lblScanInfo.Font = new Font("Segoe UI", 8F, FontStyle.Italic);
            _lblScanInfo.ForeColor = Color.Gray;
            _lblScanInfo.Dock = DockStyle.Bottom;
            _lblScanInfo.Height = 20;
            _lblScanInfo.Padding = new Padding(0, 5, 0, 0);

            _panelScanButtons = new Panel();
            _panelScanButtons.Dock = DockStyle.Bottom;
            _panelScanButtons.Height = 80;
            _panelScanButtons.Padding = new Padding(10, 10, 10, 5);
            _panelScanButtons.Controls.Add(_btnUploadScan);
            _panelScanButtons.Controls.Add(_btnViewScan);
            _panelScanButtons.Controls.Add(_btnDeleteScan);
            _panelScanButtons.Controls.Add(_lblScanInfo);

            tabPageScans.Controls.Clear();
            tabPageScans.Controls.Add(_listScans);
            tabPageScans.Controls.Add(_panelScanButtons);
        }

        private Button CreateButton(string text, Color backColor, EventHandler click)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Width = 110;
            btn.Height = 35;
            btn.FlatStyle = FlatStyle.Flat;
            btn.BackColor = backColor;
            btn.ForeColor = Color.White;
            btn.Cursor = Cursors.Hand;
            btn.Click += click;
            return btn;
        }

        #endregion

        #region Обработчики событий вкладок

        private void GridDocs_SelectionChanged(object sender, EventArgs e)
        {
            bool hasSel = _gridDocs.SelectedRows.Count > 0;
            _btnEditDoc.Enabled = hasSel;
            _btnDeleteDoc.Enabled = hasSel;
        }

        private void GridDocs_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) BtnEditDoc_Click(null, EventArgs.Empty);
        }

        private void ListScans_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool hasSel = _listScans.SelectedIndex >= 0;
            _btnViewScan.Enabled = hasSel;
            _btnDeleteScan.Enabled = hasSel;
            if (hasSel)
            {
                _lblScanInfo.Text = "📁 " + _scanFolderPath + _listScans.SelectedItem.ToString();
            }
        }

        #endregion

        #region Загрузка данных

        private void LoadDepartments()
        {
            try
            {
                SqlConnection conn = new SqlConnection(DbConfig.ConnectionString);
                SqlDataAdapter adapter = new SqlDataAdapter(
                    "SELECT DepartmentID, DepartmentName FROM Departments WHERE IsActive = 1 ORDER BY DepartmentName", conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                cmbDepartment.DisplayMember = "DepartmentName";
                cmbDepartment.ValueMember = "DepartmentID";
                cmbDepartment.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки отделов: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LoadEmployeeData()
        {
            if (_employeeId == 0) return;
            try
            {
                SqlConnection conn = new SqlConnection(DbConfig.ConnectionString);
                SqlCommand cmd = new SqlCommand(
                    "SELECT Surname, Name, Patronymic, Position, DepartmentID, HireDate, BirthDate, Phone, Inn, Snils FROM Employees WHERE EmployeeID = @id", conn);
                cmd.Parameters.AddWithValue("@id", _employeeId);
                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    txtSurname.Text = reader["Surname"].ToString();
                    txtName.Text = reader["Name"].ToString();
                    txtPatronymic.Text = reader["Patronymic"].ToString();
                    txtPosition.Text = reader["Position"].ToString();
                    cmbDepartment.SelectedValue = reader["DepartmentID"];
                    dtpHireDate.Value = (DateTime)reader["HireDate"];
                    dtpBirthDate.Value = (DateTime)reader["BirthDate"];
                    txtPhone.Text = reader["Phone"].ToString();
                    txtInn.Text = reader["Inn"].ToString();
                    txtSnils.Text = reader["Snils"].ToString();
                }
                reader.Close();
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadEmployeeDocuments()
        {
            if (_employeeId == 0) return;
            try
            {
                SqlConnection conn = new SqlConnection(DbConfig.ConnectionString);
                string query = @"
                    SELECT ed.DocumentID, dt.TypeName as 'Тип документа', ed.DocNumber as 'Номер',
                           FORMAT(ed.IssueDate, 'dd.MM.yyyy') as 'Дата выдачи',
                           CASE WHEN ed.ExpiryDate IS NULL THEN 'Бессрочно' 
                                ELSE FORMAT(ed.ExpiryDate, 'dd.MM.yyyy') END as 'Срок действия',
                           ed.Status as 'Статус', ed.ScanPath
                    FROM EmployeeDocuments ed
                    JOIN DocumentTypes dt ON ed.DocumentTypeID = dt.DocumentTypeID
                    WHERE ed.EmployeeID = @employeeId
                    ORDER BY dt.TypeName, ed.ExpiryDate";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@employeeId", _employeeId);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                _gridDocs.DataSource = dt;
                _gridDocs.Columns["DocumentID"].Visible = false;
                _gridDocs.Columns["ScanPath"].Visible = false;

                foreach (DataGridViewRow row in _gridDocs.Rows)
                {
                    string status = row.Cells["Статус"].Value?.ToString();
                    if (status == "Expired")
                    {
                        row.DefaultCellStyle.BackColor = Color.FromArgb(255, 220, 220);
                        row.DefaultCellStyle.ForeColor = Color.DarkRed;
                        row.DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                    }
                    else if (status == "Expiring")
                    {
                        row.DefaultCellStyle.BackColor = Color.FromArgb(255, 255, 200);
                        row.DefaultCellStyle.ForeColor = Color.DarkOrange;
                    }
                }

                // ✅ ПРОВЕРКА ОБЯЗАТЕЛЬНЫХ ДОКУМЕНТОВ
                LoadRequiredDocuments();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки документов: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LoadEmployeeScans()
        {
            if (_employeeId == 0) return;
            try
            {
                _listScans.Items.Clear();
                _lblScanInfo.Text = "";

                SqlConnection conn = new SqlConnection(DbConfig.ConnectionString);
                SqlCommand cmd = new SqlCommand(
                    "SELECT DISTINCT ScanPath FROM EmployeeDocuments WHERE EmployeeID = @employeeId AND ScanPath IS NOT NULL AND ScanPath != ''", conn);
                cmd.Parameters.AddWithValue("@employeeId", _employeeId);
                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    string path = reader["ScanPath"].ToString();
                    if (!string.IsNullOrEmpty(path) && File.Exists(path))
                        _listScans.Items.Add(Path.GetFileName(path));
                }
                reader.Close();
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки сканов: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        #endregion

        #region Обработчики кнопок — Документы

        private void BtnAddDoc_Click(object sender, EventArgs e)
        {
            using (DocumentForm docForm = new DocumentForm(_employeeId))
            {
                if (docForm.ShowDialog() == DialogResult.OK)
                {
                    LoadEmployeeDocuments();
                    LoadEmployeeScans();
                }
            }
        }

        private void BtnEditDoc_Click(object sender, EventArgs e)
        {
            if (_gridDocs.SelectedRows.Count == 0) return;
            int docId = Convert.ToInt32(_gridDocs.SelectedRows[0].Cells["DocumentID"].Value);
            using (DocumentForm docForm = new DocumentForm(_employeeId, docId))
            {
                if (docForm.ShowDialog() == DialogResult.OK)
                {
                    LoadEmployeeDocuments();
                    LoadEmployeeScans();
                }
            }
        }

        private void BtnDeleteDoc_Click(object sender, EventArgs e)
        {
            if (_gridDocs.SelectedRows.Count == 0) return;
            int docId = Convert.ToInt32(_gridDocs.SelectedRows[0].Cells["DocumentID"].Value);
            string docType = _gridDocs.SelectedRows[0].Cells["Тип документа"].Value.ToString();

            if (MessageBox.Show("Удалить документ \"" + docType + "\"?\n\nЭто действие нельзя отменить!",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                SqlConnection conn = new SqlConnection(DbConfig.ConnectionString);
                SqlCommand cmd = new SqlCommand("DELETE FROM EmployeeDocuments WHERE DocumentID = @id", conn);
                cmd.Parameters.AddWithValue("@id", docId);
                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();

                LoadEmployeeDocuments();
                LoadEmployeeScans();
                MessageBox.Show("Документ удалён", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Обработчики кнопок — Сканы

        private void BtnUploadScan_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "PDF|*.pdf|Images|*.jpg;*.jpeg;*.png;*.tiff|All|*.*";
            dlg.Title = "Выберите файл скана";
            if (dlg.ShowDialog() != DialogResult.OK) return;

            try
            {
                Directory.CreateDirectory(_scanFolderPath);
                string ext = Path.GetExtension(dlg.FileName);
                string newFileName = _employeeId.ToString() + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ext;
                string destPath = Path.Combine(_scanFolderPath, newFileName);

                File.Copy(dlg.FileName, destPath, true);

                SqlConnection conn = new SqlConnection(DbConfig.ConnectionString);
                SqlCommand cmd = new SqlCommand(
                    "UPDATE TOP(1) EmployeeDocuments SET ScanPath = @path WHERE EmployeeID = @empId AND (ScanPath IS NULL OR ScanPath = '')", conn);
                cmd.Parameters.AddWithValue("@path", destPath);
                cmd.Parameters.AddWithValue("@empId", _employeeId);
                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();

                LoadEmployeeScans();
                LoadEmployeeDocuments();
                MessageBox.Show("✅ Скан сохранён", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnViewScan_Click(object sender, EventArgs e)
        {
            if (_listScans.SelectedIndex < 0) return;
            try
            {
                string fullPath = Path.Combine(_scanFolderPath, _listScans.SelectedItem.ToString());
                if (File.Exists(fullPath))
                    Process.Start(new ProcessStartInfo(fullPath) { UseShellExecute = true });
                else
                    MessageBox.Show("Файл не найден!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDeleteScan_Click(object sender, EventArgs e)
        {
            if (_listScans.SelectedIndex < 0 || MessageBox.Show("Удалить скан?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            try
            {
                string fileName = _listScans.SelectedItem.ToString();
                string fullPath = Path.Combine(_scanFolderPath, fileName);
                if (File.Exists(fullPath)) File.Delete(fullPath);

                SqlConnection conn = new SqlConnection(DbConfig.ConnectionString);
                SqlCommand cmd = new SqlCommand(
                    "UPDATE EmployeeDocuments SET ScanPath = NULL WHERE ScanPath LIKE '%' + @name", conn);
                cmd.Parameters.AddWithValue("@name", fileName);
                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();

                LoadEmployeeScans();
                LoadEmployeeDocuments();
                MessageBox.Show("Скан удалён", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Сохранение сотрудника

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            try
            {
                SqlConnection conn = new SqlConnection(DbConfig.ConnectionString);
                SqlCommand cmd;

                if (_employeeId == 0)
                {
                    cmd = new SqlCommand(@"
                        INSERT INTO Employees (Surname, Name, Patronymic, Position, DepartmentID, HireDate, BirthDate, Phone, Inn, Snils)
                        OUTPUT INSERTED.EmployeeID
                        VALUES (@surname, @name, @patronymic, @position, @deptid, @hiredate, @birthdate, @phone, @inn, @snils)", conn);
                }
                else
                {
                    cmd = new SqlCommand(@"
                        UPDATE Employees SET Surname=@surname, Name=@name, Patronymic=@patronymic, 
                        Position=@position, DepartmentID=@deptid, HireDate=@hiredate, BirthDate=@birthdate, 
                        Phone=@phone, Inn=@inn, Snils=@snils WHERE EmployeeID=@id", conn);
                    cmd.Parameters.AddWithValue("@id", _employeeId);
                }

                cmd.Parameters.AddWithValue("@surname", txtSurname.Text.Trim());
                cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                cmd.Parameters.AddWithValue("@patronymic", string.IsNullOrWhiteSpace(txtPatronymic.Text) ? (object)DBNull.Value : txtPatronymic.Text.Trim());
                cmd.Parameters.AddWithValue("@position", txtPosition.Text.Trim());
                cmd.Parameters.AddWithValue("@deptid", cmbDepartment.SelectedValue);
                cmd.Parameters.AddWithValue("@hiredate", dtpHireDate.Value);
                cmd.Parameters.AddWithValue("@birthdate", dtpBirthDate.Value);
                cmd.Parameters.AddWithValue("@phone", string.IsNullOrWhiteSpace(txtPhone.Text) ? (object)DBNull.Value : txtPhone.Text.Trim());
                cmd.Parameters.AddWithValue("@inn", string.IsNullOrWhiteSpace(txtInn.Text) ? (object)DBNull.Value : txtInn.Text.Trim());
                cmd.Parameters.AddWithValue("@snils", string.IsNullOrWhiteSpace(txtSnils.Text) ? (object)DBNull.Value : txtSnils.Text.Trim());

                conn.Open();
                if (_employeeId == 0)
                {
                    _employeeId = (int)cmd.ExecuteScalar();
                }
                cmd.ExecuteNonQuery();
                conn.Close();

                string msg = _employeeId > 0 ? "✅ Сотрудник " + (_employeeId == 0 ? "добавлен" : "обновлён") + "!\nID: " + _employeeId : "✅ Данные обновлены!";
                MessageBox.Show(msg, "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Ошибка сохранения:\n" + ex.Message + "\n\n" + (ex.InnerException?.Message ?? ""),
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtSurname.Text)) { ShowErr("Фамилия обязательна", txtSurname); return false; }
            if (string.IsNullOrWhiteSpace(txtName.Text)) { ShowErr("Имя обязательно", txtName); return false; }
            if (dtpBirthDate.Value >= dtpHireDate.Value) { ShowErr("Дата рождения должна быть раньше даты приёма", dtpBirthDate); return false; }

            int age = DateTime.Today.Year - dtpBirthDate.Value.Year;
            if (dtpBirthDate.Value.Date > DateTime.Today.AddYears(-age)) age--;
            if (age < 14) { ShowErr("Сотрудник должен быть старше 14 лет (сейчас " + age + ")", dtpBirthDate); return false; }

            if (!string.IsNullOrWhiteSpace(txtInn.Text))
            {
                string inn = Regex.Replace(txtInn.Text, @"[^\d]", "");
                if (!Regex.IsMatch(inn, @"^\d{10}$|^\d{12}$")) { ShowErr("ИНН должен содержать 10 или 12 цифр", txtInn); return false; }
            }

            if (!string.IsNullOrWhiteSpace(txtSnils.Text))
            {
                string snils = Regex.Replace(txtSnils.Text, @"[^\d]", "");
                if (!Regex.IsMatch(snils, @"^\d{11}$")) { ShowErr("СНИЛС должен содержать 11 цифр", txtSnils); return false; }
            }

            if (!string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                string phone = Regex.Replace(txtPhone.Text, @"[^\d+]", "");
                if (!phone.StartsWith("+7") || phone.Length != 12) { ShowErr("Телефон в формате +7 (XXX) XXX-XX-XX", txtPhone); return false; }
            }
            return true;
        }

        private void ShowErr(string msg, Control ctrl)
        {
            MessageBox.Show("❌ " + msg + "!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            ctrl.Focus();
        }

        #endregion

        // =================================================================
        // ✅ ПРОВЕРКА ОБЯЗАТЕЛЬНЫХ ДОКУМЕНТОВ (Подсветка недостающих)
        // =================================================================
        private void LoadRequiredDocuments()
        {
            if (_employeeId == 0) return;
            try
            {
                using (SqlConnection conn = new SqlConnection(DbConfig.ConnectionString))
                {
                    string query = @"
                        SELECT dt.TypeName as 'Требуется документ'
                        FROM DocumentTypes dt
                        WHERE dt.IsMandatory = 1 
                        AND dt.DocumentTypeID NOT IN (
                            SELECT DocumentTypeID FROM EmployeeDocuments 
                            WHERE EmployeeID = @employeeId
                        )
                        ORDER BY dt.TypeName";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@employeeId", _employeeId);
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        string missing = string.Join(", ", dt.AsEnumerable().Select(r => r["Требуется документ"].ToString()));
                        ShowMissingDocsWarning("⚠️ Не хватает:\n" + missing);
                    }
                    else
                    {
                        HideMissingDocsWarning();
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Required docs error: " + ex.Message);
            }
        }

        private void ShowMissingDocsWarning(string message)
        {
            var warningPanel = tabPageDocuments.Controls.Find("warningPanel", true).FirstOrDefault() as Panel;

            if (warningPanel == null)
            {
                warningPanel = new Panel
                {
                    Name = "warningPanel",
                    Dock = DockStyle.Top,
                    BackColor = Color.FromArgb(255, 220, 220),
                    Padding = new Padding(10),
                    Cursor = Cursors.Help
                };

                var lbl = new Label
                {
                    Text = message,
                    ForeColor = Color.DarkRed,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleLeft,
                    AutoSize = false
                };

                warningPanel.Controls.Add(lbl);
                tabPageDocuments.Controls.Add(warningPanel);
                warningPanel.BringToFront();
            }
            else
            {
                var lbl = warningPanel.Controls[0] as Label;
                if (lbl != null) lbl.Text = message;
            }
        }

        private void HideMissingDocsWarning()
        {
            var warningPanel = tabPageDocuments.Controls.Find("warningPanel", true).FirstOrDefault();
            if (warningPanel != null)
            {
                tabPageDocuments.Controls.Remove(warningPanel);
                warningPanel.Dispose();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
