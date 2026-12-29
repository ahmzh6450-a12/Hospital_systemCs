using System;
using System.Data;
using System.Windows.Forms;

namespace Hospital_systemCs
{
    public partial class Jobs_Search : Form
    {
        private readonly UsersClass _cls = new UsersClass();

        public int? SelectedJobId { get; private set; }
        public string SelectedJobName { get; private set; }

        public Jobs_Search()
        {
            InitializeComponent();
            this.RightToLeft = RightToLeft.Yes;
            this.Text = "بحث الوظائف";
        }

        private void LoadSearchResults()
        {
            DataTable dt = _cls.SearchJobsData(txt_Search.Text);
            dgv.AutoGenerateColumns = false;
            dgv.DataSource = dt;
            lbl_Count.Text = dt.Rows.Count.ToString();
        }

        private void Jobs_Search_Load(object sender, EventArgs e)
        {
            try
            {
                LoadSearchResults();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"تعذر تحميل الوظائف: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txt_Search_TextChanged(object sender, EventArgs e)
        {
            try
            {
                LoadSearchResults();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"تعذر البحث في الوظائف: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SelectCurrentRow()
        {
            if (dgv.CurrentRow == null)
            {
                return;
            }
            object idVal = dgv.CurrentRow.Cells[0].Value;
            object nameVal = dgv.CurrentRow.Cells[1].Value;
            if (idVal != null && int.TryParse(idVal.ToString(), out int id))
            {
                SelectedJobId = id;
                SelectedJobName = nameVal?.ToString() ?? string.Empty;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void dgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == 2)
            {
                SelectCurrentRow();
            }
        }

        private void dgv_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                SelectCurrentRow();
            }
        }
    }
}
