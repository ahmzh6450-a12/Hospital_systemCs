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

        #region Windows Form Designer generated code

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
            this.headerPanel = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblCurrentUser = new System.Windows.Forms.Label();
            this.lblDbStatus = new System.Windows.Forms.Label();
            this.cardUsers = new System.Windows.Forms.Panel();
            this.lblUsersCount = new System.Windows.Forms.Label();
            this.lblUsersTitle = new System.Windows.Forms.Label();
            this.cardClasses = new System.Windows.Forms.Panel();
            this.lblClassesCount = new System.Windows.Forms.Label();
            this.lblClassesTitle = new System.Windows.Forms.Label();
            this.cardJobs = new System.Windows.Forms.Panel();
            this.lblJobsCount = new System.Windows.Forms.Label();
            this.lblJobsTitle = new System.Windows.Forms.Label();
            this.btnQuickUsers = new System.Windows.Forms.Button();
            this.btnQuickSearchUsers = new System.Windows.Forms.Button();
            this.btnQuickClasses = new System.Windows.Forms.Button();
            this.btnQuickJobs = new System.Windows.Forms.Button();
            this.btnLoginSwitch = new System.Windows.Forms.Button();
            this.btnRefreshStats = new System.Windows.Forms.Button();
            this.menuStrip1.SuspendLayout();
            this.headerPanel.SuspendLayout();
            this.cardUsers.SuspendLayout();
            this.cardClasses.SuspendLayout();
            this.cardJobs.SuspendLayout();
            this.SuspendLayout();

            this.menuStrip1.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.الموظفينToolStripMenuItem
            });
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.menuStrip1.Size = new System.Drawing.Size(860, 32);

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
            this.الموظفينToolStripMenuItem.Text = "شؤون الموظفين والأقسام";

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

            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(23, 107, 91);
            this.headerPanel.Controls.Add(this.lblCurrentUser);
            this.headerPanel.Controls.Add(this.lblTitle);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Size = new System.Drawing.Size(860, 88);

            this.lblTitle.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(24, 14);
            this.lblTitle.Size = new System.Drawing.Size(810, 34);
            this.lblTitle.Text = "نظام إدارة المستشفى - لوحة التحكم وشؤون الموظفين";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblCurrentUser.Font = new System.Drawing.Font("Tahoma", 10F);
            this.lblCurrentUser.ForeColor = System.Drawing.Color.FromArgb(209, 250, 229);
            this.lblCurrentUser.Location = new System.Drawing.Point(24, 52);
            this.lblCurrentUser.Size = new System.Drawing.Size(810, 24);
            this.lblCurrentUser.Text = "المستخدم الحالي: المدير العام";
            this.lblCurrentUser.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // Summary Cards
            this.cardUsers.BackColor = System.Drawing.Color.White;
            this.cardUsers.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardUsers.Location = new System.Drawing.Point(568, 150);
            this.cardUsers.Size = new System.Drawing.Size(250, 115);
            this.cardUsers.Controls.Add(this.lblUsersCount);
            this.cardUsers.Controls.Add(this.lblUsersTitle);

            this.lblUsersCount.Font = new System.Drawing.Font("Tahoma", 26F, System.Drawing.FontStyle.Bold);
            this.lblUsersCount.ForeColor = System.Drawing.Color.FromArgb(23, 107, 91);
            this.lblUsersCount.Location = new System.Drawing.Point(10, 16);
            this.lblUsersCount.Size = new System.Drawing.Size(228, 52);
            this.lblUsersCount.Text = "0";
            this.lblUsersCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblUsersTitle.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.lblUsersTitle.Location = new System.Drawing.Point(10, 74);
            this.lblUsersTitle.Size = new System.Drawing.Size(228, 28);
            this.lblUsersTitle.Text = "إجمالي الموظفين";
            this.lblUsersTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.cardClasses.BackColor = System.Drawing.Color.White;
            this.cardClasses.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardClasses.Location = new System.Drawing.Point(304, 150);
            this.cardClasses.Size = new System.Drawing.Size(250, 115);
            this.cardClasses.Controls.Add(this.lblClassesCount);
            this.cardClasses.Controls.Add(this.lblClassesTitle);

            this.lblClassesCount.Font = new System.Drawing.Font("Tahoma", 26F, System.Drawing.FontStyle.Bold);
            this.lblClassesCount.ForeColor = System.Drawing.Color.FromArgb(23, 107, 91);
            this.lblClassesCount.Location = new System.Drawing.Point(10, 16);
            this.lblClassesCount.Size = new System.Drawing.Size(228, 52);
            this.lblClassesCount.Text = "0";
            this.lblClassesCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblClassesTitle.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.lblClassesTitle.Location = new System.Drawing.Point(10, 74);
            this.lblClassesTitle.Size = new System.Drawing.Size(228, 28);
            this.lblClassesTitle.Text = "إجمالي الأقسام";
            this.lblClassesTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.cardJobs.BackColor = System.Drawing.Color.White;
            this.cardJobs.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardJobs.Location = new System.Drawing.Point(40, 150);
            this.cardJobs.Size = new System.Drawing.Size(250, 115);
            this.cardJobs.Controls.Add(this.lblJobsCount);
            this.cardJobs.Controls.Add(this.lblJobsTitle);

            this.lblJobsCount.Font = new System.Drawing.Font("Tahoma", 26F, System.Drawing.FontStyle.Bold);
            this.lblJobsCount.ForeColor = System.Drawing.Color.FromArgb(23, 107, 91);
            this.lblJobsCount.Location = new System.Drawing.Point(10, 16);
            this.lblJobsCount.Size = new System.Drawing.Size(228, 52);
            this.lblJobsCount.Text = "0";
            this.lblJobsCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblJobsTitle.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.lblJobsTitle.Location = new System.Drawing.Point(10, 74);
            this.lblJobsTitle.Size = new System.Drawing.Size(228, 28);
            this.lblJobsTitle.Text = "إجمالي الوظائف";
            this.lblJobsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // Quick Actions
            this.btnQuickUsers.BackColor = System.Drawing.Color.FromArgb(23, 107, 91);
            this.btnQuickUsers.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.btnQuickUsers.ForeColor = System.Drawing.Color.White;
            this.btnQuickUsers.Location = new System.Drawing.Point(568, 290);
            this.btnQuickUsers.Size = new System.Drawing.Size(250, 56);
            this.btnQuickUsers.Text = "إدارة الموظفين";
            this.btnQuickUsers.UseVisualStyleBackColor = false;
            this.btnQuickUsers.Click += new System.EventHandler(this.اضافةموظفToolStripMenuItem_Click);

            this.btnQuickSearchUsers.BackColor = System.Drawing.Color.White;
            this.btnQuickSearchUsers.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.btnQuickSearchUsers.Location = new System.Drawing.Point(568, 360);
            this.btnQuickSearchUsers.Size = new System.Drawing.Size(250, 56);
            this.btnQuickSearchUsers.Text = "بحث الموظفين";
            this.btnQuickSearchUsers.Click += new System.EventHandler(this.بحثالموظفToolStripMenuItem_Click);

            this.btnQuickClasses.BackColor = System.Drawing.Color.White;
            this.btnQuickClasses.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.btnQuickClasses.Location = new System.Drawing.Point(304, 290);
            this.btnQuickClasses.Size = new System.Drawing.Size(250, 56);
            this.btnQuickClasses.Text = "إدارة الأقسام";
            this.btnQuickClasses.Click += new System.EventHandler(this.اضافةقسمToolStripMenuItem_Click);

            this.btnQuickJobs.BackColor = System.Drawing.Color.White;
            this.btnQuickJobs.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.btnQuickJobs.Location = new System.Drawing.Point(40, 290);
            this.btnQuickJobs.Size = new System.Drawing.Size(250, 56);
            this.btnQuickJobs.Text = "إدارة الوظائف";
            this.btnQuickJobs.Click += new System.EventHandler(this.اضافةوظيفةToolStripMenuItem_Click);

            this.btnLoginSwitch.BackColor = System.Drawing.Color.White;
            this.btnLoginSwitch.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.btnLoginSwitch.Location = new System.Drawing.Point(304, 360);
            this.btnLoginSwitch.Size = new System.Drawing.Size(250, 56);
            this.btnLoginSwitch.Text = "تسجيل الدخول / تبديل المستخدم";
            this.btnLoginSwitch.Click += new System.EventHandler(this.btnLoginSwitch_Click);

            this.btnRefreshStats.BackColor = System.Drawing.Color.White;
            this.btnRefreshStats.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.btnRefreshStats.Location = new System.Drawing.Point(40, 360);
            this.btnRefreshStats.Size = new System.Drawing.Size(250, 56);
            this.btnRefreshStats.Text = "تحديث الإحصائيات";
            this.btnRefreshStats.Click += new System.EventHandler(this.btnRefreshStats_Click);

            this.lblDbStatus.Font = new System.Drawing.Font("Tahoma", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDbStatus.Location = new System.Drawing.Point(40, 445);
            this.lblDbStatus.Size = new System.Drawing.Size(778, 30);
            this.lblDbStatus.Text = "جارٍ التحقق من قاعدة البيانات...";
            this.lblDbStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(242, 244, 247);
            this.ClientSize = new System.Drawing.Size(860, 500);
            this.Controls.Add(this.lblDbStatus);
            this.Controls.Add(this.btnRefreshStats);
            this.Controls.Add(this.btnLoginSwitch);
            this.Controls.Add(this.btnQuickJobs);
            this.Controls.Add(this.btnQuickClasses);
            this.Controls.Add(this.btnQuickSearchUsers);
            this.Controls.Add(this.btnQuickUsers);
            this.Controls.Add(this.cardJobs);
            this.Controls.Add(this.cardClasses);
            this.Controls.Add(this.cardUsers);
            this.Controls.Add(this.headerPanel);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "MainPage";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.MainPage_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.headerPanel.ResumeLayout(false);
            this.cardUsers.ResumeLayout(false);
            this.cardClasses.ResumeLayout(false);
            this.cardJobs.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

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
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblCurrentUser;
        private System.Windows.Forms.Label lblDbStatus;
        private System.Windows.Forms.Panel cardUsers;
        private System.Windows.Forms.Label lblUsersCount;
        private System.Windows.Forms.Label lblUsersTitle;
        private System.Windows.Forms.Panel cardClasses;
        private System.Windows.Forms.Label lblClassesCount;
        private System.Windows.Forms.Label lblClassesTitle;
        private System.Windows.Forms.Panel cardJobs;
        private System.Windows.Forms.Label lblJobsCount;
        private System.Windows.Forms.Label lblJobsTitle;
        private System.Windows.Forms.Button btnQuickUsers;
        private System.Windows.Forms.Button btnQuickSearchUsers;
        private System.Windows.Forms.Button btnQuickClasses;
        private System.Windows.Forms.Button btnQuickJobs;
        private System.Windows.Forms.Button btnLoginSwitch;
        private System.Windows.Forms.Button btnRefreshStats;
    }
}
