using Hospital_systemCs.UI;

namespace Hospital_systemCs
{
    partial class MainPage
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.الموظفينToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.اضافةموظفToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.بحثالموظفToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.اضافةقسمToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.بحثالاقسامToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.اضافةوظيفةToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.بحثالوظائفToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lblCurrentUser = new System.Windows.Forms.Label();
            this.lblDbStatus = new System.Windows.Forms.Label();
            this.lblUsersCount = new System.Windows.Forms.Label();
            this.lblClassesCount = new System.Windows.Forms.Label();
            this.lblJobsCount = new System.Windows.Forms.Label();
            this.btnQuickUsers = new System.Windows.Forms.Button();
            this.btnQuickSearchUsers = new System.Windows.Forms.Button();
            this.btnQuickClasses = new System.Windows.Forms.Button();
            this.btnQuickSearchClasses = new System.Windows.Forms.Button();
            this.btnQuickJobs = new System.Windows.Forms.Button();
            this.btnQuickSearchJobs = new System.Windows.Forms.Button();
            this.btnLoginSwitch = new System.Windows.Forms.Button();
            this.btnRefreshStats = new System.Windows.Forms.Button();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();

            AppTheme.ConfigureForm(this, "نظام إدارة المستشفى - شؤون الموظفين", 980, 620, 780, 520, centerParent: false);

            // Top MenuStrip
            this.menuStrip1.BackColor = AppTheme.CardSurface;
            this.menuStrip1.Font = AppTheme.SectionFont;
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(10, 4, 10, 4);
            this.menuStrip1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.الموظفينToolStripMenuItem
            });

            this.الموظفينToolStripMenuItem.Text = "شؤون الموظفين والأقسام";
            this.الموظفينToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.اضافةموظفToolStripMenuItem,
                this.بحثالموظفToolStripMenuItem,
                this.toolStripSeparator1,
                this.اضافةقسمToolStripMenuItem,
                this.بحثالاقسامToolStripMenuItem,
                this.toolStripSeparator2,
                this.اضافةوظيفةToolStripMenuItem,
                this.بحثالوظائفToolStripMenuItem
            });

            this.اضافةموظفToolStripMenuItem.Text = "إدارة الموظفين (إضافة / تعديل)";
            this.اضافةموظفToolStripMenuItem.Click += new System.EventHandler(this.اضافةموظفToolStripMenuItem_Click);

            this.بحثالموظفToolStripMenuItem.Text = "بحث الموظفين";
            this.بحثالموظفToolStripMenuItem.Click += new System.EventHandler(this.بحثالموظفToolStripMenuItem_Click);

            this.اضافةقسمToolStripMenuItem.Text = "إدارة الأقسام";
            this.اضافةقسمToolStripMenuItem.Click += new System.EventHandler(this.اضافةقسمToolStripMenuItem_Click);

            this.بحثالاقسامToolStripMenuItem.Text = "بحث الأقسام";
            this.بحثالاقسامToolStripMenuItem.Click += new System.EventHandler(this.بحثالاقسامToolStripMenuItem_Click);

            this.اضافةوظيفةToolStripMenuItem.Text = "إدارة الوظائف";
            this.اضافةوظيفةToolStripMenuItem.Click += new System.EventHandler(this.اضافةوظيفةToolStripMenuItem_Click);

            this.بحثالوظائفToolStripMenuItem.Text = "بحث الوظائف";
            this.بحثالوظائفToolStripMenuItem.Click += new System.EventHandler(this.بحثالوظائفToolStripMenuItem_Click);

            // Header Banner + Current User Badge
            var header = AppTheme.CreateHeaderBanner(
                "نظام إدارة المستشفى - لوحة التحكم وشؤون الموظفين",
                "إدارة الموظفين والأقسام والوظائف وصلاحيات الدخول");

            // Main Responsive Dashboard Container
            var rootLayout = new System.Windows.Forms.TableLayoutPanel
            {
                Dock = System.Windows.Forms.DockStyle.Fill,
                Padding = new System.Windows.Forms.Padding(22, 18, 22, 14),
                ColumnCount = 1,
                RowCount = 4
            };
            rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58F));

            // Top User Bar
            var userBar = new System.Windows.Forms.TableLayoutPanel
            {
                Dock = System.Windows.Forms.DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1
            };
            userBar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            userBar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));

            this.lblCurrentUser.Text = "المستخدم الحالي: المدير العام";
            this.lblCurrentUser.Font = AppTheme.SectionFont;
            this.lblCurrentUser.ForeColor = AppTheme.HeaderPrimary;
            this.lblCurrentUser.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCurrentUser.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.lblDbStatus.Text = "جارٍ التحقق من قاعدة البيانات...";
            this.lblDbStatus.Font = AppTheme.LabelBoldFont;
            this.lblDbStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDbStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            userBar.Controls.Add(this.lblCurrentUser, 0, 0);
            userBar.Controls.Add(this.lblDbStatus, 1, 0);

            // Row 1: 3 Responsive KPI Cards
            var kpiGrid = new System.Windows.Forms.TableLayoutPanel
            {
                Dock = System.Windows.Forms.DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1,
                Margin = new System.Windows.Forms.Padding(0, 6, 0, 12)
            };
            kpiGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            kpiGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            kpiGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.34F));

            kpiGrid.Controls.Add(BuildKpiCard("إجمالي الموظفين", this.lblUsersCount), 0, 0);
            kpiGrid.Controls.Add(BuildKpiCard("إجمالي الأقسام", this.lblClassesCount), 1, 0);
            kpiGrid.Controls.Add(BuildKpiCard("إجمالي الوظائف", this.lblJobsCount), 2, 0);

            // Row 2: 3x2 Responsive Quick Action Grid
            var actionsCard = AppTheme.CreateCardPanel(new System.Windows.Forms.Padding(16));
            var actionsGrid = new System.Windows.Forms.TableLayoutPanel
            {
                Dock = System.Windows.Forms.DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 2
            };
            for (int c = 0; c < 3; c++)
            {
                actionsGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            }
            actionsGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            actionsGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));

            ConfigureTileButton(this.btnQuickUsers, "إدارة الموظفين", true, this.اضافةموظفToolStripMenuItem_Click);
            ConfigureTileButton(this.btnQuickClasses, "إدارة الأقسام", false, this.اضافةقسمToolStripMenuItem_Click);
            ConfigureTileButton(this.btnQuickJobs, "إدارة الوظائف", false, this.اضافةوظيفةToolStripMenuItem_Click);
            ConfigureTileButton(this.btnQuickSearchUsers, "بحث الموظفين", false, this.بحثالموظفToolStripMenuItem_Click);
            ConfigureTileButton(this.btnQuickSearchClasses, "بحث الأقسام", false, this.بحثالاقسامToolStripMenuItem_Click);
            ConfigureTileButton(this.btnQuickSearchJobs, "بحث الوظائف", false, this.بحثالوظائفToolStripMenuItem_Click);

            actionsGrid.Controls.Add(this.btnQuickUsers, 0, 0);
            actionsGrid.Controls.Add(this.btnQuickClasses, 1, 0);
            actionsGrid.Controls.Add(this.btnQuickJobs, 2, 0);
            actionsGrid.Controls.Add(this.btnQuickSearchUsers, 0, 1);
            actionsGrid.Controls.Add(this.btnQuickSearchClasses, 1, 1);
            actionsGrid.Controls.Add(this.btnQuickSearchJobs, 2, 1);
            actionsCard.Controls.Add(actionsGrid);

            // Row 3: Bottom Session Controls
            var bottomBar = new System.Windows.Forms.FlowLayoutPanel
            {
                Dock = System.Windows.Forms.DockStyle.Fill,
                FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight,
                Padding = new System.Windows.Forms.Padding(0, 10, 0, 0)
            };

            this.btnLoginSwitch.Text = "تسجيل الدخول / تبديل المستخدم";
            this.btnLoginSwitch.Size = new System.Drawing.Size(230, 42);
            AppTheme.StyleSecondaryButton(this.btnLoginSwitch);
            this.btnLoginSwitch.Click += new System.EventHandler(this.btnLoginSwitch_Click);

            this.btnRefreshStats.Text = "تحديث الإحصائيات";
            this.btnRefreshStats.Size = new System.Drawing.Size(170, 42);
            AppTheme.StyleSecondaryButton(this.btnRefreshStats);
            this.btnRefreshStats.Click += new System.EventHandler(this.btnRefreshStats_Click);

            bottomBar.Controls.Add(this.btnLoginSwitch);
            bottomBar.Controls.Add(this.btnRefreshStats);

            rootLayout.Controls.Add(userBar, 0, 0);
            rootLayout.Controls.Add(kpiGrid, 0, 1);
            rootLayout.Controls.Add(actionsCard, 0, 2);
            rootLayout.Controls.Add(bottomBar, 0, 3);

            this.Controls.Add(rootLayout);
            this.Controls.Add(header);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "MainPage";
            this.Load += new System.EventHandler(this.MainPage_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private static System.Windows.Forms.Panel BuildKpiCard(string title, System.Windows.Forms.Label valueLabel)
        {
            var card = AppTheme.CreateCardPanel(new System.Windows.Forms.Padding(12));
            card.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);

            valueLabel.Text = "0";
            valueLabel.Font = AppTheme.KpiFont;
            valueLabel.ForeColor = AppTheme.AccentPrimary;
            valueLabel.Dock = System.Windows.Forms.DockStyle.Top;
            valueLabel.Height = 56;
            valueLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            var lblTitle = new System.Windows.Forms.Label
            {
                Text = title,
                Font = AppTheme.SectionFont,
                ForeColor = AppTheme.TextMuted,
                Dock = System.Windows.Forms.DockStyle.Fill,
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            };

            card.Controls.Add(lblTitle);
            card.Controls.Add(valueLabel);
            return card;
        }

        private static void ConfigureTileButton(System.Windows.Forms.Button btn, string text, bool primary, System.EventHandler onClick)
        {
            btn.Text = text;
            btn.Dock = System.Windows.Forms.DockStyle.Fill;
            btn.Margin = new System.Windows.Forms.Padding(8);
            if (primary)
            {
                AppTheme.StylePrimaryButton(btn, 48);
            }
            else
            {
                AppTheme.StyleSecondaryButton(btn, 48);
            }
            btn.Click += onClick;
        }

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem الموظفينToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem اضافةموظفToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem بحثالموظفToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem اضافةقسمToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem بحثالاقسامToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem اضافةوظيفةToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem بحثالوظائفToolStripMenuItem;
        private System.Windows.Forms.Label lblCurrentUser;
        private System.Windows.Forms.Label lblDbStatus;
        private System.Windows.Forms.Label lblUsersCount;
        private System.Windows.Forms.Label lblClassesCount;
        private System.Windows.Forms.Label lblJobsCount;
        private System.Windows.Forms.Button btnQuickUsers;
        private System.Windows.Forms.Button btnQuickSearchUsers;
        private System.Windows.Forms.Button btnQuickClasses;
        private System.Windows.Forms.Button btnQuickSearchClasses;
        private System.Windows.Forms.Button btnQuickJobs;
        private System.Windows.Forms.Button btnQuickSearchJobs;
        private System.Windows.Forms.Button btnLoginSwitch;
        private System.Windows.Forms.Button btnRefreshStats;
    }
}
