using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace RaiptkHRApp
{
    public partial class ReferenceForm : Form
    {
        private readonly string _tableName;
        private readonly string _title;

        public ReferenceForm(string tableName, string title)
        {
            _tableName = tableName;
            _title = title;
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(DbConfig.ConnectionString))
                {
                    string query = "";

                    if (_tableName == "Employees")
                    {
                        query = @"SELECT EmployeeID as 'ID', 
                                         Surname as 'Фамилия', 
                                         Name as 'Имя', 
                                         Patronymic as 'Отчество',
                                         Position as 'Должность',
                                         Phone as 'Телефон'
                                  FROM Employees ORDER BY Surname";
                    }
                    else if (_tableName == "DocumentTypes")
                    {
                        query = @"SELECT DocumentTypeID as 'ID',
                                         TypeName as 'Название',
                                         DefaultValidityMonths as 'Срок (мес)',
                                         CASE IsMandatory WHEN 1 THEN 'Обязательный' ELSE 'Необязательный' END as 'Тип',
                                         Description as 'Описание'
                                  FROM DocumentTypes ORDER BY TypeName";
                    }

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dataGridView1.DataSource = dt;
                }
                Text = _title;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =================================================================
        // ✅ ВЫДЕЛЕНИЕ СТРОКИ ПРИ ПКМ
        // =================================================================
        private void DataGridView1_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                dataGridView1.ClearSelection();
                dataGridView1.Rows[e.RowIndex].Selected = true;
                dataGridView1.CurrentCell = dataGridView1.Rows[e.RowIndex].Cells[0];
            }
        }

        // =================================================================
        // ✏️ РЕДАКТИРОВАНИЕ (с записью в историю)
        // =================================================================
        private void MenuItemEdit_Click(object sender, EventArgs e)
        {
            if (_tableName != "Employees")
            {
                MessageBox.Show("Редактирование доступно только для справочника сотрудников", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите сотрудника для редактирования", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var cell = dataGridView1.SelectedRows[0].Cells["ID"];
                if (cell.Value != null && int.TryParse(cell.Value.ToString(), out int employeeId))
                {
                    using (var empForm = new EmployeeForm(employeeId))
                    {
                        if (empForm.ShowDialog() == DialogResult.OK)
                        {
                            // ✅ Записываем факт редактирования в историю
                            LogEmployeeEdit(employeeId, "Редактирование профиля сотрудника через справочник");
                            LoadData();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка:\n" + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // =================================================================
        // 🗑️ УДАЛЕНИЕ СОТРУДНИКА (простая версия)
        // =================================================================
        private void MenuItemDelete_Click(object sender, EventArgs e)
        {
            if (_tableName != "Employees")
            {
                MessageBox.Show("Удаление доступно только для справочника сотрудников", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите сотрудника для удаления", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var cell = dataGridView1.SelectedRows[0].Cells["ID"];
                if (cell.Value == null || cell.Value == DBNull.Value || !int.TryParse(cell.Value.ToString(), out int employeeId))
                {
                    MessageBox.Show("Не удалось определить ID сотрудника", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string surname = dataGridView1.SelectedRows[0].Cells["Фамилия"].Value?.ToString() ?? "";
                string name = dataGridView1.SelectedRows[0].Cells["Имя"].Value?.ToString() ?? "";

                DialogResult result = MessageBox.Show(
                    $"Удалить сотрудника \"{surname} {name}\"?\n\n" +
                    "⚠️ Это действие удалит:\n" +
                    "  • Все документы сотрудника\n" +
                    "  • Учётную запись (если есть)\n\n" +
                    "Это действие нельзя отменить!",
                    "Подтверждение удаления",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (result != DialogResult.Yes) return;

                using (SqlConnection conn = new SqlConnection(DbConfig.ConnectionString))
                {
                    conn.Open();
                    SqlTransaction transaction = conn.BeginTransaction();

                    try
                    {
                        // 1. Сначала удаляем документы (чтобы не было конфликта FK)
                        SqlCommand cmdDocs = new SqlCommand(
                            "DELETE FROM EmployeeDocuments WHERE EmployeeID = @empId", conn, transaction);
                        cmdDocs.Parameters.AddWithValue("@empId", employeeId);
                        cmdDocs.ExecuteNonQuery();

                        // 2. Удаляем учётную запись
                        SqlCommand cmdUser = new SqlCommand(
                            "DELETE FROM Users WHERE EmployeeID = @empId", conn, transaction);
                        cmdUser.Parameters.AddWithValue("@empId", employeeId);
                        cmdUser.ExecuteNonQuery();

                        // 3. Удаляем сотрудника
                        SqlCommand cmdEmp = new SqlCommand(
                            "DELETE FROM Employees WHERE EmployeeID = @empId", conn, transaction);
                        cmdEmp.Parameters.AddWithValue("@empId", employeeId);
                        cmdEmp.ExecuteNonQuery();

                        transaction.Commit();

                        MessageBox.Show($"✅ Сотрудник \"{surname} {name}\" удалён", "Успех",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        LoadData();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        throw new Exception("Ошибка при удалении: " + ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при удалении:\n" + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =================================================================
        // 📝 Вспомогательный метод: запись в историю
        // =================================================================
        private void LogEmployeeEdit(int employeeId, string reason)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(DbConfig.ConnectionString))
                {
                    conn.Open();

                    // ✅ Получаем любой документ этого сотрудника
                    SqlCommand cmdGetDoc = new SqlCommand(@"
                SELECT TOP 1 DocumentID 
                FROM EmployeeDocuments 
                WHERE EmployeeID = @empId", conn);
                    cmdGetDoc.Parameters.AddWithValue("@empId", employeeId);

                    object result = cmdGetDoc.ExecuteScalar();

                    // ✅ Если у сотрудника есть документы — логируем
                    if (result != null)
                    {
                        int documentId = Convert.ToInt32(result);

                        SqlCommand cmd = new SqlCommand(@"
                    INSERT INTO DocumentHistory 
                    (DocumentID, ChangeDate, OldDocNumber, NewDocNumber, ChangeReason, ChangedBy)
                    VALUES (
                        @docId, 
                        GETDATE(), 
                        @oldNum, 
                        'РЕДАКТИРОВАНО', 
                        @reason, 
                        @user
                    )", conn);

                        cmd.Parameters.AddWithValue("@docId", DBNull.Value);
                        cmd.Parameters.AddWithValue("@oldNum", $"Сотрудник #{employeeId}");
                        cmd.Parameters.AddWithValue("@reason", reason);
                        cmd.Parameters.AddWithValue("@user", Program.CurrentUser?.Role ?? "Unknown");
                        cmd.ExecuteNonQuery();
                    }
                    // ✅ Если документов нет — просто пропускаем логирование (не критично)
                }
            }
            catch (Exception ex)
            {
                // Тихо игнорируем ошибки логирования — это не критично
                System.Diagnostics.Debug.WriteLine("Ошибка логирования: " + ex.Message);
            }
        }

        // =================================================================
        // ✅ ДВОЙНОЙ КЛИК = ОТКРЫТЬ ПРОФИЛЬ СОТРУДНИКА
        // =================================================================
        private void DataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (_tableName != "Employees") return;
            if (e.RowIndex < 0) return;

            try
            {
                var cell = dataGridView1.Rows[e.RowIndex].Cells["ID"];
                if (cell.Value != null && int.TryParse(cell.Value.ToString(), out int employeeId))
                {
                    using (var empForm = new EmployeeForm(employeeId))
                    {
                        empForm.ShowDialog();
                        LoadData();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка:\n" + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}