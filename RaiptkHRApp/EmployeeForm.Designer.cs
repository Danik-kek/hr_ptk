namespace RaiptkHRApp
{
    partial class EmployeeForm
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
            lblSurname = new Label();
            lblName = new Label();
            lblPatronymic = new Label();
            lblPosition = new Label();
            lblDepartment = new Label();
            lblHireDate = new Label();
            lblBirthDate = new Label();
            lblPhone = new Label();
            lblInn = new Label();
            lblSnils = new Label();
            txtSurname = new TextBox();
            txtName = new TextBox();
            txtPatronymic = new TextBox();
            txtPosition = new TextBox();
            cmbDepartment = new ComboBox();
            dtpHireDate = new DateTimePicker();
            dtpBirthDate = new DateTimePicker();
            txtPhone = new TextBox();
            txtInn = new TextBox();
            txtSnils = new TextBox();
            btnSave = new Button();
            btnCancel = new Button();
            tabControl1 = new TabControl();
            tabPagePersonal = new TabPage();
            tabPageDocuments = new TabPage();
            tabPageScans = new TabPage();
            panel1 = new Panel();
            tabControl1.SuspendLayout();
            tabPagePersonal.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();

            // tabControl1
            tabControl1.Controls.Add(tabPagePersonal);
            tabControl1.Controls.Add(tabPageDocuments);
            tabControl1.Controls.Add(tabPageScans);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            tabControl1.Location = new System.Drawing.Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new System.Drawing.Size(700, 650);
            tabControl1.TabIndex = 0;

            // tabPagePersonal
            tabPagePersonal.Controls.Add(lblSurname);
            tabPagePersonal.Controls.Add(lblName);
            tabPagePersonal.Controls.Add(lblPatronymic);
            tabPagePersonal.Controls.Add(lblPosition);
            tabPagePersonal.Controls.Add(lblDepartment);
            tabPagePersonal.Controls.Add(lblHireDate);
            tabPagePersonal.Controls.Add(lblBirthDate);
            tabPagePersonal.Controls.Add(lblPhone);
            tabPagePersonal.Controls.Add(lblInn);
            tabPagePersonal.Controls.Add(lblSnils);
            tabPagePersonal.Controls.Add(txtSurname);
            tabPagePersonal.Controls.Add(txtName);
            tabPagePersonal.Controls.Add(txtPatronymic);
            tabPagePersonal.Controls.Add(txtPosition);
            tabPagePersonal.Controls.Add(cmbDepartment);
            tabPagePersonal.Controls.Add(dtpHireDate);
            tabPagePersonal.Controls.Add(dtpBirthDate);
            tabPagePersonal.Controls.Add(txtPhone);
            tabPagePersonal.Controls.Add(txtInn);
            tabPagePersonal.Controls.Add(txtSnils);
            tabPagePersonal.Location = new System.Drawing.Point(4, 32);
            tabPagePersonal.Name = "tabPagePersonal";
            tabPagePersonal.Padding = new Padding(10);
            tabPagePersonal.Size = new System.Drawing.Size(692, 614);
            tabPagePersonal.TabIndex = 0;
            tabPagePersonal.Text = "Личные данные";
            tabPagePersonal.UseVisualStyleBackColor = true;

            // tabPageDocuments (заглушка)
            tabPageDocuments.Location = new System.Drawing.Point(4, 32);
            tabPageDocuments.Name = "tabPageDocuments";
            tabPageDocuments.Padding = new Padding(10);
            tabPageDocuments.Size = new System.Drawing.Size(692, 614);
            tabPageDocuments.TabIndex = 1;
            tabPageDocuments.Text = "Документы";
            tabPageDocuments.UseVisualStyleBackColor = true;

            // tabPageScans (заглушка)
            tabPageScans.Location = new System.Drawing.Point(4, 32);
            tabPageScans.Name = "tabPageScans";
            tabPageScans.Padding = new Padding(10);
            tabPageScans.Size = new System.Drawing.Size(692, 614);
            tabPageScans.TabIndex = 2;
            tabPageScans.Text = "Сканы документов";
            tabPageScans.UseVisualStyleBackColor = true;

            // lblSurname
            lblSurname.AutoSize = true;
            lblSurname.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            lblSurname.Location = new System.Drawing.Point(20, 20);
            lblSurname.Name = "lblSurname";
            lblSurname.Size = new System.Drawing.Size(75, 23);
            lblSurname.TabIndex = 0;
            lblSurname.Text = "Фамилия:";

            // lblName
            lblName.AutoSize = true;
            lblName.Location = new System.Drawing.Point(20, 60);
            lblName.Name = "lblName";
            lblName.Size = new System.Drawing.Size(43, 23);
            lblName.TabIndex = 1;
            lblName.Text = "Имя:";

            // lblPatronymic
            lblPatronymic.AutoSize = true;
            lblPatronymic.Location = new System.Drawing.Point(20, 100);
            lblPatronymic.Name = "lblPatronymic";
            lblPatronymic.Size = new System.Drawing.Size(78, 23);
            lblPatronymic.TabIndex = 2;
            lblPatronymic.Text = "Отчество:";

            // lblPosition
            lblPosition.AutoSize = true;
            lblPosition.Location = new System.Drawing.Point(20, 140);
            lblPosition.Name = "lblPosition";
            lblPosition.Size = new System.Drawing.Size(71, 23);
            lblPosition.TabIndex = 3;
            lblPosition.Text = "Должность:";

            // lblDepartment
            lblDepartment.AutoSize = true;
            lblDepartment.Location = new System.Drawing.Point(20, 180);
            lblDepartment.Name = "lblDepartment";
            lblDepartment.Size = new System.Drawing.Size(58, 23);
            lblDepartment.TabIndex = 4;
            lblDepartment.Text = "Отдел:";

            // lblHireDate
            lblHireDate.AutoSize = true;
            lblHireDate.Location = new System.Drawing.Point(20, 220);
            lblHireDate.Name = "lblHireDate";
            lblHireDate.Size = new System.Drawing.Size(104, 23);
            lblHireDate.TabIndex = 5;
            lblHireDate.Text = "Дата приёма:";

            // lblBirthDate
            lblBirthDate.AutoSize = true;
            lblBirthDate.Location = new System.Drawing.Point(20, 260);
            lblBirthDate.Name = "lblBirthDate";
            lblBirthDate.Size = new System.Drawing.Size(116, 23);
            lblBirthDate.TabIndex = 6;
            lblBirthDate.Text = "Дата рождения:";

            // lblPhone
            lblPhone.AutoSize = true;
            lblPhone.Location = new System.Drawing.Point(20, 300);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new System.Drawing.Size(68, 23);
            lblPhone.TabIndex = 7;
            lblPhone.Text = "Телефон:";

            // lblInn
            lblInn.AutoSize = true;
            lblInn.Location = new System.Drawing.Point(20, 340);
            lblInn.Name = "lblInn";
            lblInn.Size = new System.Drawing.Size(45, 23);
            lblInn.TabIndex = 8;
            lblInn.Text = "ИНН:";

            // lblSnils
            lblSnils.AutoSize = true;
            lblSnils.Location = new System.Drawing.Point(20, 380);
            lblSnils.Name = "lblSnils";
            lblSnils.Size = new System.Drawing.Size(61, 23);
            lblSnils.TabIndex = 9;
            lblSnils.Text = "СНИЛС:";

            // txtSurname
            txtSurname.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            txtSurname.Location = new System.Drawing.Point(200, 17);
            txtSurname.Name = "txtSurname";
            txtSurname.Size = new System.Drawing.Size(400, 30);
            txtSurname.TabIndex = 0;

            // txtName
            txtName.Font = new System.Drawing.Font("Segoe UI", 10F);
            txtName.Location = new System.Drawing.Point(200, 57);
            txtName.Name = "txtName";
            txtName.Size = new System.Drawing.Size(400, 30);
            txtName.TabIndex = 1;

            // txtPatronymic
            txtPatronymic.Font = new System.Drawing.Font("Segoe UI", 10F);
            txtPatronymic.Location = new System.Drawing.Point(200, 97);
            txtPatronymic.Name = "txtPatronymic";
            txtPatronymic.Size = new System.Drawing.Size(400, 30);
            txtPatronymic.TabIndex = 2;

            // txtPosition
            txtPosition.Font = new System.Drawing.Font("Segoe UI", 10F);
            txtPosition.Location = new System.Drawing.Point(200, 137);
            txtPosition.Name = "txtPosition";
            txtPosition.Size = new System.Drawing.Size(400, 30);
            txtPosition.TabIndex = 3;

            // cmbDepartment
            cmbDepartment.Font = new System.Drawing.Font("Segoe UI", 10F);
            cmbDepartment.FormattingEnabled = true;
            cmbDepartment.Location = new System.Drawing.Point(200, 177);
            cmbDepartment.Name = "cmbDepartment";
            cmbDepartment.Size = new System.Drawing.Size(400, 31);
            cmbDepartment.TabIndex = 4;

            // dtpHireDate
            dtpHireDate.Font = new System.Drawing.Font("Segoe UI", 10F);
            dtpHireDate.Format = DateTimePickerFormat.Short;
            dtpHireDate.Location = new System.Drawing.Point(200, 217);
            dtpHireDate.Name = "dtpHireDate";
            dtpHireDate.Size = new System.Drawing.Size(200, 30);
            dtpHireDate.TabIndex = 5;

            // dtpBirthDate
            dtpBirthDate.Font = new System.Drawing.Font("Segoe UI", 10F);
            dtpBirthDate.Format = DateTimePickerFormat.Short;
            dtpBirthDate.Location = new System.Drawing.Point(200, 257);
            dtpBirthDate.Name = "dtpBirthDate";
            dtpBirthDate.Size = new System.Drawing.Size(200, 30);
            dtpBirthDate.TabIndex = 6;

            // txtPhone
            txtPhone.Font = new System.Drawing.Font("Segoe UI", 10F);
            txtPhone.Location = new System.Drawing.Point(200, 297);
            txtPhone.Name = "txtPhone";
            txtPhone.PlaceholderText = "+7 (___) ___-__-__";
            txtPhone.Size = new System.Drawing.Size(200, 30);
            txtPhone.TabIndex = 7;

            // txtInn
            txtInn.Font = new System.Drawing.Font("Segoe UI", 10F);
            txtInn.Location = new System.Drawing.Point(200, 337);
            txtInn.Name = "txtInn";
            txtInn.PlaceholderText = "12 цифр";
            txtInn.Size = new System.Drawing.Size(200, 30);
            txtInn.TabIndex = 8;

            // txtSnils
            txtSnils.Font = new System.Drawing.Font("Segoe UI", 10F);
            txtSnils.Location = new System.Drawing.Point(200, 377);
            txtSnils.Name = "txtSnils";
            txtSnils.PlaceholderText = "112-233-445 66";
            txtSnils.Size = new System.Drawing.Size(200, 30);
            txtSnils.TabIndex = 9;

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
            btnCancel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            btnCancel.ForeColor = System.Drawing.Color.White;
            btnCancel.Location = new System.Drawing.Point(540, 15);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new System.Drawing.Size(140, 40);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "❌ Отмена";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;

            // panel1
            panel1.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            panel1.Controls.Add(btnSave);
            panel1.Controls.Add(btnCancel);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new System.Drawing.Point(0, 650);
            panel1.Name = "panel1";
            panel1.Size = new System.Drawing.Size(700, 70);
            panel1.TabIndex = 1;

            // EmployeeForm
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(700, 720);
            Controls.Add(tabControl1);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "EmployeeForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Добавление сотрудника";
            tabControl1.ResumeLayout(false);
            tabPagePersonal.ResumeLayout(false);
            tabPagePersonal.PerformLayout();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label lblSurname;
        private Label lblName;
        private Label lblPatronymic;
        private Label lblPosition;
        private Label lblDepartment;
        private Label lblHireDate;
        private Label lblBirthDate;
        private Label lblPhone;
        private Label lblInn;
        private Label lblSnils;
        private TextBox txtSurname;
        private TextBox txtName;
        private TextBox txtPatronymic;
        private TextBox txtPosition;
        private ComboBox cmbDepartment;
        private DateTimePicker dtpHireDate;
        private DateTimePicker dtpBirthDate;
        private TextBox txtPhone;
        private TextBox txtInn;
        private TextBox txtSnils;
        private Button btnSave;
        private Button btnCancel;
        private TabControl tabControl1;
        private TabPage tabPagePersonal;
        private TabPage tabPageDocuments;
        private TabPage tabPageScans;
        private Panel panel1;
    }
}