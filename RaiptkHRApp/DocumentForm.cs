using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace RaiptkHRApp
{
    public partial class DocumentForm : Form
    {
        private readonly int _employeeId;
        private readonly int _documentId; // 0 = новый документ
        private bool _isEditMode;

        public DocumentForm(int employeeId, int documentId = 0)
        {
            _employeeId = employeeId;
            _documentId = documentId;
            _isEditMode = (documentId > 0);
            InitializeComponent();
            LoadDocumentTypes();

            if (_isEditMode)
            {
                LoadDocumentData();
                Text = "Редактирование документа";
                btnSave.Text = "💾 Сохранить изменения";
            }
            else
            {
                Text = "Добавление документа";
                dtpIssueDate.Value = DateTime.Today;
            }
        }

        private void LoadDocumentTypes()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(DbConfig.ConnectionString))
                {
                    string query = "SELECT DocumentTypeID, TypeName FROM DocumentTypes ORDER BY TypeName";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    cmbDocType.DisplayMember = "TypeName";
                    cmbDocType.ValueMember = "DocumentTypeID";
                    cmbDocType.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки типов документов: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDocumentData()
        {
            if (_documentId == 0) return;
            try
            {
                using (SqlConnection conn = new SqlConnection(DbConfig.ConnectionString))
                {
                    string query = "SELECT DocumentTypeID, DocNumber, IssueDate, ExpiryDate, Status, ScanPath FROM EmployeeDocuments WHERE DocumentID = @id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", _documentId);
                    conn.Open();

                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        if (reader["DocumentTypeID"] != DBNull.Value)
                            cmbDocType.SelectedValue = reader["DocumentTypeID"];

                        txtDocNumber.Text = reader["DocNumber"].ToString();

                        if (reader["IssueDate"] != DBNull.Value)
                            dtpIssueDate.Value = (DateTime)reader["IssueDate"];

                        if (reader["ExpiryDate"] != DBNull.Value && reader["ExpiryDate"] != DBNull.Value)
                        {
                            dtpExpiryDate.Value = (DateTime)reader["ExpiryDate"];
                            chkNoExpiry.Checked = false;
                        }
                        else
                        {
                            chkNoExpiry.Checked = true;
                            dtpExpiryDate.Enabled = false;
                        }

                        // Статус
                        if (reader["Status"] != DBNull.Value)
                        {
                            string status = reader["Status"].ToString();
                            if (status == "Active") rbActive.Checked = true;
                            else if (status == "Expiring") rbExpiring.Checked = true;
                            else if (status == "Expired") rbExpired.Checked = true;
                        }

                        // Путь к скану
                        if (reader["ScanPath"] != DBNull.Value && !string.IsNullOrEmpty(reader["ScanPath"].ToString()))
                        {
                            lblScanPath.Text = "📎 Файл прикреплён: " + System.IO.Path.GetFileName(reader["ScanPath"].ToString());
                            lblScanPath.ForeColor = Color.Green;
                        }
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Валидация
            if (cmbDocType.SelectedValue == null)
            {
                MessageBox.Show("Выберите тип документа!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtDocNumber.Text))
            {
                MessageBox.Show("Введите номер документа!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDocNumber.Focus();
                return;
            }
            // Валидация органа выдачи (так как в БД поле NOT NULL)
            if (string.IsNullOrWhiteSpace(txtIssuingAuthority.Text))
            {
                MessageBox.Show("Введите орган выдачи документа!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtIssuingAuthority.Focus();
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(DbConfig.ConnectionString))
                {
                    conn.Open();
                    SqlCommand cmd;

                    if (!_isEditMode)
                    {
                        // ✅ INSERT: Добавляем поле IssuingAuthority
                        cmd = new SqlCommand(@"
                    INSERT INTO EmployeeDocuments 
                    (EmployeeID, DocumentTypeID, DocNumber, IssueDate, ExpiryDate, Status, ScanPath, IssuingAuthority)
                    OUTPUT INSERTED.DocumentID
                    VALUES (@empId, @docTypeId, @docNum, @issueDate, @expiryDate, @status, @scanPath, @issuingAuth)", conn);

                        cmd.Parameters.AddWithValue("@empId", _employeeId);
                    }
                    else
                    {
                        // ✅ UPDATE: Добавляем поле IssuingAuthority
                        cmd = new SqlCommand(@"
                    UPDATE EmployeeDocuments SET 
                        DocumentTypeID = @docTypeId,
                        DocNumber = @docNum,
                        IssueDate = @issueDate,
                        ExpiryDate = @expiryDate,
                        Status = @status,
                        IssuingAuthority = @issuingAuth
                    WHERE DocumentID = @docId", conn);

                        cmd.Parameters.AddWithValue("@docId", _documentId);
                    }

                    cmd.Parameters.AddWithValue("@docTypeId", cmbDocType.SelectedValue);
                    cmd.Parameters.AddWithValue("@docNum", txtDocNumber.Text.Trim());
                    cmd.Parameters.AddWithValue("@issueDate", dtpIssueDate.Value);

                    // Обработка бессрочных документов
                    if (chkNoExpiry.Checked)
                        cmd.Parameters.AddWithValue("@expiryDate", (object)DBNull.Value);
                    else
                        cmd.Parameters.AddWithValue("@expiryDate", dtpExpiryDate.Value);

                    // Статус
                    string status = "Active";
                    if (rbExpiring.Checked) status = "Expiring";
                    else if (rbExpired.Checked) status = "Expired";
                    cmd.Parameters.AddWithValue("@status", status);

                    // Путь к скану
                    cmd.Parameters.AddWithValue("@scanPath", (object)DBNull.Value);

                    // ✅ Орган выдачи
                    cmd.Parameters.AddWithValue("@issuingAuth", txtIssuingAuthority.Text.Trim());

                    if (!_isEditMode)
                    {
                        int newId = (int)cmd.ExecuteScalar();
                        MessageBox.Show("✅ Документ добавлен!\nID: " + newId, "Успех",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("✅ Данные обновлены!", "Успех",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Ошибка сохранения:\n" + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void chkNoExpiry_CheckedChanged(object sender, EventArgs e)
        {
            dtpExpiryDate.Enabled = !chkNoExpiry.Checked;
            if (chkNoExpiry.Checked)
                dtpExpiryDate.Value = DateTime.Today.AddYears(10); // Просто дефолт, не сохраняется
        }

        private void btnAttachScan_Click(object sender, EventArgs e)
        {
            // Заглушка: в реальной версии здесь OpenFileDialog и загрузка файла
            MessageBox.Show("Функция загрузки сканов будет активирована после сохранения документа в базе.",
                "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}