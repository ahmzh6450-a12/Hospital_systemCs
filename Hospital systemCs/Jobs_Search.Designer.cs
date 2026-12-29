using Hospital_systemCs.UI;

namespace Hospital_systemCs
{
    partial class Jobs_Search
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
            this.txt_Search = new System.Windows.Forms.TextBox();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.colJobId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colJobName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSelect = new System.Windows.Forms.DataGridViewButtonColumn();
            this.lblCountTitle = new System.Windows.Forms.Label();
            this.lbl_Count = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.SuspendLayout();

            AppTheme.ConfigureForm(this, "بحث الوظائف", 640, 480, 520, 380);

            var header = AppTheme.CreateHeaderBanner("بحث الوظائف", "اكتب اسم الوظيفة للبحث الفوري ثم انقر «عرض» للاختيار");

            var rootLayout = new System.Windows.Forms.TableLayoutPanel
            {
                Dock = System.Windows.Forms.DockStyle.Fill,
                Padding = new System.Windows.Forms.Padding(14),
                ColumnCount = 1,
                RowCount = 3
            };
            rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));

            var searchCard = AppTheme.CreateCardPanel(new System.Windows.Forms.Padding(8));
            AppTheme.StyleTextBox(this.txt_Search);
            this.txt_Search.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txt_Search.TextChanged += new System.EventHandler(this.txt_Search_TextChanged);
            searchCard.Controls.Add(this.txt_Search);

            var gridCard = AppTheme.CreateCardPanel(new System.Windows.Forms.Padding(8));
            AppTheme.StyleGrid(this.dgv);
            this.dgv.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellContentClick);
            this.dgv.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellDoubleClick);

            this.colJobId.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colJobId.DataPropertyName = "JobID";
            this.colJobId.HeaderText = "كود الوظيفة";
            this.colJobId.FillWeight = 25F;

            this.colJobName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colJobName.DataPropertyName = "JobName";
            this.colJobName.HeaderText = "الوظيفة";
            this.colJobName.FillWeight = 55F;

            this.colSelect.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colSelect.HeaderText = "عرض";
            this.colSelect.Text = "عرض";
            this.colSelect.UseColumnTextForButtonValue = true;
            this.colSelect.FillWeight = 20F;

            this.dgv.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colJobId, this.colJobName, this.colSelect
            });
            gridCard.Controls.Add(this.dgv);

            var footer = new System.Windows.Forms.FlowLayoutPanel
            {
                Dock = System.Windows.Forms.DockStyle.Fill,
                FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight,
                Padding = new System.Windows.Forms.Padding(0, 6, 0, 0)
            };
            this.lblCountTitle.Text = "عدد النتائج:";
            this.lblCountTitle.Font = AppTheme.LabelBoldFont;
            this.lblCountTitle.AutoSize = true;
            this.lblCountTitle.Padding = new System.Windows.Forms.Padding(4, 6, 4, 4);

            this.lbl_Count.Text = "0";
            this.lbl_Count.Font = AppTheme.SectionFont;
            this.lbl_Count.ForeColor = AppTheme.AccentPrimary;
            this.lbl_Count.AutoSize = true;
            this.lbl_Count.Padding = new System.Windows.Forms.Padding(8, 5, 8, 4);

            footer.Controls.Add(this.lblCountTitle);
            footer.Controls.Add(this.lbl_Count);

            rootLayout.Controls.Add(searchCard, 0, 0);
            rootLayout.Controls.Add(gridCard, 0, 1);
            rootLayout.Controls.Add(footer, 0, 2);

            this.Controls.Add(rootLayout);
            this.Controls.Add(header);
            this.Name = "Jobs_Search";
            this.Load += new System.EventHandler(this.Jobs_Search_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.TextBox txt_Search;
        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.DataGridViewTextBoxColumn colJobId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colJobName;
        private System.Windows.Forms.DataGridViewButtonColumn colSelect;
        private System.Windows.Forms.Label lblCountTitle;
        private System.Windows.Forms.Label lbl_Count;
    }
}
