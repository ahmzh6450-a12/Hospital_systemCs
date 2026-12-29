using Hospital_systemCs.UI;

namespace Hospital_systemCs
{
    partial class Classes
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

        private void InitializeComponent()
        {
            this.label2 = new System.Windows.Forms.Label();
            this.ClassID = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.ClassName = new System.Windows.Forms.TextBox();
            this.dgv2 = new System.Windows.Forms.DataGridView();
            this.ClassID1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ClassName1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewButtonColumn();
            this.btn_New = new System.Windows.Forms.Button();
            this.btn_Save = new System.Windows.Forms.Button();
            this.btn_Delete = new System.Windows.Forms.Button();
            this.btn_Close = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgv2)).BeginInit();
            this.SuspendLayout();

            AppTheme.ConfigureForm(this, "إدارة الأقسام", 860, 480, 720, 400);

            var header = AppTheme.CreateHeaderBanner("إدارة الأقسام", "إضافة وتعديل وحذف أقسام المستشفى");

            var rootLayout = new System.Windows.Forms.TableLayoutPanel
            {
                Dock = System.Windows.Forms.DockStyle.Fill,
                Padding = new System.Windows.Forms.Padding(16),
                ColumnCount = 2,
                RowCount = 2
            };
            rootLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            rootLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58F));

            // Right Form Card (RTL column 0)
            var formCard = AppTheme.CreateCardPanel(new System.Windows.Forms.Padding(16));
            var formTable = new System.Windows.Forms.TableLayoutPanel
            {
                Dock = System.Windows.Forms.DockStyle.Top,
                Height = 140,
                ColumnCount = 2,
                RowCount = 3
            };
            formTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 96F));
            formTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            formTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            formTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            formTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));

            var lblSection = new System.Windows.Forms.Label
            {
                Text = "بيانات القسم",
                Font = AppTheme.SectionFont,
                ForeColor = AppTheme.HeaderPrimary,
                Dock = System.Windows.Forms.DockStyle.Fill,
                TextAlign = System.Drawing.ContentAlignment.MiddleRight
            };
            formTable.Controls.Add(lblSection, 0, 0);
            formTable.SetColumnSpan(lblSection, 2);

            this.label2.Text = "مسلسل";
            this.label2.Font = AppTheme.LabelBoldFont;
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.ClassID.BackColor = AppTheme.InputReadOnly;
            this.ClassID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.ClassID.Font = AppTheme.LabelBoldFont;
            this.ClassID.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ClassID.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.ClassID.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.label4.Text = "اسم القسم";
            this.label4.Font = AppTheme.LabelBoldFont;
            this.label4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label4.Click += new System.EventHandler(this.label4_Click);

            AppTheme.StyleTextBox(this.ClassName);
            this.ClassName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ClassName.Margin = new System.Windows.Forms.Padding(0, 6, 0, 6);

            formTable.Controls.Add(this.label2, 0, 1);
            formTable.Controls.Add(this.ClassID, 1, 1);
            formTable.Controls.Add(this.label4, 0, 2);
            formTable.Controls.Add(this.ClassName, 1, 2);
            formCard.Controls.Add(formTable);

            // Grid Card
            var gridCard = AppTheme.CreateCardPanel(new System.Windows.Forms.Padding(8));
            AppTheme.StyleGrid(this.dgv2);
            this.dgv2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ClassID1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.ClassID1.DataPropertyName = "ClassID";
            this.ClassID1.HeaderText = "كود القسم";
            this.ClassID1.FillWeight = 25F;

            this.ClassName1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.ClassName1.DataPropertyName = "ClassName";
            this.ClassName1.HeaderText = "القسم";
            this.ClassName1.FillWeight = 55F;

            this.Column3.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Column3.HeaderText = "عرض";
            this.Column3.Text = "عرض";
            this.Column3.UseColumnTextForButtonValue = true;
            this.Column3.FillWeight = 20F;

            this.dgv2.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.ClassID1, this.ClassName1, this.Column3
            });
            this.dgv2.Click += new System.EventHandler(this.dgv2_Click);
            gridCard.Controls.Add(this.dgv2);

            // Bottom Action Bar
            var actionBar = new System.Windows.Forms.FlowLayoutPanel
            {
                Dock = System.Windows.Forms.DockStyle.Fill,
                FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight,
                Padding = new System.Windows.Forms.Padding(0, 8, 0, 0)
            };

            this.btn_New.Text = "جديد";
            this.btn_New.Size = new System.Drawing.Size(120, 42);
            AppTheme.StyleSecondaryButton(this.btn_New);
            this.btn_New.Click += new System.EventHandler(this.btn_New_Click);

            this.btn_Save.Text = "حفظ";
            this.btn_Save.Size = new System.Drawing.Size(130, 42);
            AppTheme.StylePrimaryButton(this.btn_Save);
            this.btn_Save.Click += new System.EventHandler(this.btn_Save_Click);

            this.btn_Delete.Text = "حذف";
            this.btn_Delete.Size = new System.Drawing.Size(120, 42);
            AppTheme.StyleDangerButton(this.btn_Delete);
            this.btn_Delete.Click += new System.EventHandler(this.btn_Delete_Click);

            this.btn_Close.Text = "إغلاق";
            this.btn_Close.Size = new System.Drawing.Size(120, 42);
            AppTheme.StyleSecondaryButton(this.btn_Close);
            this.btn_Close.Click += new System.EventHandler(this.btn_Close_Click);

            actionBar.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.btn_New, this.btn_Save, this.btn_Delete, this.btn_Close
            });

            rootLayout.Controls.Add(formCard, 0, 0);
            rootLayout.Controls.Add(gridCard, 1, 0);
            rootLayout.Controls.Add(actionBar, 0, 1);
            rootLayout.SetColumnSpan(actionBar, 2);

            this.Controls.Add(rootLayout);
            this.Controls.Add(header);
            this.Name = "Classes";
            this.Load += new System.EventHandler(this.Classes_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv2)).EndInit();
            this.ResumeLayout(false);
        }

        internal System.Windows.Forms.Label label2;
        internal System.Windows.Forms.Label ClassID;
        internal System.Windows.Forms.Label label4;
        internal System.Windows.Forms.TextBox ClassName;
        internal System.Windows.Forms.DataGridView dgv2;
        internal System.Windows.Forms.Button btn_New;
        internal System.Windows.Forms.Button btn_Save;
        internal System.Windows.Forms.Button btn_Delete;
        internal System.Windows.Forms.Button btn_Close;
        private System.Windows.Forms.DataGridViewTextBoxColumn ClassID1;
        private System.Windows.Forms.DataGridViewTextBoxColumn ClassName1;
        private System.Windows.Forms.DataGridViewButtonColumn Column3;
    }
}
