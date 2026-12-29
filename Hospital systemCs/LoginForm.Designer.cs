using Hospital_systemCs.UI;

namespace Hospital_systemCs
{
    partial class LoginForm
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
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnLogin = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();

            AppTheme.ConfigureForm(this, "تسجيل الدخول", 420, 285, 420, 285);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            var header = AppTheme.CreateHeaderBanner("تسجيل دخول مستخدم البرنامج");

            var container = new System.Windows.Forms.TableLayoutPanel
            {
                Dock = System.Windows.Forms.DockStyle.Fill,
                Padding = new System.Windows.Forms.Padding(20, 16, 20, 16),
                ColumnCount = 2,
                RowCount = 4
            };
            container.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            container.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            container.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            container.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            container.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            container.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));

            var lblUser = new System.Windows.Forms.Label
            {
                Text = "اسم المستخدم",
                Font = AppTheme.LabelBoldFont,
                Dock = System.Windows.Forms.DockStyle.Fill,
                TextAlign = System.Drawing.ContentAlignment.MiddleRight
            };
            AppTheme.StyleTextBox(this.txtUsername);
            this.txtUsername.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtUsername.Margin = new System.Windows.Forms.Padding(0, 6, 0, 6);

            var lblPass = new System.Windows.Forms.Label
            {
                Text = "كلمة المرور",
                Font = AppTheme.LabelBoldFont,
                Dock = System.Windows.Forms.DockStyle.Fill,
                TextAlign = System.Drawing.ContentAlignment.MiddleRight
            };
            AppTheme.StyleTextBox(this.txtPassword);
            this.txtPassword.UseSystemPasswordChar = true;
            this.txtPassword.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtPassword.Margin = new System.Windows.Forms.Padding(0, 6, 0, 6);

            var lblHint = new System.Windows.Forms.Label
            {
                Text = "الحساب الافتراضي: admin / admin123",
                ForeColor = AppTheme.TextMuted,
                Font = AppTheme.SubtitleFont,
                Dock = System.Windows.Forms.DockStyle.Fill,
                TextAlign = System.Drawing.ContentAlignment.MiddleRight
            };

            var actions = new System.Windows.Forms.FlowLayoutPanel
            {
                Dock = System.Windows.Forms.DockStyle.Fill,
                FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight,
                Padding = new System.Windows.Forms.Padding(0, 10, 0, 0)
            };

            this.btnLogin.Text = "دخول";
            this.btnLogin.Size = new System.Drawing.Size(140, 40);
            AppTheme.StylePrimaryButton(this.btnLogin);
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);

            this.btnCancel.Text = "إلغاء";
            this.btnCancel.Size = new System.Drawing.Size(120, 40);
            AppTheme.StyleSecondaryButton(this.btnCancel);
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            actions.Controls.Add(this.btnLogin);
            actions.Controls.Add(this.btnCancel);

            container.Controls.Add(lblUser, 0, 0);
            container.Controls.Add(this.txtUsername, 1, 0);
            container.Controls.Add(lblPass, 0, 1);
            container.Controls.Add(this.txtPassword, 1, 1);
            container.Controls.Add(lblHint, 0, 2);
            container.SetColumnSpan(lblHint, 2);
            container.Controls.Add(actions, 0, 3);
            container.SetColumnSpan(actions, 2);

            this.AcceptButton = this.btnLogin;
            this.Controls.Add(container);
            this.Controls.Add(header);
            this.Name = "LoginForm";
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Button btnCancel;
    }
}
