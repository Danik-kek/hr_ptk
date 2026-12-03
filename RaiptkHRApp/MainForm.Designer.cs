namespace RaiptkHRApp
{
    partial class MainForm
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
            menuStrip1 = new MenuStrip();
            файлToolStripMenuItem = new ToolStripMenuItem();
            добавитьСотрудникаToolStripMenuItem = new ToolStripMenuItem();
            обновитьToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            выходToolStripMenuItem = new ToolStripMenuItem();
            фильтрыToolStripMenuItem = new ToolStripMenuItem();
            всеДокументыToolStripMenuItem = new ToolStripMenuItem();
            активныеToolStripMenuItem = new ToolStripMenuItem();
            истекающиеToolStripMenuItem = new ToolStripMenuItem();
            просроченныеToolStripMenuItem = new ToolStripMenuItem();
            справочникиToolStripMenuItem = new ToolStripMenuItem();
            сотрудникиToolStripMenuItem = new ToolStripMenuItem();
            типыДокументовToolStripMenuItem = new ToolStripMenuItem();
            // Поиск в меню (справа)
            lblSearchMenu = new ToolStripLabel();
            txtSearch = new ToolStripTextBox();
            btnClearSearch = new ToolStripButton();
            dataGridViewDocuments = new DataGridView();
            panelNotifications = new Panel();
            statusStrip1 = new StatusStrip();
            lblStatus = new ToolStripStatusLabel();

            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewDocuments).BeginInit();
            statusStrip1.SuspendLayout();
            SuspendLayout();

            // =================================================================
            // menuStrip1 — синяя полоса меню
            // =================================================================
            menuStrip1.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            menuStrip1.Font = new System.Drawing.Font("Segoe UI", 10F);
            menuStrip1.Items.AddRange(new ToolStripItem[] {
                файлToolStripMenuItem,
                фильтрыToolStripMenuItem,
                справочникиToolStripMenuItem,
                lblSearchMenu,    // ← Метка "🔍 Поиск:"
                txtSearch,        // ← Поле ввода
                btnClearSearch    // ← Кнопка ✖
            });
            menuStrip1.Location = new System.Drawing.Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(5, 0, 0, 0);
            menuStrip1.Size = new System.Drawing.Size(1200, 35);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";

            // =================================================================
            // файлToolStripMenuItem
            // =================================================================
            файлToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
                добавитьСотрудникаToolStripMenuItem,
                обновитьToolStripMenuItem,
                toolStripSeparator1,
                выходToolStripMenuItem
            });
            файлToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            файлToolStripMenuItem.Name = "файлToolStripMenuItem";
            файлToolStripMenuItem.Size = new System.Drawing.Size(59, 35);
            файлToolStripMenuItem.Text = "Файл";

            // добавитьСотрудникаToolStripMenuItem
            добавитьСотрудникаToolStripMenuItem.Name = "добавитьСотрудникаToolStripMenuItem";
            добавитьСотрудникаToolStripMenuItem.Size = new System.Drawing.Size(240, 26);
            добавитьСотрудникаToolStripMenuItem.Text = "Добавить сотрудника";
            добавитьСотрудникаToolStripMenuItem.Click += добавитьСотрудникаToolStripMenuItem_Click;

            // обновитьToolStripMenuItem
            обновитьToolStripMenuItem.Name = "обновитьToolStripMenuItem";
            обновитьToolStripMenuItem.Size = new System.Drawing.Size(240, 26);
            обновитьToolStripMenuItem.Text = "Обновить (F5)";
            обновитьToolStripMenuItem.Click += обновитьToolStripMenuItem_Click;

            // toolStripSeparator1
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new System.Drawing.Size(237, 6);

            // выходToolStripMenuItem
            выходToolStripMenuItem.Name = "выходToolStripMenuItem";
            выходToolStripMenuItem.Size = new System.Drawing.Size(240, 26);
            выходToolStripMenuItem.Text = "Выход";
            выходToolStripMenuItem.Click += выходToolStripMenuItem_Click;

            // =================================================================
            // фильтрыToolStripMenuItem
            // =================================================================
            фильтрыToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
                всеДокументыToolStripMenuItem,
                активныеToolStripMenuItem,
                истекающиеToolStripMenuItem,
                просроченныеToolStripMenuItem
            });
            фильтрыToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            фильтрыToolStripMenuItem.Name = "фильтрыToolStripMenuItem";
            фильтрыToolStripMenuItem.Size = new System.Drawing.Size(78, 35);
            фильтрыToolStripMenuItem.Text = "Фильтры";

            // всеДокументыToolStripMenuItem
            всеДокументыToolStripMenuItem.Name = "всеДокументыToolStripMenuItem";
            всеДокументыToolStripMenuItem.Size = new System.Drawing.Size(210, 26);
            всеДокументыToolStripMenuItem.Text = "Все документы";
            всеДокументыToolStripMenuItem.Click += всеДокументыToolStripMenuItem_Click;

            // активныеToolStripMenuItem
            активныеToolStripMenuItem.Name = "активныеToolStripMenuItem";
            активныеToolStripMenuItem.Size = new System.Drawing.Size(210, 26);
            активныеToolStripMenuItem.Text = "Активные";
            активныеToolStripMenuItem.Click += активныеToolStripMenuItem_Click;

            // истекающиеToolStripMenuItem
            истекающиеToolStripMenuItem.Name = "истекающиеToolStripMenuItem";
            истекающиеToolStripMenuItem.Size = new System.Drawing.Size(210, 26);
            истекающиеToolStripMenuItem.Text = "Истекающие (30 дней)";
            истекающиеToolStripMenuItem.Click += истекающиеToolStripMenuItem_Click;

            // просроченныеToolStripMenuItem
            просроченныеToolStripMenuItem.Name = "просроченныеToolStripMenuItem";
            просроченныеToolStripMenuItem.Size = new System.Drawing.Size(210, 26);
            просроченныеToolStripMenuItem.Text = "Просроченные";
            просроченныеToolStripMenuItem.Click += просроченныеToolStripMenuItem_Click;

            // =================================================================
            // справочникиToolStripMenuItem
            // =================================================================
            справочникиToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
                сотрудникиToolStripMenuItem,
                типыДокументовToolStripMenuItem
            });
            справочникиToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            справочникиToolStripMenuItem.Name = "справочникиToolStripMenuItem";
            справочникиToolStripMenuItem.Size = new System.Drawing.Size(110, 35);
            справочникиToolStripMenuItem.Text = "Справочники";

            // сотрудникиToolStripMenuItem
            сотрудникиToolStripMenuItem.Name = "сотрудникиToolStripMenuItem";
            сотрудникиToolStripMenuItem.Size = new System.Drawing.Size(210, 26);
            сотрудникиToolStripMenuItem.Text = "Сотрудники";
            сотрудникиToolStripMenuItem.Click += сотрудникиToolStripMenuItem_Click;

            // типыДокументовToolStripMenuItem
            типыДокументовToolStripMenuItem.Name = "типыДокументовToolStripMenuItem";
            типыДокументовToolStripMenuItem.Size = new System.Drawing.Size(210, 26);
            типыДокументовToolStripMenuItem.Text = "Типы документов";
            типыДокументовToolStripMenuItem.Click += типыДокументовToolStripMenuItem_Click;

            // =================================================================
            // 🔍 ПОИСК В МЕНЮ (правая часть)
            // =================================================================
            // lblSearchMenu — метка "🔍 Поиск:"
            lblSearchMenu.Alignment = ToolStripItemAlignment.Right;
            lblSearchMenu.ForeColor = System.Drawing.Color.White;
            lblSearchMenu.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblSearchMenu.Margin = new Padding(20, 0, 5, 0);
            lblSearchMenu.Name = "lblSearchMenu";
            lblSearchMenu.Size = new System.Drawing.Size(70, 32);
            lblSearchMenu.Text = "🔍 Поиск:";
            lblSearchMenu.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // txtSearch — поле ввода (можно печатать!)
            txtSearch.Alignment = ToolStripItemAlignment.Right;
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new System.Drawing.Size(180, 35);
            txtSearch.Font = new System.Drawing.Font("Segoe UI", 9F);
            txtSearch.ToolTipText = "Поиск по имени или номеру документа";
            txtSearch.Padding = new Padding(5, 0, 5, 0);
            txtSearch.KeyUp += TxtSearch_KeyUp;
            txtSearch.TextChanged += TxtSearch_TextChanged;

            // btnClearSearch — кнопка очистки ✖
            btnClearSearch.Alignment = ToolStripItemAlignment.Right;
            btnClearSearch.Text = "✖";
            btnClearSearch.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnClearSearch.ForeColor = System.Drawing.Color.Gray;
            btnClearSearch.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnClearSearch.ToolTipText = "Очистить поиск";
            btnClearSearch.Click += BtnClearSearch_Click;
            btnClearSearch.Margin = new Padding(0, 0, 10, 0);

            // =================================================================
            // dataGridViewDocuments
            // =================================================================
            dataGridViewDocuments.AllowUserToAddRows = false;
            dataGridViewDocuments.BackgroundColor = System.Drawing.Color.White;
            dataGridViewDocuments.BorderStyle = BorderStyle.None;
            dataGridViewDocuments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewDocuments.Dock = DockStyle.Fill;
            dataGridViewDocuments.Location = new System.Drawing.Point(0, 35);
            dataGridViewDocuments.Name = "dataGridViewDocuments";
            dataGridViewDocuments.RowHeadersWidth = 50;
            dataGridViewDocuments.Size = new System.Drawing.Size(1200, 550);
            dataGridViewDocuments.TabIndex = 1;
            dataGridViewDocuments.CellDoubleClick += DataGridViewDocuments_CellDoubleClick;

            // =================================================================
            // Контекстное меню для DataGridView (ПКМ)
            // =================================================================
            contextMenuStripGrid = new ContextMenuStrip();
            menuItemReplace = new ToolStripMenuItem();
            menuItemDelete = new ToolStripMenuItem();

            // menuItemReplace
            menuItemReplace.Text = "🔄 Заменить документ";
            menuItemReplace.Font = new Font("Segoe UI", 9F);
            menuItemReplace.Click += MenuItemReplace_Click;

            // menuItemDelete
            menuItemDelete.Text = "🗑️ Удалить документ";
            menuItemDelete.Font = new Font("Segoe UI", 9F);
            menuItemDelete.ForeColor = Color.DarkRed;
            menuItemDelete.Click += MenuItemDelete_Click;

            // Добавляем пункты в меню
            contextMenuStripGrid.Items.AddRange(new ToolStripItem[] { menuItemReplace, menuItemDelete });

            // Привязываем меню к DataGridView
            dataGridViewDocuments.ContextMenuStrip = contextMenuStripGrid;
            dataGridViewDocuments.CellMouseDown += DataGridViewDocuments_CellMouseDown; // Для выделения строки при ПКМ

            // =================================================================
            // panelNotifications (toast-уведомления)
            // =================================================================
            panelNotifications.Dock = DockStyle.Right;
            panelNotifications.Location = new System.Drawing.Point(1200, 35);
            panelNotifications.Name = "panelNotifications";
            panelNotifications.Size = new System.Drawing.Size(0, 550);
            panelNotifications.TabIndex = 2;

            // =================================================================
            // lblStatus (статус-бар)
            // =================================================================
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new System.Drawing.Size(150, 20);
            lblStatus.Text = "Загрузка...";
            lblStatus.Spring = true;
            lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // statusStrip1
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblStatus });
            statusStrip1.Location = new System.Drawing.Point(0, 585);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new System.Drawing.Size(1200, 30);
            statusStrip1.TabIndex = 3;
            statusStrip1.Text = "statusStrip1";

            // =================================================================
            // MainForm
            // =================================================================
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1200, 615);
            Controls.Add(dataGridViewDocuments);
            Controls.Add(panelNotifications);
            Controls.Add(statusStrip1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "РАЙПТК: Управление документами сотрудников";
            FormClosing += MainForm_FormClosing;

            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewDocuments).EndInit();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        // Поля меню
        private MenuStrip menuStrip1;
        private ToolStripMenuItem файлToolStripMenuItem;
        private ToolStripMenuItem фильтрыToolStripMenuItem;
        private ToolStripMenuItem справочникиToolStripMenuItem;
        private ToolStripMenuItem добавитьСотрудникаToolStripMenuItem;
        private ToolStripMenuItem обновитьToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem выходToolStripMenuItem;
        private ToolStripMenuItem всеДокументыToolStripMenuItem;
        private ToolStripMenuItem активныеToolStripMenuItem;
        private ToolStripMenuItem истекающиеToolStripMenuItem;
        private ToolStripMenuItem просроченныеToolStripMenuItem;
        private ToolStripMenuItem сотрудникиToolStripMenuItem;
        private ToolStripMenuItem типыДокументовToolStripMenuItem;

        // Поля поиска (в меню)
        private ToolStripLabel lblSearchMenu;
        private ToolStripTextBox txtSearch;
        private ToolStripButton btnClearSearch;

        // Основные элементы формы
        private DataGridView dataGridViewDocuments;
        private Panel panelNotifications;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblStatus;

        // Контекстное меню для DataGridView (ПКМ)
        private ContextMenuStrip contextMenuStripGrid;
        private ToolStripMenuItem menuItemReplace;
        private ToolStripMenuItem menuItemDelete;
    }
}