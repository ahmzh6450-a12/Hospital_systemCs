using System;
using System.Windows.Forms;

namespace Hospital_systemCs
{
    public partial class Classes : Form
    {
        private readonly GeneralClass _gen = new GeneralClass();
        private readonly UsersClass _cls = new UsersClass();

        public Classes()
        {
            InitializeComponent();
            this.RightToLeft = RightToLeft.Yes;
            this.Text = "إدارة الأقسام";
        }

        private void label4_Click(object sender, EventArgs e)
        {
        }

        private void RefreshGrid()
        {
            _gen.LoadTable("Classes", "ClassState", dgv2);
        }

        private void Classes_Load(object sender, EventArgs e)
        {
            try
            {
                RefreshGrid();
                _cls.ClearClassesTools(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"تعذر تحميل الأقسام: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_New_Click(object sender, EventArgs e)
        {
            _cls.ClearClassesTools(this);
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            try
            {
                _cls.SaveUpdateClasses(this);
                RefreshGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"تعذر حفظ القسم: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            try
            {
                _cls.DeleteClasses(this);
                RefreshGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"تعذر حذف القسم: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgv2_Click(object sender, EventArgs e)
        {
            _cls.ShowDataClasses(this);
        }
    }
}
