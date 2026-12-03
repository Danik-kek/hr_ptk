namespace RaiptkHRApp
{
    partial class ReferenceForm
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
            dataGridView1 = new DataGridView();
            contextMenuStripGrid = new ContextMenuStrip();
            menuItemEdit = new ToolStripMenuItem();
            menuItemDelete = new ToolStripMenuItem();

            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            contextMenuStripGrid.SuspendLayout();
            SuspendLayout();

            // dataGridView1
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = System.Drawing.Color.White;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new System.Drawing.Point(0, 0);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new System.Drawing.Size(800, 450);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellDoubleClick += DataGridView1_CellDoubleClick;
            dataGridView1.CellMouseDown += DataGridView1_CellMouseDown;

            // contextMenuStripGrid
            contextMenuStripGrid.Items.AddRange(new ToolStripItem[] { menuItemEdit, menuItemDelete });
            contextMenuStripGrid.Name = "contextMenuStripGrid";
            contextMenuStripGrid.Size = new System.Drawing.Size(181, 70);

            // menuItemEdit
            menuItemEdit.Text = "✏️ Редактировать";
            menuItemEdit.Font = new Font("Segoe UI", 9F);
            menuItemEdit.Click += MenuItemEdit_Click;

            // menuItemDelete
            menuItemDelete.Text = "🗑️ Удалить";
            menuItemDelete.Font = new Font("Segoe UI", 9F);
            menuItemDelete.ForeColor = Color.DarkRed;
            menuItemDelete.Click += MenuItemDelete_Click;

            // Привязываем меню
            dataGridView1.ContextMenuStrip = contextMenuStripGrid;

            // ReferenceForm
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(800, 450);
            Controls.Add(dataGridView1);
            Name = "ReferenceForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Справочник";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            contextMenuStripGrid.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;
        private ContextMenuStrip contextMenuStripGrid;
        private ToolStripMenuItem menuItemEdit;
        private ToolStripMenuItem menuItemDelete;
    }
}