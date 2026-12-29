using System;
using System.Data;
using System.Windows.Forms;

namespace Hospital_systemCs
{
    public partial class Users_Search : Form
    {
        private readonly UsersClass _users = new UsersClass();

        public int? SelectedUserId { get; private set; }

        public Users_Search()
        {
            InitializeComponent();
            this.RightToLeft = RightToLeft.Yes;
            this.Text = "بحث الموظفين";
        }

        private void LoadSearchResults()
        {
            DataTable dt = _users.SearchEmployeesData(txt_Search.Text);
            dgv.AutoGenerateColumns = false;
            dgv.DataSource = dt;
            lbl_Count.Text = dt.Rows.Count.ToString();
        }

        private void Users_Search_Load(object sender, EventArgs e)
        {
            try
            {
                LoadSearchResults();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"تعذر تحميل الموظفين: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                MessageBox.Show($"تعذر البحث في الموظفين: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SelectCurrentRow()
        {
            if (dgv.CurrentRow == null)
            {
                return;
            }
            object idVal = dgv.CurrentRow.Cells[0].Value;
            if (idVal != null && int.TryParse(idVal.ToString(), out int userId))
            {
                SelectedUserId = userId;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void dgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == 6)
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
