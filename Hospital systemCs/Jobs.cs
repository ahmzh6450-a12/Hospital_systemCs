using System;
using System.Data;
using System.Windows.Forms;

namespace Hospital_systemCs
{
    public partial class Jobs : Form
    {
        private readonly GeneralClass _gen = new GeneralClass();
        private readonly UsersClass _cls = new UsersClass();

        public Jobs()
        {
            InitializeComponent();
            this.RightToLeft = RightToLeft.Yes;
            this.Text = "إدارة الوظائف";
        }

        private void ClearTools()
        {
            JobID.Text = _gen.GetNewID("JobID", "Jobs").ToString();
            JobName.Text = string.Empty;
            JobName.Focus();
        }

        private void RefreshGrid()
        {
            _gen.LoadTable("Jobs", "JobState", dgvJobs);
        }

        private void Jobs_Load(object sender, EventArgs e)
        {
            try
            {
                RefreshGrid();
                ClearTools();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"تعذر تحميل الوظائف: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_New_Click(object sender, EventArgs e)
        {
            ClearTools();
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(JobID.Text, out int jobId))
            {
                MessageBox.Show("رقم الوظيفة غير صالح.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                if (_cls.SaveOrUpdateJob(jobId, JobName.Text, out string msg))
                {
                    MessageBox.Show(msg, "تم", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshGrid();
                    ClearTools();
                }
                else
                {
                    MessageBox.Show(msg, "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"تعذر حفظ الوظيفة: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(JobID.Text, out int jobId))
            {
                return;
            }
            if (MessageBox.Show("هل تريد حذف هذه الوظيفة؟", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }
            try
            {
                if (_cls.DeleteJobById(jobId, out string msg))
                {
                    MessageBox.Show(msg, "تم", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshGrid();
                    ClearTools();
                }
                else
                {
                    MessageBox.Show(msg, "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"تعذر حذف الوظيفة: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvJobs_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvJobs.CurrentRow == null)
            {
                return;
            }
            object rawId = dgvJobs.CurrentRow.Cells[0].Value;
            if (rawId == null || !int.TryParse(rawId.ToString(), out int jobId))
            {
                return;
            }
            DataTable dt = _cls.GetJobById(jobId);
            if (dt.Rows.Count > 0)
            {
                JobID.Text = dt.Rows[0]["JobID"].ToString();
                JobName.Text = dt.Rows[0]["JobName"].ToString();
            }
        }
    }
}
