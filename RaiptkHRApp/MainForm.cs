using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace RaiptkHRApp
{
    public partial class MainForm : Form
    {
        private DataTable _dataTable;
        private string _currentFilter = "All";
        private System.Windows.Forms.Timer _notificationTimer;
        private System.Windows.Forms.Timer searchTimer;

        public MainForm()
        {
            InitializeComponent();
            LoadDashboard();
            StartNotificationChecker();
        }

        private void LoadDashboard()
        {
            try
            {
                SyncDocumentStatuses();

                SqlConnection conn = new SqlConnection(DbConfig.ConnectionString);
                string query = @"
                    SELECT 
                        ed.DocumentID as 'ID',
                        e.Surname + ' ' + LEFT(e.Name,1) + '.' + ISNULL(LEFT(e.Patronymic,1)+'.','') as 'Сотрудник',
                        ISNULL(dt.TypeName, 'Нет документов') as 'Тип документа',
                        ISNULL(ed.DocNumber, '-') as 'Номер',
                        CASE WHEN ed.IssueDate IS NULL THEN '-' 
                             ELSE FORMAT(ed.IssueDate, 'dd.MM.yyyy') END as 'Дата выдачи',
                        CASE WHEN ed.ExpiryDate IS NULL THEN 'Нет данных' 
                             ELSE FORMAT(ed.ExpiryDate, 'dd.MM.yyyy') END as 'Срок действия',
                        ISNULL(ed.Status, 'Отсутствует') as 'Статус',
                        d.DepartmentName as 'Отдел',
                        e.EmployeeID
                    FROM Employees e
                    JOIN Departments d ON e.DepartmentID = d.DepartmentID
                    LEFT JOIN EmployeeDocuments ed ON e.EmployeeID = ed.EmployeeID
                    LEFT JOIN DocumentTypes dt ON ed.DocumentTypeID = dt.DocumentTypeID";

                if (_currentFilter == "Expiring")
                    query += " WHERE ed.Status = 'Expiring'";
                else if (_currentFilter == "Expired")
                    query += " WHERE ed.Status = 'Expired' OR (ed.Status IS NULL AND ed.ExpiryDate < GETDATE())";
                else if (_currentFilter == "Active")
                    query += " WHERE ed.Status = 'Active' OR ed.ExpiryDate IS NULL";

                query += " ORDER BY e.Surname, e.Name, ed.ExpiryDate";

                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                _dataTable = new DataTable();
                adapter.Fill(_dataTable);

                dataGridViewDocuments.DataSource = null;
                dataGridViewDocuments.DataSource = _dataTable;
                dataGridViewDocuments.Columns["ID"].Width = 50;
                dataGridViewDocuments.Columns["Сотрудник"].Width = 150;
                dataGridViewDocuments.Columns["Тип документа"].Width = 150;

                FormatDataGridView();
                dataGridViewDocuments.ClearSelection();
                UpdateStatusLabel();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных:\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SyncDocumentStatuses()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(DbConfig.ConnectionString))
                {
                    conn.Open();
                    SqlCommand cmdExpired = new SqlCommand(@"
                        UPDATE EmployeeDocuments SET Status = 'Expired' 
                        WHERE ExpiryDate < GETDATE() AND Status != 'Expired'", conn);
                    cmdExpired.ExecuteNonQuery();

                    SqlCommand cmdExpiring = new SqlCommand(@"
                        UPDATE EmployeeDocuments SET Status = 'Expiring' 
                        WHERE ExpiryDate IS NOT NULL 
                        AND ExpiryDate BETWEEN GETDATE() AND DATEADD(day, 30, GETDATE())
                        AND Status != 'Expiring' AND Status != 'Expired'", conn);
                    cmdExpiring.ExecuteNonQuery();

                    SqlCommand cmdActive = new SqlCommand(@"
                        UPDATE EmployeeDocuments SET Status = 'Active' 
                        WHERE (ExpiryDate IS NULL OR ExpiryDate > DATEADD(day, 30, GETDATE()))
                        AND Status != 'Active'", conn);
                    cmdActive.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Sync error: " + ex.Message);
            }
        }

        private void FormatDataGridView()
        {
            if (dataGridViewDocuments.DataSource == null || dataGridViewDocuments.Rows.Count == 0) return;

            dataGridViewDocuments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewDocuments.RowHeadersVisible = false;
            dataGridViewDocuments.AllowUserToAddRows = false;
            dataGridViewDocuments.ReadOnly = true;
            dataGridViewDocuments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            foreach (DataGridViewRow row in dataGridViewDocuments.Rows)
            {
                if (row.IsNewRow) continue;
                row.DefaultCellStyle.BackColor = Color.White;
                row.DefaultCellStyle.ForeColor = Color.Black;
                row.DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
                row.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 215);
                row.DefaultCellStyle.SelectionForeColor = Color.White;

                if (row.Cells["Статус"]?.Value != null)
                {
                    string status = row.Cells["Статус"].Value.ToString().Trim();
                    if (status == "Expired")
                    {
                        row.DefaultCellStyle.BackColor = Color.FromArgb(255, 200, 200);
                        row.DefaultCellStyle.ForeColor = Color.DarkRed;
                        row.DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                        row.DefaultCellStyle.SelectionBackColor = Color.FromArgb(200, 0, 0);
                    }
                    else if (status == "Expiring")
                    {
                        row.DefaultCellStyle.BackColor = Color.FromArgb(255, 255, 200);
                        row.DefaultCellStyle.ForeColor = Color.DarkOrange;
                        row.DefaultCellStyle.SelectionBackColor = Color.FromArgb(200, 150, 0);
                    }
                }
            }
        }

        private void UpdateStatusLabel()
        {
            if (_dataTable != null)
            {
                lblStatus.Text = "Всего: " + _dataTable.Rows.Count + " записей | Фильтр: " + _currentFilter +
                                " | Пользователь: " + (Program.CurrentUser?.FullName ?? "");
            }
        }

        private void StartNotificationChecker()
        {
            _notificationTimer = new System.Windows.Forms.Timer();
            _notificationTimer.Interval = 300000;
            _notificationTimer.Tick += NotificationTimer_Tick;
            _notificationTimer.Start();
            CheckNotifications();
        }

        private void NotificationTimer_Tick(object sender, EventArgs e) => CheckNotifications();

        private void CheckNotifications()
        {
            try
            {
                SqlConnection conn = new SqlConnection(DbConfig.ConnectionString);
                conn.Open();
                SqlCommand cmdExpired = new SqlCommand("SELECT COUNT(*) FROM EmployeeDocuments WHERE ExpiryDate < GETDATE() AND Status = 'Expired'", conn);
                SqlCommand cmdExpiring = new SqlCommand("SELECT COUNT(*) FROM EmployeeDocuments WHERE ExpiryDate IS NOT NULL AND ExpiryDate BETWEEN GETDATE() AND DATEADD(day, 30, GETDATE()) AND Status IN ('Active', 'Expiring')", conn);
                int expired = (int)cmdExpired.ExecuteScalar();
                int expiring = (int)cmdExpiring.ExecuteScalar();
                conn.Close();
                if (expired > 0) ShowToast("🔴 " + expired + " документов просрочено!", Color.FromArgb(200, 0, 0), 5000);
                if (expiring > 0) ShowToast("🟡 " + expiring + " документов истекает в ближайшие 30 дней", Color.FromArgb(200, 150, 0), 5000);
            }
            catch { }
        }

        private void ShowToast(string message, Color color, int durationMs)
        {
            if (panelNotifications == null || panelNotifications.IsDisposed) return;
            Panel toast = new Panel();
            toast.Size = new Size(350, 80);
            toast.Margin = new Padding(5);
            toast.BackColor = color;
            toast.Cursor = Cursors.Hand;
            Label lbl = new Label();
            lbl.Text = message;
            lbl.ForeColor = Color.White;
            lbl.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lbl.Dock = DockStyle.Fill;
            lbl.TextAlign = ContentAlignment.MiddleLeft;
            lbl.Padding = new Padding(10, 0, 10, 0);
            toast.Controls.Add(lbl);
            panelNotifications.Controls.Add(toast);
            toast.Location = new Point(panelNotifications.Width - toast.Width - 10, panelNotifications.Height - toast.Height - (panelNotifications.Controls.Count * 90));
            toast.Visible = true;
            System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
            timer.Interval = durationMs;
            timer.Tick += (s, e) => {
                timer.Stop();
                if (panelNotifications.Controls.Contains(toast))
                {
                    panelNotifications.Controls.Remove(toast);
                    toast.Dispose();
                }
            };
            timer.Start();
        }

        #region Обработчики меню

        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Выйти из системы?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Program.CurrentUser = null;
                Application.Exit();
            }
        }

        private void всеДокументыToolStripMenuItem_Click(object sender, EventArgs e) { _currentFilter = "All"; LoadDashboard(); }
        private void истекающиеToolStripMenuItem_Click(object sender, EventArgs e) { _currentFilter = "Expiring"; LoadDashboard(); }
        private void просроченныеToolStripMenuItem_Click(object sender, EventArgs e) { _currentFilter = "Expired"; LoadDashboard(); }
        private void активныеToolStripMenuItem_Click(object sender, EventArgs e) { _currentFilter = "Active"; LoadDashboard(); }

        private void добавитьСотрудникаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EmployeeForm empForm = new EmployeeForm();
            if (empForm.ShowDialog() == DialogResult.OK) { LoadDashboard(); ShowToast("✅ Сотрудник добавлен", Color.FromArgb(0, 150, 0), 2000); }
        }

        private void сотрудникиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var refForm = new ReferenceForm("Employees", "Сотрудники"))
            {
                refForm.ShowDialog();
            }
        }

        private void типыДокументовToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var refForm = new ReferenceForm("DocumentTypes", "Типы документов"))
            {
                refForm.ShowDialog();
            }
        }

        private void обновитьToolStripMenuItem_Click(object sender, EventArgs e) { LoadDashboard(); ShowToast("🔄 Данные обновлены", Color.FromArgb(0, 120, 215), 2000); }

        #endregion

        // =================================================================
        // 🔍 ПОИСК (исправлено: добавлен метод BtnClearSearch_Click)
        // =================================================================
        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            searchTimer?.Stop();
            searchTimer = new System.Windows.Forms.Timer { Interval = 300 };
            searchTimer.Tick += (s, evt) => {
                searchTimer.Stop();
                ApplySearchFilter(txtSearch.Text.Trim());
            };
            searchTimer.Start();
        }

        private void TxtSearch_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                ApplySearchFilter(txtSearch.Text.Trim());
                dataGridViewDocuments.Focus();
            }
            else if (e.KeyCode == Keys.Escape)
            {
                txtSearch.Clear();
                ApplySearchFilter("");
            }
        }

        // ✅ НОВЫЙ МЕТОД: очистка поиска по кнопке ✖
        private void BtnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            ApplySearchFilter("");
            txtSearch.Focus();
        }

        private void ApplySearchFilter(string searchTerm)
        {
            if (_dataTable == null) return;

            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                dataGridViewDocuments.DataSource = _dataTable;
                FormatDataGridView();
                UpdateStatusLabel();
                return;
            }

            // Нормализуем поисковый запрос: убираем пробелы и дефисы, приводим к нижнему регистру
            string normalizedSearch = searchTerm.Replace(" ", "").Replace("-", "").ToLower();

            // Создаём копию структуры таблицы для результатов
            DataTable filteredTable = _dataTable.Clone();

            // Фильтруем вручную (DataView.RowFilter не поддерживает REPLACE)
            foreach (DataRow row in _dataTable.Rows)
            {
                string employee = row["Сотрудник"]?.ToString()?.ToLower() ?? "";
                string docNumber = row["Номер"]?.ToString()?.ToLower().Replace(" ", "").Replace("-", "") ?? "";

                // Ищем по имени сотрудника ИЛИ по нормализованному номеру документа
                if (employee.Contains(normalizedSearch) || docNumber.Contains(normalizedSearch))
                {
                    filteredTable.ImportRow(row);
                }
            }

            dataGridViewDocuments.DataSource = filteredTable;
            FormatDataGridView();
            lblStatus.Text = $"Найдено: {filteredTable.Rows.Count} из {_dataTable.Rows.Count} | Поиск: \"{searchTerm}\"";
        }

        // =================================================================
        // ✅ ДВОЙНОЙ КЛИК
        // =================================================================
        private void DataGridViewDocuments_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            try
            {
                var cell = dataGridViewDocuments.Rows[e.RowIndex].Cells["EmployeeID"];
                if (cell.Value != null && int.TryParse(cell.Value.ToString(), out int employeeId))
                {
                    using (var empForm = new EmployeeForm(employeeId))
                    {
                        empForm.ShowDialog();
                        LoadDashboard();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка:\n" + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        // Выделяем строку при клике правой кнопкой мыши
        private void DataGridViewDocuments_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                dataGridViewDocuments.ClearSelection();
                dataGridViewDocuments.Rows[e.RowIndex].Selected = true;
                dataGridViewDocuments.CurrentCell = dataGridViewDocuments.Rows[e.RowIndex].Cells[0];
            }
        }
        // =================================================================
        // 🔁 ЗАМЕНА ДОКУМЕНТА (с записью в историю!)
        // =================================================================
        private void MenuItemReplace_Click(object sender, EventArgs e)
        {
            if (dataGridViewDocuments.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите документ для замены", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dataGridViewDocuments.SelectedRows[0];
            int docId = Convert.ToInt32(row.Cells["ID"].Value);
            string oldDocNumber = row.Cells["Номер"].Value?.ToString();
            string employeeName = row.Cells["Сотрудник"].Value?.ToString();
            string docType = row.Cells["Тип документа"].Value?.ToString();

            using (var replaceForm = new Form())
            {
                replaceForm.Text = $"Замена документа \"{docType}\"";
                replaceForm.Size = new Size(500, 450);
                replaceForm.MinimumSize = new Size(450, 400);
                replaceForm.FormBorderStyle = FormBorderStyle.Sizable;
                replaceForm.StartPosition = FormStartPosition.CenterParent;

                // Метка с информацией
                var lblInfo = new Label();
                lblInfo.Text = $"Сотрудник: {employeeName}\nСтарый номер: {oldDocNumber}";
                lblInfo.Location = new Point(20, 20);
                lblInfo.Size = new Size(420, 50);
                replaceForm.Controls.Add(lblInfo);

                // Поле для нового номера
                var lblNewNumber = new Label();
                lblNewNumber.Text = "Новый номер документа:";
                lblNewNumber.Location = new Point(20, 80);
                replaceForm.Controls.Add(lblNewNumber);

                var txtNewNumber = new TextBox();
                txtNewNumber.Location = new Point(20, 105);
                txtNewNumber.Size = new Size(420, 30);
                txtNewNumber.Text = oldDocNumber;
                replaceForm.Controls.Add(txtNewNumber);

                // Поле для даты выдачи
                var lblIssueDate = new Label();
                lblIssueDate.Text = "Дата выдачи нового документа:";
                lblIssueDate.Location = new Point(20, 145);
                replaceForm.Controls.Add(lblIssueDate);

                var dtpIssueDate = new DateTimePicker();
                dtpIssueDate.Location = new Point(20, 170);
                dtpIssueDate.Size = new Size(420, 30);
                dtpIssueDate.Format = DateTimePickerFormat.Short;
                dtpIssueDate.Value = DateTime.Today;
                replaceForm.Controls.Add(dtpIssueDate);

                // Поле для срока действия (NEW!)
                var lblExpiryDate = new Label();
                lblExpiryDate.Text = "Срок действия (оставьте пустым для бессрочного):";
                lblExpiryDate.Location = new Point(20, 210);
                replaceForm.Controls.Add(lblExpiryDate);

                var dtpExpiryDate = new DateTimePicker();
                dtpExpiryDate.Location = new Point(20, 235);
                dtpExpiryDate.Size = new Size(420, 30);
                dtpExpiryDate.Format = DateTimePickerFormat.Short;
                dtpExpiryDate.Value = DateTime.Today.AddYears(1);
                dtpExpiryDate.ShowCheckBox = true;  // Галочка для отключения
                dtpExpiryDate.Checked = false;  // По умолчанию не заполнено (бессрочно)
                replaceForm.Controls.Add(dtpExpiryDate);

                // Поле для органа выдачи
                var lblAuthority = new Label();
                lblAuthority.Text = "Орган выдачи:";
                lblAuthority.Location = new Point(20, 275);
                replaceForm.Controls.Add(lblAuthority);

                var txtAuthority = new TextBox();
                txtAuthority.Location = new Point(20, 300);
                txtAuthority.Size = new Size(420, 30);
                txtAuthority.Text = "УФМС / ГИБДД / Поликлиника";
                replaceForm.Controls.Add(txtAuthority);

                // Кнопки
                var btnOk = new Button();
                btnOk.Text = "OK";
                btnOk.Location = new Point(250, 350);
                btnOk.Size = new Size(80, 30);
                btnOk.DialogResult = DialogResult.OK;
                replaceForm.Controls.Add(btnOk);
                replaceForm.AcceptButton = btnOk;

                var btnCancel = new Button();
                btnCancel.Text = "Отмена";
                btnCancel.Location = new Point(350, 350);
                btnCancel.Size = new Size(80, 30);
                btnCancel.DialogResult = DialogResult.Cancel;
                replaceForm.Controls.Add(btnCancel);
                replaceForm.CancelButton = btnCancel;

                if (replaceForm.ShowDialog() == DialogResult.OK)
                {
                    string newDocNumber = txtNewNumber.Text.Trim();
                    DateTime newIssueDate = dtpIssueDate.Value.Date;
                    DateTime? expiryDate = dtpExpiryDate.Checked ? dtpExpiryDate.Value.Date : null;
                    string newAuthority = txtAuthority.Text.Trim();

                    if (string.IsNullOrWhiteSpace(newDocNumber))
                    {
                        MessageBox.Show("Введите номер документа", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    try
                    {
                        using (SqlConnection conn = new SqlConnection(DbConfig.ConnectionString))
                        {
                            conn.Open();
                            SqlTransaction transaction = conn.BeginTransaction();

                            try
                            {
                                // 1. Записываем в историю
                                SqlCommand cmdHistory = new SqlCommand(@"
                            INSERT INTO DocumentHistory 
                            (DocumentID, ChangeDate, OldDocNumber, NewDocNumber, ChangeReason, ChangedBy)
                            VALUES (@docId, GETDATE(), @oldNum, @newNum, @reason, @user)",
                                    conn, transaction);

                                cmdHistory.Parameters.AddWithValue("@docId", docId);
                                cmdHistory.Parameters.AddWithValue("@oldNum", oldDocNumber);
                                cmdHistory.Parameters.AddWithValue("@newNum", newDocNumber);
                                cmdHistory.Parameters.AddWithValue("@reason", $"Замена. Выдан: {newAuthority}");
                                cmdHistory.Parameters.AddWithValue("@user", Program.CurrentUser?.FullName ?? "Unknown");
                                cmdHistory.ExecuteNonQuery();

                                // 2. Обновляем документ
                                SqlCommand cmdUpdate = new SqlCommand(@"
                            UPDATE EmployeeDocuments 
                            SET DocNumber = @newNum, 
                                IssueDate = @issueDate,
                                ExpiryDate = @expiryDate,
                                IssuingAuthority = @authority,
                                Status = CASE 
                                    WHEN @expiryDate IS NULL THEN 'Active'
                                    WHEN @expiryDate < GETDATE() THEN 'Expired'
                                    WHEN @expiryDate BETWEEN GETDATE() AND DATEADD(day, 30, GETDATE()) THEN 'Expiring'
                                    ELSE 'Active'
                                END
                            WHERE DocumentID = @docId",
                                    conn, transaction);

                                cmdUpdate.Parameters.AddWithValue("@newNum", newDocNumber);
                                cmdUpdate.Parameters.AddWithValue("@issueDate", newIssueDate);
                                cmdUpdate.Parameters.AddWithValue("@expiryDate", expiryDate ?? (object)DBNull.Value);
                                cmdUpdate.Parameters.AddWithValue("@authority", newAuthority);
                                cmdUpdate.Parameters.AddWithValue("@docId", docId);
                                cmdUpdate.ExecuteNonQuery();

                                transaction.Commit();

                                string expiryText = expiryDate.HasValue
                                    ? expiryDate.Value.ToString("dd.MM.yyyy")
                                    : "Бессрочно";

                                MessageBox.Show(
                                    $"✅ Документ заменён!\n\n" +
                                    $"Старый номер: {oldDocNumber}\n" +
                                    $"Новый номер: {newDocNumber}\n" +
                                    $"Дата выдачи: {newIssueDate:dd.MM.yyyy}\n" +
                                    $"Срок действия: {expiryText}\n" +
                                    $"Орган выдачи: {newAuthority}",
                                    "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                LoadDashboard();
                            }
                            catch
                            {
                                transaction.Rollback();
                                throw;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при замене документа:\n" + ex.Message, "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // =================================================================
        // 🗑️ УДАЛЕНИЕ ДОКУМЕНТА (исправлено)
        // =================================================================
        private void MenuItemDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewDocuments.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите документ для удаления", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dataGridViewDocuments.SelectedRows[0];

            // ✅ БЕЗОПАСНОЕ ПОЛУЧЕНИЕ ID с проверкой на DBNull
            var cellValue = row.Cells["ID"].Value;
            if (cellValue == null || cellValue == DBNull.Value || !int.TryParse(cellValue.ToString(), out int docId))
            {
                MessageBox.Show("Не удалось определить ID документа", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string docNumber = row.Cells["Номер"].Value?.ToString() ?? "";
            string docType = row.Cells["Тип документа"].Value?.ToString() ?? "";
            string employeeName = row.Cells["Сотрудник"].Value?.ToString() ?? "";

            // Подтверждение удаления
            DialogResult result = MessageBox.Show(
                $"Удалить документ \"{docType}\" №{docNumber} у сотрудника {employeeName}?\n\n" +
                "Это действие нельзя отменить!",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result != DialogResult.Yes) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(DbConfig.ConnectionString))
                {
                    conn.Open();

                    // Удаляем документ
                    SqlCommand cmd = new SqlCommand(
                        "DELETE FROM EmployeeDocuments WHERE DocumentID = @docId", conn);
                    cmd.Parameters.AddWithValue("@docId", docId);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("✅ Документ удалён", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Обновляем таблицу
                LoadDashboard();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при удалении:\n" + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_notificationTimer != null) _notificationTimer.Stop();
            if (panelNotifications != null) panelNotifications.Controls.Clear();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F5) { обновитьToolStripMenuItem_Click(null, EventArgs.Empty); return true; }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}