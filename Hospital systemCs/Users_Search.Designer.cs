namespace Hospital_systemCs
{
    partial class Users_Search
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
            this.txt_Search = new System.Windows.Forms.TextBox();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPhone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colClass = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colJob = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSalary = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSelect = new System.Windows.Forms.DataGridViewButtonColumn();
            this.lblCountTitle = new System.Windows.Forms.Label();
            this.lbl_Count = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.SuspendLayout();

            this.lblTitle.BackColor = System.Drawing.Color.FromArgb(23, 107, 91);
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Font = new System.Drawing.Font("Tahoma", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Size = new System.Drawing.Size(860, 56);
            this.lblTitle.Text = "بحث الموظفين (بالاسم أو الهاتف أو القسم أو الوظيفة)";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.txt_Search.Font = new System.Drawing.Font("Tahoma", 11F);
            this.txt_Search.Location = new System.Drawing.Point(16, 72);
            this.txt_Search.Size = new System.Drawing.Size(828, 28);
            this.txt_Search.TextChanged += new System.EventHandler(this.txt_Search_TextChanged);

            this.dgv.AllowUserToAddRows = false;
            this.dgv.BackgroundColor = System.Drawing.Color.White;
            this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colId,
                this.colName,
                this.colPhone,
                this.colClass,
                this.colJob,
                this.colSalary,
                this.colSelect
            });
            this.dgv.Location = new System.Drawing.Point(16, 112);
            this.dgv.ReadOnly = true;
            this.dgv.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv.Size = new System.Drawing.Size(828, 270);
            this.dgv.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellContentClick);
            this.dgv.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellDoubleClick);

            this.colId.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colId.DataPropertyName = "UserID";
            this.colId.HeaderText = "كود الموظف";

            this.colName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colName.DataPropertyName = "UserFullName";
            this.colName.HeaderText = "الاسم";

            this.colPhone.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colPhone.DataPropertyName = "UserPhone";
            this.colPhone.HeaderText = "الهاتف";

            this.colClass.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colClass.DataPropertyName = "UserClassName";
            this.colClass.HeaderText = "القسم";

            this.colJob.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colJob.DataPropertyName = "UserJobName";
            this.colJob.HeaderText = "الوظيفة";

            this.colSalary.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colSalary.DataPropertyName = "UserContractMonthSalary";
            this.colSalary.HeaderText = "الراتب";

            this.colSelect.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colSelect.HeaderText = "عرض";
            this.colSelect.Text = "عرض";
            this.colSelect.UseColumnTextForButtonValue = true;

            this.lblCountTitle.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.lblCountTitle.Location = new System.Drawing.Point(560, 400);
            this.lblCountTitle.Size = new System.Drawing.Size(140, 34);
            this.lblCountTitle.Text = "عدد النتائج:";
            this.lblCountTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lbl_Count.BackColor = System.Drawing.Color.White;
            this.lbl_Count.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_Count.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.lbl_Count.Location = new System.Drawing.Point(410, 400);
            this.lbl_Count.Size = new System.Drawing.Size(130, 34);
            this.lbl_Count.Text = "0";
            this.lbl_Count.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.BackColor = System.Drawing.Color.FromArgb(242, 244, 247);
            this.ClientSize = new System.Drawing.Size(860, 455);
            this.Controls.Add(this.lbl_Count);
            this.Controls.Add(this.lblCountTitle);
            this.Controls.Add(this.dgv);
            this.Controls.Add(this.txt_Search);
            this.Controls.Add(this.lblTitle);
            this.Name = "Users_Search";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Load += new System.EventHandler(this.Users_Search_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TextBox txt_Search;
        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPhone;
        private System.Windows.Forms.DataGridViewTextBoxColumn colClass;
        private System.Windows.Forms.DataGridViewTextBoxColumn colJob;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSalary;
        private System.Windows.Forms.DataGridViewButtonColumn colSelect;
        private System.Windows.Forms.Label lblCountTitle;
        private System.Windows.Forms.Label lbl_Count;
    }
}
