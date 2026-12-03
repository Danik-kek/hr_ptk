namespace RaiptkHRApp
{
    partial class DocumentForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblDocType = new Label();
            lblDocNumber = new Label();
            lblIssueDate = new Label();
            lblExpiryDate = new Label();
            lblStatus = new Label();
            cmbDocType = new ComboBox();
            txtDocNumber = new TextBox();
            dtpIssueDate = new DateTimePicker();
            dtpExpiryDate = new DateTimePicker();
            chkNoExpiry = new CheckBox();
            rbActive = new RadioButton();
            rbExpiring = new RadioButton();
            rbExpired = new RadioButton();
            btnSave = new Button();
            btnCancel = new Button();
            panel1 = new Panel();
            groupBox1 = new GroupBox();
            lblScanPath = new Label();
            btnAttachScan = new Button();
            // Новые поля для Органа выдачи
            lblIssuingAuthority = new Label();
            txtIssuingAuthority = new TextBox();

            panel1.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();

            // lblDocType
            lblDocType.AutoSize = true;
            lblDocType.Font = new System.Drawing.Font("Segoe UI", 10F);
            lblDocType.Location = new System.Drawing.Point(20, 20);
            lblDocType.Name = "lblDocType";
            lblDocType.Size = new System.Drawing.Size(130, 23);
            lblDocType.TabIndex = 0;
            lblDocType.Text = "Тип документа:";

            // lblDocNumber
            lblDocNumber.AutoSize = true;
            lblDocNumber.Font = new System.Drawing.Font("Segoe UI", 10F);
            lblDocNumber.Location = new System.Drawing.Point(20, 60);
            lblDocNumber.Name = "lblDocNumber";
            lblDocNumber.Size = new System.Drawing.Size(70, 23);
            lblDocNumber.TabIndex = 1;
            lblDocNumber.Text = "Номер:";

            // lblIssueDate
            lblIssueDate.AutoSize = true;
            lblIssueDate.Font = new System.Drawing.Font("Segoe UI", 10F);
            lblIssueDate.Location = new System.Drawing.Point(20, 100);
            lblIssueDate.Name = "lblIssueDate";
            lblIssueDate.Size = new System.Drawing.Size(110, 23);
            lblIssueDate.TabIndex = 2;
            lblIssueDate.Text = "Дата выдачи:";

            // lblExpiryDate
            lblExpiryDate.AutoSize = true;
            lblExpiryDate.Font = new System.Drawing.Font("Segoe UI", 10F);
            lblExpiryDate.Location = new System.Drawing.Point(20, 140);
            lblExpiryDate.Name = "lblExpiryDate";
            lblExpiryDate.Size = new System.Drawing.Size(135, 23);
            lblExpiryDate.TabIndex = 3;
            lblExpiryDate.Text = "Срок действия:";

            // cmbDocType
            cmbDocType.Font = new System.Drawing.Font("Segoe UI", 10F);
            cmbDocType.FormattingEnabled = true;
            cmbDocType.Location = new System.Drawing.Point(180, 17);
            cmbDocType.Name = "cmbDocType";
            cmbDocType.Size = new System.Drawing.Size(350, 31);
            cmbDocType.TabIndex = 0;

            // txtDocNumber
            txtDocNumber.Font = new System.Drawing.Font("Segoe UI", 10F);
            txtDocNumber.Location = new System.Drawing.Point(180, 57);
            txtDocNumber.Name = "txtDocNumber";
            txtDocNumber.PlaceholderText = "Например: 4510 123456";
            txtDocNumber.Size = new System.Drawing.Size(350, 30);
            txtDocNumber.TabIndex = 1;

            // dtpIssueDate
            dtpIssueDate.Font = new System.Drawing.Font("Segoe UI", 10F);
            dtpIssueDate.Format = DateTimePickerFormat.Short;
            dtpIssueDate.Location = new System.Drawing.Point(180, 97);
            dtpIssueDate.Name = "dtpIssueDate";
            dtpIssueDate.Size = new System.Drawing.Size(150, 30);
            dtpIssueDate.TabIndex = 2;

            // dtpExpiryDate
            dtpExpiryDate.Font = new System.Drawing.Font("Segoe UI", 10F);
            dtpExpiryDate.Format = DateTimePickerFormat.Short;
            dtpExpiryDate.Location = new System.Drawing.Point(180, 137);
            dtpExpiryDate.Name = "dtpExpiryDate";
            dtpExpiryDate.Size = new System.Drawing.Size(150, 30);
            dtpExpiryDate.TabIndex = 3;

            // chkNoExpiry
            chkNoExpiry.AutoSize = true;
            chkNoExpiry.Font = new System.Drawing.Font("Segoe UI", 9F);
            chkNoExpiry.Location = new System.Drawing.Point(340, 142);
            chkNoExpiry.Name = "chkNoExpiry";
            chkNoExpiry.Size = new System.Drawing.Size(190, 24);
            chkNoExpiry.TabIndex = 4;
            chkNoExpiry.Text = "Бессрочный документ";
            chkNoExpiry.UseVisualStyleBackColor = true;
            chkNoExpiry.CheckedChanged += chkNoExpiry_CheckedChanged;

            // lblStatus
            lblStatus.AutoSize = true;
            lblStatus.Font = new System.Drawing.Font("Segoe UI", 10F);
            lblStatus.Location = new System.Drawing.Point(20, 180);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new System.Drawing.Size(65, 23);
            lblStatus.TabIndex = 5;
            lblStatus.Text = "Статус:";

            // =====================================================
            // НОВЫЕ ПОЛЯ: Орган выдачи (вставлены сюда)
            // =====================================================

            // lblIssuingAuthority
            lblIssuingAuthority.AutoSize = true;
            lblIssuingAuthority.Font = new System.Drawing.Font("Segoe UI", 10F);
            lblIssuingAuthority.Location = new System.Drawing.Point(20, 220);
            lblIssuingAuthority.Name = "lblIssuingAuthority";
            lblIssuingAuthority.Size = new System.Drawing.Size(150, 23);
            lblIssuingAuthority.TabIndex = 7;
            lblIssuingAuthority.Text = "Орган выдачи:";

            // txtIssuingAuthority
            txtIssuingAuthority.Font = new System.Drawing.Font("Segoe UI", 10F);
            txtIssuingAuthority.Location = new System.Drawing.Point(180, 217);
            txtIssuingAuthority.Name = "txtIssuingAuthority";
            txtIssuingAuthority.PlaceholderText = "Например: УФМС, ГИБДД";
            txtIssuingAuthority.Size = new System.Drawing.Size(350, 30);
            txtIssuingAuthority.TabIndex = 7;

            // groupBox1 (Радиокнопки статуса) - сдвинул чуть ниже, чтобы не наезжали
            groupBox1.Controls.Add(rbActive);
            groupBox1.Controls.Add(rbExpiring);
            groupBox1.Controls.Add(rbExpired);
            groupBox1.Font = new System.Drawing.Font("Segoe UI", 9F);
            groupBox1.Location = new System.Drawing.Point(180, 175);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new System.Drawing.Size(350, 50);
            groupBox1.TabIndex = 5;
            groupBox1.TabStop = false;

            // rbActive
            rbActive.AutoSize = true;
            rbActive.Checked = true;
            rbActive.Location = new System.Drawing.Point(6, 20);
            rbActive.Name = "rbActive";
            rbActive.Size = new System.Drawing.Size(75, 24);
            rbActive.TabIndex = 0;
            rbActive.TabStop = true;
            rbActive.Text = "Активен";
            rbActive.UseVisualStyleBackColor = true;

            // rbExpiring
            rbExpiring.AutoSize = true;
            rbExpiring.ForeColor = System.Drawing.Color.DarkOrange;
            rbExpiring.Location = new System.Drawing.Point(100, 20);
            rbExpiring.Name = "rbExpiring";
            rbExpiring.Size = new System.Drawing.Size(115, 24);
            rbExpiring.TabIndex = 1;
            rbExpiring.Text = "Истекает скоро";
            rbExpiring.UseVisualStyleBackColor = true;

            // rbExpired
            rbExpired.AutoSize = true;
            rbExpired.ForeColor = System.Drawing.Color.DarkRed;
            rbExpired.Location = new System.Drawing.Point(230, 20);
            rbExpired.Name = "rbExpired";
            rbExpired.Size = new System.Drawing.Size(105, 24);
            rbExpired.TabIndex = 2;
            rbExpired.Text = "Просрочен";
            rbExpired.UseVisualStyleBackColor = true;

            // lblScanPath - сдвинул ниже, под орган выдачи
            lblScanPath.AutoSize = true;
            lblScanPath.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            lblScanPath.ForeColor = System.Drawing.Color.Gray;
            lblScanPath.Location = new System.Drawing.Point(20, 265);
            lblScanPath.Name = "lblScanPath";
            lblScanPath.Size = new System.Drawing.Size(180, 20);
            lblScanPath.TabIndex = 6;
            lblScanPath.Text = "Файл не прикреплён";

            // btnAttachScan - сдвинул ниже
            btnAttachScan.BackColor = System.Drawing.Color.FromArgb(100, 100, 100);
            btnAttachScan.FlatAppearance.BorderSize = 0;
            btnAttachScan.FlatStyle = FlatStyle.Flat;
            btnAttachScan.Font = new System.Drawing.Font("Segoe UI", 9F);
            btnAttachScan.ForeColor = System.Drawing.Color.White;
            btnAttachScan.Location = new System.Drawing.Point(200, 260);
            btnAttachScan.Name = "btnAttachScan";
            btnAttachScan.Size = new System.Drawing.Size(120, 30);
            btnAttachScan.TabIndex = 8;
            btnAttachScan.Text = "📎 Прикрепить";
            btnAttachScan.UseVisualStyleBackColor = false;
            btnAttachScan.Click += btnAttachScan_Click;

            // btnSave
            btnSave.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnSave.ForeColor = System.Drawing.Color.White;
            btnSave.Location = new System.Drawing.Point(380, 15);
            btnSave.Name = "btnSave";
            btnSave.Size = new System.Drawing.Size(140, 40);
            btnSave.TabIndex = 0;
            btnSave.Text = "💾 Сохранить";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;

            // btnCancel
            btnCancel.BackColor = System.Drawing.Color.FromArgb(100, 100, 100);
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new System.Drawing.Font("Segoe UI", 10F);
            btnCancel.ForeColor = System.Drawing.Color.White;
            btnCancel.Location = new System.Drawing.Point(540, 15);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new System.Drawing.Size(140, 40);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "❌ Отмена";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;

            // panel1 - сдвинул панель кнопок вниз (было 300, стало 350)
            panel1.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            panel1.Controls.Add(btnSave);
            panel1.Controls.Add(btnCancel);
            panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            panel1.Location = new System.Drawing.Point(0, 350);
            panel1.Name = "panel1";
            panel1.Size = new System.Drawing.Size(700, 70);
            panel1.TabIndex = 2;

            // DocumentForm - увеличил высоту формы (было 370, стало 420)
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(700, 420);
            Controls.Add(lblDocType);
            Controls.Add(lblDocNumber);
            Controls.Add(lblIssueDate);
            Controls.Add(lblExpiryDate);
            Controls.Add(lblStatus);
            Controls.Add(cmbDocType);
            Controls.Add(txtDocNumber);
            Controls.Add(dtpIssueDate);
            Controls.Add(dtpExpiryDate);
            Controls.Add(chkNoExpiry);
            Controls.Add(groupBox1);
            // Добавляем новые контролы
            Controls.Add(lblIssuingAuthority);
            Controls.Add(txtIssuingAuthority);
            Controls.Add(lblScanPath);
            Controls.Add(btnAttachScan);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "DocumentForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Документ";
            panel1.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        // Поля формы
        private Label lblDocType;
        private Label lblDocNumber;
        private Label lblIssueDate;
        private Label lblExpiryDate;
        private Label lblStatus;
        private ComboBox cmbDocType;
        private TextBox txtDocNumber;
        private DateTimePicker dtpIssueDate;
        private DateTimePicker dtpExpiryDate;
        private CheckBox chkNoExpiry;
        private RadioButton rbActive;
        private RadioButton rbExpiring;
        private RadioButton rbExpired;
        private Button btnSave;
        private Button btnCancel;
        private Panel panel1;
        private GroupBox groupBox1;
        private Label lblScanPath;
        private Button btnAttachScan;

        // ✅ Новые поля (обязательно добавить!)
        private Label lblIssuingAuthority;
        private TextBox txtIssuingAuthority;
    }
}