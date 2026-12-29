using System;
using System.Windows.Forms;
using Hospital_systemCs.UI;

namespace Hospital_systemCs
{
    public partial class MainPage : Form
    {
        private readonly GeneralClass _gen = new GeneralClass();

        public MainPage()
        {
            InitializeComponent();
        }

        private void MainPage_Load(object sender, EventArgs e)
        {
            RefreshDashboardStats();
        }

        public void RefreshDashboardStats()
        {
            lblCurrentUser.Text = $"المستخدم الحالي: {ConnClass.CurrentUserName}";
            try
            {
                var (users, classes, jobs) = _gen.GetDashboardStats();
                lblUsersCount.Text = users.ToString();
                lblClassesCount.Text = classes.ToString();
                lblJobsCount.Text = jobs.ToString();
                lblDbStatus.Text = $"متصل بقاعدة البيانات ({ConnClass.GetDatabaseName()})";
                lblDbStatus.ForeColor = AppTheme.Success;
            }
            catch (Exception ex)
            {
                lblDbStatus.Text = $"تعذر الاتصال بقاعدة البيانات: {ex.Message}";
                lblDbStatus.ForeColor = AppTheme.Danger;
            }
        }

        private void OpenUsersForm(int? userId = null)
        {
            using (var form = userId.HasValue ? new Users(userId.Value) : new Users())
            {
                form.ShowDialog(this);
            }
            RefreshDashboardStats();
        }

        private void اضافةموظفToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenUsersForm();
        }

        private void بحثالموظفToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var search = new Users_Search())
            {
                if (search.ShowDialog(this) == DialogResult.OK && search.SelectedUserId.HasValue)
                {
                    OpenUsersForm(search.SelectedUserId.Value);
                }
            }
        }

        private void اضافةقسمToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var xx = new Classes())
            {
                xx.ShowDialog(this);
            }
            RefreshDashboardStats();
        }

        private void بحثالاقسامToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var xx = new Classes_Search())
            {
                xx.ShowDialog(this);
            }
        }

        private void اضافةوظيفةToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var xx = new Jobs())
            {
                xx.ShowDialog(this);
            }
            RefreshDashboardStats();
        }

        private void بحثالوظائفToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var xx = new Jobs_Search())
            {
                xx.ShowDialog(this);
            }
        }

        private void btnLoginSwitch_Click(object sender, EventArgs e)
        {
            using (var login = new LoginForm())
            {
                if (login.ShowDialog(this) == DialogResult.OK)
                {
                    RefreshDashboardStats();
                }
            }
        }

        private void btnRefreshStats_Click(object sender, EventArgs e)
        {
            RefreshDashboardStats();
        }
    }
}
