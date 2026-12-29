using System;
using System.Data;
using System.Windows.Forms;

namespace Hospital_systemCs
{
    public partial class Classes_Search : Form
    {
        private readonly UsersClass _cls = new UsersClass();

        public int? SelectedClassId { get; private set; }
        public string SelectedClassName { get; private set; }

        public Classes_Search()
        {
            InitializeComponent();
            this.RightToLeft = RightToLeft.Yes;
            this.Text = "بحث الأقسام";
            dgv.CellContentClick += dgv_CellContentClick;
            dgv.CellDoubleClick += dgv_CellDoubleClick;
        }

        private void LoadSearchResults()
        {
            DataTable dt = _cls.SearchClassesData(txt_Search.Text);
            dgv.AutoGenerateColumns = false;
            dgv.DataSource = dt;
            lbl_Count.Text = dt.Rows.Count.ToString();
        }

        private void Classes_Search_Load(object sender, EventArgs e)
        {
            try
            {
                LoadSearchResults();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"تعذر تحميل الأقسام: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                MessageBox.Show($"تعذر البحث في الأقسام: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                SelectedClassId = id;
                SelectedClassName = nameVal?.ToString() ?? string.Empty;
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
