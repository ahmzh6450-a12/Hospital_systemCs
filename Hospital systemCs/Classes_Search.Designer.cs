using Hospital_systemCs.UI;

namespace Hospital_systemCs
{
    partial class Classes_Search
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
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewButtonColumn();
            this.lbl_Count = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.SuspendLayout();

            AppTheme.ConfigureForm(this, "بحث الأقسام", 640, 480, 520, 380);

            var header = AppTheme.CreateHeaderBanner("بحث الأقسام", "اكتب اسم القسم للبحث الفوري ثم انقر «عرض» للاختيار");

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

            this.Column1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Column1.DataPropertyName = "ClassID";
            this.Column1.HeaderText = "كود القسم";
            this.Column1.FillWeight = 25F;

            this.Column2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Column2.DataPropertyName = "ClassName";
            this.Column2.HeaderText = "القسم";
            this.Column2.FillWeight = 55F;

            this.Column3.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Column3.HeaderText = "عرض";
            this.Column3.Text = "عرض";
            this.Column3.UseColumnTextForButtonValue = true;
            this.Column3.FillWeight = 20F;

            this.dgv.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.Column1, this.Column2, this.Column3
            });
            gridCard.Controls.Add(this.dgv);

            var footer = new System.Windows.Forms.FlowLayoutPanel
            {
                Dock = System.Windows.Forms.DockStyle.Fill,
                FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight,
                Padding = new System.Windows.Forms.Padding(0, 6, 0, 0)
            };
            this.label3.Text = "عدد النتائج:";
            this.label3.Font = AppTheme.LabelBoldFont;
            this.label3.AutoSize = true;
            this.label3.Padding = new System.Windows.Forms.Padding(4, 6, 4, 4);

            this.lbl_Count.Text = "0";
            this.lbl_Count.Font = AppTheme.SectionFont;
            this.lbl_Count.ForeColor = AppTheme.AccentPrimary;
            this.lbl_Count.AutoSize = true;
            this.lbl_Count.Padding = new System.Windows.Forms.Padding(8, 5, 8, 4);

            footer.Controls.Add(this.label3);
            footer.Controls.Add(this.lbl_Count);

            rootLayout.Controls.Add(searchCard, 0, 0);
            rootLayout.Controls.Add(gridCard, 0, 1);
            rootLayout.Controls.Add(footer, 0, 2);

            this.Controls.Add(rootLayout);
            this.Controls.Add(header);
            this.Name = "Classes_Search";
            this.Load += new System.EventHandler(this.Classes_Search_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.TextBox txt_Search;
        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewButtonColumn Column3;
        private System.Windows.Forms.Label lbl_Count;
        private System.Windows.Forms.Label label3;
    }
}
