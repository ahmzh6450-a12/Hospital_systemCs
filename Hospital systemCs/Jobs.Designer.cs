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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblIdLabel = new System.Windows.Forms.Label();
            this.JobID = new System.Windows.Forms.Label();
            this.lblNameLabel = new System.Windows.Forms.Label();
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

            this.lblTitle.BackColor = System.Drawing.Color.FromArgb(23, 107, 91);
            this.lblTitle.Font = new System.Drawing.Font("Tahoma", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Size = new System.Drawing.Size(760, 56);
            this.lblTitle.Text = "إدارة الوظائف";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblIdLabel.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.lblIdLabel.Location = new System.Drawing.Point(640, 82);
            this.lblIdLabel.Size = new System.Drawing.Size(96, 26);
            this.lblIdLabel.Text = "مسلسل";
            this.lblIdLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.JobID.BackColor = System.Drawing.Color.White;
            this.JobID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.JobID.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.JobID.Location = new System.Drawing.Point(450, 82);
            this.JobID.Size = new System.Drawing.Size(180, 26);
            this.JobID.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblNameLabel.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.lblNameLabel.Location = new System.Drawing.Point(640, 120);
            this.lblNameLabel.Size = new System.Drawing.Size(96, 26);
            this.lblNameLabel.Text = "الوظيفة";
            this.lblNameLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.JobName.Font = new System.Drawing.Font("Tahoma", 10F);
            this.JobName.Location = new System.Drawing.Point(450, 120);
            this.JobName.Size = new System.Drawing.Size(180, 26);

            this.dgvJobs.AllowUserToAddRows = false;
            this.dgvJobs.BackgroundColor = System.Drawing.Color.White;
            this.dgvJobs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvJobs.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colJobId,
                this.colJobName,
                this.colShow
            });
            this.dgvJobs.Location = new System.Drawing.Point(16, 82);
            this.dgvJobs.ReadOnly = true;
            this.dgvJobs.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dgvJobs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvJobs.Size = new System.Drawing.Size(418, 250);
            this.dgvJobs.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvJobs_CellClick);

            this.colJobId.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colJobId.DataPropertyName = "JobID";
            this.colJobId.HeaderText = "كود الوظيفة";

            this.colJobName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colJobName.DataPropertyName = "JobName";
            this.colJobName.HeaderText = "اسم الوظيفة";

            this.colShow.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colShow.HeaderText = "عرض";
            this.colShow.Text = "عرض";
            this.colShow.UseColumnTextForButtonValue = true;

            this.btn_New.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.btn_New.Location = new System.Drawing.Point(596, 354);
            this.btn_New.Size = new System.Drawing.Size(130, 50);
            this.btn_New.Text = "جديد";
            this.btn_New.Click += new System.EventHandler(this.btn_New_Click);

            this.btn_Save.BackColor = System.Drawing.Color.FromArgb(23, 107, 91);
            this.btn_Save.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.btn_Save.ForeColor = System.Drawing.Color.White;
            this.btn_Save.Location = new System.Drawing.Point(456, 354);
            this.btn_Save.Size = new System.Drawing.Size(130, 50);
            this.btn_Save.Text = "حفظ";
            this.btn_Save.UseVisualStyleBackColor = false;
            this.btn_Save.Click += new System.EventHandler(this.btn_Save_Click);

            this.btn_Delete.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.btn_Delete.ForeColor = System.Drawing.Color.FromArgb(180, 35, 24);
            this.btn_Delete.Location = new System.Drawing.Point(316, 354);
            this.btn_Delete.Size = new System.Drawing.Size(130, 50);
            this.btn_Delete.Text = "حذف";
            this.btn_Delete.Click += new System.EventHandler(this.btn_Delete_Click);

            this.btn_Close.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.btn_Close.Location = new System.Drawing.Point(176, 354);
            this.btn_Close.Size = new System.Drawing.Size(130, 50);
            this.btn_Close.Text = "إغلاق";
            this.btn_Close.Click += new System.EventHandler(this.btn_Close_Click);

            this.BackColor = System.Drawing.Color.FromArgb(242, 244, 247);
            this.ClientSize = new System.Drawing.Size(760, 425);
            this.Controls.Add(this.btn_Close);
            this.Controls.Add(this.btn_Delete);
            this.Controls.Add(this.btn_Save);
            this.Controls.Add(this.btn_New);
            this.Controls.Add(this.dgvJobs);
            this.Controls.Add(this.JobName);
            this.Controls.Add(this.lblNameLabel);
            this.Controls.Add(this.JobID);
            this.Controls.Add(this.lblIdLabel);
            this.Controls.Add(this.lblTitle);
            this.Name = "Jobs";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Load += new System.EventHandler(this.Jobs_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvJobs)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblIdLabel;
        internal System.Windows.Forms.Label JobID;
        private System.Windows.Forms.Label lblNameLabel;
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
