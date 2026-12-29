using Hospital_systemCs.UI;

namespace Hospital_systemCs
{
    partial class Jobs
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
            this.JobID = new System.Windows.Forms.Label();
            this.JobName = new System.Windows.Forms.TextBox();
            this.dgvJobs = new System.Windows.Forms.DataGridView();
            this.colJobId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colJobName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colShow = new System.Windows.Forms.DataGridViewButtonColumn();
            this.btn_New = new System.Windows.Forms.Button();
            this.btn_Save = new System.Windows.Forms.Button();
            this.btn_Delete = new System.Windows.Forms.Button();
            this.btn_Close = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvJobs)).BeginInit();
            this.SuspendLayout();

            AppTheme.ConfigureForm(this, "إدارة الوظائف", 860, 480, 720, 400);

            var header = AppTheme.CreateHeaderBanner("إدارة الوظائف", "إضافة وتعديل وحذف المسميات الوظيفية");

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
                Text = "بيانات الوظيفة",
                Font = AppTheme.SectionFont,
                ForeColor = AppTheme.HeaderPrimary,
                Dock = System.Windows.Forms.DockStyle.Fill,
                TextAlign = System.Drawing.ContentAlignment.MiddleRight
            };
            formTable.Controls.Add(lblSection, 0, 0);
            formTable.SetColumnSpan(lblSection, 2);

            var lblIdLabel = new System.Windows.Forms.Label
            {
                Text = "مسلسل",
                Font = AppTheme.LabelBoldFont,
                Dock = System.Windows.Forms.DockStyle.Fill,
                TextAlign = System.Drawing.ContentAlignment.MiddleRight
            };

            this.JobID.BackColor = AppTheme.InputReadOnly;
            this.JobID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.JobID.Font = AppTheme.LabelBoldFont;
            this.JobID.Dock = System.Windows.Forms.DockStyle.Fill;
            this.JobID.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.JobID.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            var lblNameLabel = new System.Windows.Forms.Label
            {
                Text = "اسم الوظيفة",
                Font = AppTheme.LabelBoldFont,
                Dock = System.Windows.Forms.DockStyle.Fill,
                TextAlign = System.Drawing.ContentAlignment.MiddleRight
            };

            AppTheme.StyleTextBox(this.JobName);
            this.JobName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.JobName.Margin = new System.Windows.Forms.Padding(0, 6, 0, 6);

            formTable.Controls.Add(lblIdLabel, 0, 1);
            formTable.Controls.Add(this.JobID, 1, 1);
            formTable.Controls.Add(lblNameLabel, 0, 2);
            formTable.Controls.Add(this.JobName, 1, 2);
            formCard.Controls.Add(formTable);

            var gridCard = AppTheme.CreateCardPanel(new System.Windows.Forms.Padding(8));
            AppTheme.StyleGrid(this.dgvJobs);
            this.dgvJobs.Dock = System.Windows.Forms.DockStyle.Fill;

            this.colJobId.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colJobId.DataPropertyName = "JobID";
            this.colJobId.HeaderText = "كود الوظيفة";
            this.colJobId.FillWeight = 25F;

            this.colJobName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colJobName.DataPropertyName = "JobName";
            this.colJobName.HeaderText = "اسم الوظيفة";
            this.colJobName.FillWeight = 55F;

            this.colShow.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colShow.HeaderText = "عرض";
            this.colShow.Text = "عرض";
            this.colShow.UseColumnTextForButtonValue = true;
            this.colShow.FillWeight = 20F;

            this.dgvJobs.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colJobId, this.colJobName, this.colShow
            });
            this.dgvJobs.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvJobs_CellClick);
            gridCard.Controls.Add(this.dgvJobs);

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
            this.Name = "Jobs";
            this.Load += new System.EventHandler(this.Jobs_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvJobs)).EndInit();
            this.ResumeLayout(false);
        }

        internal System.Windows.Forms.Label JobID;
        internal System.Windows.Forms.TextBox JobName;
        internal System.Windows.Forms.DataGridView dgvJobs;
        private System.Windows.Forms.DataGridViewTextBoxColumn colJobId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colJobName;
        private System.Windows.Forms.DataGridViewButtonColumn colShow;
        private System.Windows.Forms.Button btn_New;
        private System.Windows.Forms.Button btn_Save;
        private System.Windows.Forms.Button btn_Delete;
        private System.Windows.Forms.Button btn_Close;
    }
}
