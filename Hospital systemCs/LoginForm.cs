using System;
using System.Windows.Forms;

namespace Hospital_systemCs
{
    public partial class LoginForm : Form
    {
        private readonly UsersClass _users = new UsersClass();

        public LoginForm()
        {
            InitializeComponent();
            this.RightToLeft = RightToLeft.Yes;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                if (_users.AuthenticateProgramUser(txtUsername.Text, txtPassword.Text, out int userId, out string fullName))
                {
                    ConnClass.CurrentUserId = userId;
                    ConnClass.CurrentUserName = fullName;
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("اسم المستخدم أو كلمة المرور غير صحيحة.", "فشل تسجيل الدخول", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"تعذر التحقق من بيانات الدخول: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
