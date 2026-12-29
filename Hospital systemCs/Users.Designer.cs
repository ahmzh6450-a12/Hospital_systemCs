using System.Drawing;
using System.Windows.Forms;
using Hospital_systemCs.UI;

namespace Hospital_systemCs
{
    partial class Users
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
            this.tabControl1 = new TabControl();
            this.tabPage1 = new TabPage();
            this.tabPage2 = new TabPage();
            this.tabPage3 = new TabPage();
            this.tabPage4 = new TabPage();

            this.UserID = new Label();
            this.UserFullNAmecom = new TextBox();
            this.UserGender = new ComboBox();
            this.UserPhone = new TextBox();
            this.UserAddress = new TextBox();
            this.UserBalance = new TextBox();
            this.UserDOB = new DateTimePicker();
            this.UserAge = new TextBox();
            this.UserClass = new TextBox();
            this.btn_chooseClass = new Button();
            this.IbUserClass = new Label();
            this.UserJob = new TextBox();
            this.btn_chooseJob = new Button();
            this.IbUserJob = new Label();

            this.UserContractMonthSalary = new TextBox();
            this.UserSut = new CheckBox();
            this.UserSutFrom = new DateTimePicker();
            this.UserSutTO = new DateTimePicker();
            this.UserSun = new CheckBox();
            this.UserSunFrom = new DateTimePicker();
            this.UserSunTo = new DateTimePicker();
            this.UserMon = new CheckBox();
            this.UserMonFrom = new DateTimePicker();
            this.UserMonTo = new DateTimePicker();
            this.UserTue = new CheckBox();
            this.UserTueFrom = new DateTimePicker();
            this.UserTueTo = new DateTimePicker();
            this.UserWed = new CheckBox();
            this.UserWedFrom = new DateTimePicker();
            this.UserWedTo = new DateTimePicker();
            this.UserThu = new CheckBox();
            this.UserThuFrom = new DateTimePicker();
            this.UserThuTo = new DateTimePicker();
            this.UserFri = new CheckBox();
            this.UserFriFrom = new DateTimePicker();
            this.UserFriTo = new DateTimePicker();

            this.UserForProgram = new CheckBox();
            this.UserName = new TextBox();
            this.UserPassword = new TextBox();
            this.ck_password = new CheckBox();

            this.textBox1 = new TextBox();
            this.textBox3 = new TextBox();
            this.textBox2 = new TextBox();

            this.dgv = new DataGridView();
            this.Column1 = new DataGridViewTextBoxColumn();
            this.Column2 = new DataGridViewTextBoxColumn();
            this.Column3 = new DataGridViewTextBoxColumn();
            this.Column4 = new DataGridViewButtonColumn();
            this.Column5 = new DataGridViewButtonColumn();

            this.Ibl_count = new Label();
            this.btn_new = new Button();
            this.btn_save = new Button();
            this.btn_update = new Button();
            this.btn_delete = new Button();
            this.btn_search = new Button();
            this.btn_print = new Button();
            this.btn_close = new Button();

            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.tabControl1.SuspendLayout();
            this.SuspendLayout();

            AppTheme.ConfigureForm(this, "إدارة الموظفين", 1040, 720, 920, 640);

            var header = AppTheme.CreateHeaderBanner("إدارة بيانات الموظفين", "البيانات الشخصية · الراتب والدوام · صلاحية الدخول · الإجازات");

            var rootLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(14),
                ColumnCount = 1,
                RowCount = 4
            };
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 252F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));

            // Tabs
            this.tabControl1.Dock = DockStyle.Fill;
            this.tabControl1.Font = AppTheme.LabelBoldFont;
            this.tabControl1.RightToLeft = RightToLeft.Yes;
            this.tabControl1.RightToLeftLayout = true;
            this.tabControl1.Controls.AddRange(new TabPage[] {
                this.tabPage1, this.tabPage2, this.tabPage3, this.tabPage4
            });

            BuildPersonalTab();
            BuildScheduleTab();
            BuildAccountTab();
            BuildVacationTab();

            // Grid Card
            var gridCard = AppTheme.CreateCardPanel(new Padding(8));
            AppTheme.StyleGrid(this.dgv);
            this.dgv.Dock = DockStyle.Fill;

            this.Column1.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            this.Column1.DataPropertyName = "UserID";
            this.Column1.HeaderText = "كود الموظف";
            this.Column1.FillWeight = 15F;

            this.Column2.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            this.Column2.DataPropertyName = "UserFullName";
            this.Column2.HeaderText = "اسم الموظف";
            this.Column2.FillWeight = 40F;

            this.Column3.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            this.Column3.DataPropertyName = "UserGender";
            this.Column3.HeaderText = "النوع";
            this.Column3.FillWeight = 15F;

            this.Column4.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            this.Column4.HeaderText = "عرض";
            this.Column4.Text = "عرض";
            this.Column4.UseColumnTextForButtonValue = true;
            this.Column4.FillWeight = 15F;

            this.Column5.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            this.Column5.HeaderText = "طباعة";
            this.Column5.Text = "طباعة";
            this.Column5.UseColumnTextForButtonValue = true;
            this.Column5.FillWeight = 15F;

            this.dgv.Columns.AddRange(new DataGridViewColumn[] {
                this.Column1, this.Column2, this.Column3, this.Column4, this.Column5
            });
            this.dgv.CellContentClick += new DataGridViewCellEventHandler(this.dgv_CellContentClick);
            gridCard.Controls.Add(this.dgv);

            // Count Footer
            var countBar = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight
            };
            var lblCountCaption = new Label
            {
                Text = "عدد السجلات:",
                Font = AppTheme.LabelBoldFont,
                AutoSize = true,
                Padding = new Padding(4, 6, 4, 2)
            };
            this.Ibl_count.Text = "0";
            this.Ibl_count.Font = AppTheme.SectionFont;
            this.Ibl_count.ForeColor = AppTheme.AccentPrimary;
            this.Ibl_count.AutoSize = true;
            this.Ibl_count.Padding = new Padding(8, 5, 8, 2);
            countBar.Controls.Add(lblCountCaption);
            countBar.Controls.Add(this.Ibl_count);

            // Bottom Action Bar
            var actionBar = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 7,
                RowCount = 1
            };
            for (int i = 0; i < 7; i++)
            {
                actionBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.28F));
            }

            ConfigureActionButton(this.btn_new, "جديد", AppTheme.StyleSecondaryButton, this.btn_new_Click);
            ConfigureActionButton(this.btn_save, "حفظ", AppTheme.StylePrimaryButton, this.btn_save_Click);
            ConfigureActionButton(this.btn_update, "تعديل", AppTheme.StyleSecondaryButton, this.btn_update_Click);
            ConfigureActionButton(this.btn_delete, "حذف", AppTheme.StyleDangerButton, this.btn_delete_Click);
            ConfigureActionButton(this.btn_search, "بحث", AppTheme.StyleSecondaryButton, this.btn_search_Click);
            ConfigureActionButton(this.btn_print, "طباعة", AppTheme.StyleSecondaryButton, this.btn_print_Click);
            ConfigureActionButton(this.btn_close, "إغلاق", AppTheme.StyleSecondaryButton, this.btn_close_Click);

            actionBar.Controls.Add(this.btn_new, 0, 0);
            actionBar.Controls.Add(this.btn_save, 1, 0);
            actionBar.Controls.Add(this.btn_update, 2, 0);
            actionBar.Controls.Add(this.btn_delete, 3, 0);
            actionBar.Controls.Add(this.btn_search, 4, 0);
            actionBar.Controls.Add(this.btn_print, 5, 0);
            actionBar.Controls.Add(this.btn_close, 6, 0);

            rootLayout.Controls.Add(this.tabControl1, 0, 0);
            rootLayout.Controls.Add(gridCard, 0, 1);
            rootLayout.Controls.Add(countBar, 0, 2);
            rootLayout.Controls.Add(actionBar, 0, 3);

            this.Controls.Add(rootLayout);
            this.Controls.Add(header);
            this.Name = "Users";
            this.Load += new System.EventHandler(this.Users_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.tabControl1.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private void BuildPersonalTab()
        {
            this.tabPage1.Text = "البيانات الشخصية";
            this.tabPage1.BackColor = AppTheme.CardSurface;
            this.tabPage1.Padding = new Padding(12);

            var grid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 6,
                RowCount = 4
            };
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100F));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 95F));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 95F));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));

            for (int r = 0; r < 4; r++)
            {
                grid.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            }

            // Row 0: ID & Full Name
            this.UserID.BackColor = AppTheme.InputReadOnly;
            this.UserID.BorderStyle = BorderStyle.FixedSingle;
            this.UserID.Font = AppTheme.LabelBoldFont;
            this.UserID.Dock = DockStyle.Fill;
            this.UserID.Margin = new Padding(4, 6, 4, 6);
            this.UserID.TextAlign = ContentAlignment.MiddleCenter;

            AppTheme.StyleTextBox(this.UserFullNAmecom);
            this.UserFullNAmecom.Dock = DockStyle.Fill;
            this.UserFullNAmecom.Margin = new Padding(4, 6, 4, 6);

            grid.Controls.Add(MakeFieldLabel("مسلسل"), 0, 0);
            grid.Controls.Add(this.UserID, 1, 0);
            grid.Controls.Add(MakeFieldLabel("اسم الموظف"), 2, 0);
            grid.Controls.Add(this.UserFullNAmecom, 3, 0);
            grid.SetColumnSpan(this.UserFullNAmecom, 3);

            // Row 1: Gender, Phone, Address
            this.UserGender.DropDownStyle = ComboBoxStyle.DropDownList;
            this.UserGender.Font = AppTheme.BodyFont;
            this.UserGender.Items.AddRange(new object[] { "ذكر", "أنثى" });
            this.UserGender.Dock = DockStyle.Fill;
            this.UserGender.Margin = new Padding(4, 6, 4, 6);

            AppTheme.StyleTextBox(this.UserPhone);
            this.UserPhone.Dock = DockStyle.Fill;
            this.UserPhone.Margin = new Padding(4, 6, 4, 6);

            AppTheme.StyleTextBox(this.UserAddress);
            this.UserAddress.Dock = DockStyle.Fill;
            this.UserAddress.Margin = new Padding(4, 6, 4, 6);

            grid.Controls.Add(MakeFieldLabel("النوع"), 0, 1);
            grid.Controls.Add(this.UserGender, 1, 1);
            grid.Controls.Add(MakeFieldLabel("الهاتف"), 2, 1);
            grid.Controls.Add(this.UserPhone, 3, 1);
            grid.Controls.Add(MakeFieldLabel("العنوان"), 4, 1);
            grid.Controls.Add(this.UserAddress, 5, 1);

            // Row 2: Balance, DOB, Age
            AppTheme.StyleTextBox(this.UserBalance);
            this.UserBalance.Dock = DockStyle.Fill;
            this.UserBalance.Margin = new Padding(4, 6, 4, 6);

            this.UserDOB.Format = DateTimePickerFormat.Short;
            this.UserDOB.Font = AppTheme.BodyFont;
            this.UserDOB.Dock = DockStyle.Fill;
            this.UserDOB.Margin = new Padding(4, 6, 4, 6);
            this.UserDOB.ValueChanged += new System.EventHandler(this.UserDOB_ValueChanged);

            AppTheme.StyleTextBox(this.UserAge, readOnly: true);
            this.UserAge.Dock = DockStyle.Fill;
            this.UserAge.Margin = new Padding(4, 6, 4, 6);

            grid.Controls.Add(MakeFieldLabel("الرصيد الحالي"), 0, 2);
            grid.Controls.Add(this.UserBalance, 1, 2);
            grid.Controls.Add(MakeFieldLabel("تاريخ الميلاد"), 2, 2);
            grid.Controls.Add(this.UserDOB, 3, 2);
            grid.Controls.Add(MakeFieldLabel("العمر"), 4, 2);
            grid.Controls.Add(this.UserAge, 5, 2);

            // Row 3: Department & Job Pickers
            this.IbUserClass.Text = "القسم التابع ↗";
            this.IbUserClass.Font = AppTheme.LabelBoldFont;
            this.IbUserClass.ForeColor = AppTheme.AccentPrimary;
            this.IbUserClass.Cursor = Cursors.Hand;
            this.IbUserClass.Dock = DockStyle.Fill;
            this.IbUserClass.TextAlign = ContentAlignment.MiddleRight;
            this.IbUserClass.Click += new System.EventHandler(this.IbUserClass_Click);

            var classPickerBox = BuildPickerField(this.UserClass, this.btn_chooseClass, this.btn_chooseClass_Click);

            this.IbUserJob.Text = "الوظيفة ↗";
            this.IbUserJob.Font = AppTheme.LabelBoldFont;
            this.IbUserJob.ForeColor = AppTheme.AccentPrimary;
            this.IbUserJob.Cursor = Cursors.Hand;
            this.IbUserJob.Dock = DockStyle.Fill;
            this.IbUserJob.TextAlign = ContentAlignment.MiddleRight;
            this.IbUserJob.Click += new System.EventHandler(this.IbUserJob_Click);

            var jobPickerBox = BuildPickerField(this.UserJob, this.btn_chooseJob, this.btn_chooseJob_Click);

            grid.Controls.Add(this.IbUserClass, 0, 3);
            grid.Controls.Add(classPickerBox, 1, 3);
            grid.SetColumnSpan(classPickerBox, 2);
            grid.Controls.Add(this.IbUserJob, 3, 3);
            grid.Controls.Add(jobPickerBox, 4, 3);
            grid.SetColumnSpan(jobPickerBox, 2);

            this.tabPage1.Controls.Add(grid);
        }

        private static Panel BuildPickerField(TextBox textBox, Button button, System.EventHandler onClick)
        {
            var holder = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Margin = new Padding(0)
            };
            holder.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            holder.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 82F));

            AppTheme.StyleTextBox(textBox, readOnly: true);
            textBox.Dock = DockStyle.Fill;
            textBox.Margin = new Padding(4, 6, 4, 6);

            button.Text = "اختيار...";
            AppTheme.StyleSecondaryButton(button, 26);
            button.MinimumSize = new Size(74, 26);
            button.Dock = DockStyle.Fill;
            button.Margin = new Padding(2, 5, 4, 5);
            button.Click += onClick;

            holder.Controls.Add(textBox, 0, 0);
            holder.Controls.Add(button, 1, 0);
            return holder;
        }

        private void BuildScheduleTab()
        {
            this.tabPage2.Text = "الراتب ومواعيد العمل";
            this.tabPage2.BackColor = AppTheme.CardSurface;
            this.tabPage2.Padding = new Padding(12);

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2
            };
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));

            var daysGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 8,
                RowCount = 3
            };
            daysGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));
            for (int c = 1; c < 8; c++)
            {
                daysGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.28F));
            }
            daysGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 32F));
            daysGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 34F));
            daysGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 34F));

            daysGrid.Controls.Add(MakeFieldLabel("اليوم"), 0, 0);
            daysGrid.Controls.Add(MakeFieldLabel("من الساعة"), 0, 1);
            daysGrid.Controls.Add(MakeFieldLabel("حتى الساعة"), 0, 2);

            AddScheduleColumn(daysGrid, 1, "السبت", this.UserSut, this.UserSutFrom, this.UserSutTO);
            AddScheduleColumn(daysGrid, 2, "الأحد", this.UserSun, this.UserSunFrom, this.UserSunTo);
            AddScheduleColumn(daysGrid, 3, "الاثنين", this.UserMon, this.UserMonFrom, this.UserMonTo);
            AddScheduleColumn(daysGrid, 4, "الثلاثاء", this.UserTue, this.UserTueFrom, this.UserTueTo);
            AddScheduleColumn(daysGrid, 5, "الأربعاء", this.UserWed, this.UserWedFrom, this.UserWedTo);
            AddScheduleColumn(daysGrid, 6, "الخميس", this.UserThu, this.UserThuFrom, this.UserThuTo);
            AddScheduleColumn(daysGrid, 7, "الجمعة", this.UserFri, this.UserFriFrom, this.UserFriTo);

            var salaryRow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                Padding = new Padding(0, 6, 0, 0)
            };
            var lblSalary = new Label
            {
                Text = "الراتب الشهري:",
                Font = AppTheme.LabelBoldFont,
                AutoSize = true,
                Padding = new Padding(4, 6, 8, 2)
            };
            AppTheme.StyleTextBox(this.UserContractMonthSalary);
            this.UserContractMonthSalary.Width = 180;
            salaryRow.Controls.Add(lblSalary);
            salaryRow.Controls.Add(this.UserContractMonthSalary);

            layout.Controls.Add(daysGrid, 0, 0);
            layout.Controls.Add(salaryRow, 0, 1);
            this.tabPage2.Controls.Add(layout);
        }

        private static void AddScheduleColumn(
            TableLayoutPanel table, int colIndex, string dayText,
            CheckBox chk, DateTimePicker fromPicker, DateTimePicker toPicker)
        {
            chk.Text = dayText;
            chk.Font = AppTheme.LabelBoldFont;
            chk.Dock = DockStyle.Fill;
            chk.CheckAlign = ContentAlignment.MiddleLeft;

            fromPicker.Format = DateTimePickerFormat.Time;
            fromPicker.ShowUpDown = true;
            fromPicker.Font = AppTheme.BodyFont;
            fromPicker.Dock = DockStyle.Fill;
            fromPicker.Margin = new Padding(3, 5, 3, 5);

            toPicker.Format = DateTimePickerFormat.Time;
            toPicker.ShowUpDown = true;
            toPicker.Font = AppTheme.BodyFont;
            toPicker.Dock = DockStyle.Fill;
            toPicker.Margin = new Padding(3, 5, 3, 5);

            table.Controls.Add(chk, colIndex, 0);
            table.Controls.Add(fromPicker, colIndex, 1);
            table.Controls.Add(toPicker, colIndex, 2);
        }

        private void BuildAccountTab()
        {
            this.tabPage3.Text = "صلاحية الدخول للبرنامج";
            this.tabPage3.BackColor = AppTheme.CardSurface;
            this.tabPage3.Padding = new Padding(20);

            var grid = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 145,
                ColumnCount = 3,
                RowCount = 3
            };
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 260F));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));

            this.UserForProgram.Text = "تفعيل دخول الموظف إلى البرنامج";
            this.UserForProgram.Font = AppTheme.LabelBoldFont;
            this.UserForProgram.Dock = DockStyle.Fill;
            this.UserForProgram.CheckedChanged += new System.EventHandler(this.UserForProgram_CheckedChanged);
            grid.Controls.Add(this.UserForProgram, 0, 0);
            grid.SetColumnSpan(this.UserForProgram, 2);

            AppTheme.StyleTextBox(this.UserName);
            this.UserName.Enabled = false;
            this.UserName.Dock = DockStyle.Fill;
            this.UserName.Margin = new Padding(4, 7, 4, 7);

            AppTheme.StyleTextBox(this.UserPassword);
            this.UserPassword.Enabled = false;
            this.UserPassword.UseSystemPasswordChar = true;
            this.UserPassword.Dock = DockStyle.Fill;
            this.UserPassword.Margin = new Padding(4, 7, 4, 7);

            this.ck_password.Text = "إظهار كلمة المرور";
            this.ck_password.Font = AppTheme.BodyFont;
            this.ck_password.Dock = DockStyle.Fill;
            this.ck_password.Margin = new Padding(10, 4, 4, 4);
            this.ck_password.CheckedChanged += new System.EventHandler(this.ck_password_CheckedChanged);

            grid.Controls.Add(MakeFieldLabel("اسم المستخدم"), 0, 1);
            grid.Controls.Add(this.UserName, 1, 1);
            grid.Controls.Add(MakeFieldLabel("كلمة المرور"), 0, 2);
            grid.Controls.Add(this.UserPassword, 1, 2);
            grid.Controls.Add(this.ck_password, 2, 2);

            this.tabPage3.Controls.Add(grid);
        }

        private void BuildVacationTab()
        {
            this.tabPage4.Text = "الإجازات";
            this.tabPage4.BackColor = AppTheme.CardSurface;
            this.tabPage4.Padding = new Padding(20);

            var grid = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 140,
                ColumnCount = 2,
                RowCount = 3
            };
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180F));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 200F));
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));

            AppTheme.StyleTextBox(this.textBox1);
            this.textBox1.Text = "21";
            this.textBox1.TextAlign = HorizontalAlignment.Center;
            this.textBox1.Dock = DockStyle.Fill;
            this.textBox1.Margin = new Padding(4, 6, 4, 6);
            this.textBox1.TextChanged += new System.EventHandler(this.VacationBalance_TextChanged);

            AppTheme.StyleTextBox(this.textBox3);
            this.textBox3.Text = "7";
            this.textBox3.TextAlign = HorizontalAlignment.Center;
            this.textBox3.Dock = DockStyle.Fill;
            this.textBox3.Margin = new Padding(4, 6, 4, 6);
            this.textBox3.TextChanged += new System.EventHandler(this.VacationBalance_TextChanged);

            AppTheme.StyleTextBox(this.textBox2, readOnly: true);
            this.textBox2.Text = "28";
            this.textBox2.Font = AppTheme.LabelBoldFont;
            this.textBox2.TextAlign = HorizontalAlignment.Center;
            this.textBox2.Dock = DockStyle.Fill;
            this.textBox2.Margin = new Padding(4, 6, 4, 6);

            grid.Controls.Add(MakeFieldLabel("رصيد الإجازات الاعتيادية"), 0, 0);
            grid.Controls.Add(this.textBox1, 1, 0);
            grid.Controls.Add(MakeFieldLabel("رصيد الإجازات العارضة"), 0, 1);
            grid.Controls.Add(this.textBox3, 1, 1);
            grid.Controls.Add(MakeFieldLabel("إجمالي الرصيد"), 0, 2);
            grid.Controls.Add(this.textBox2, 1, 2);

            this.tabPage4.Controls.Add(grid);
        }

        private static Label MakeFieldLabel(string text)
        {
            return new Label
            {
                Text = text,
                Font = AppTheme.LabelBoldFont,
                ForeColor = AppTheme.TextPrimary,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight
            };
        }

        private static void ConfigureActionButton(Button btn, string text, System.Action<Button, int> styleFn, System.EventHandler onClick)
        {
            btn.Text = text;
            btn.Dock = DockStyle.Fill;
            btn.Margin = new Padding(4, 4, 4, 0);
            styleFn(btn, 40);
            btn.Click += onClick;
        }

        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private TabPage tabPage3;
        private TabPage tabPage4;
        private Label UserID;
        private ComboBox UserGender;
        private Button btn_chooseJob;
        private TextBox UserJob;
        private Label IbUserJob;
        private Button btn_chooseClass;
        private TextBox UserClass;
        private Label IbUserClass;
        private TextBox UserAge;
        private TextBox UserBalance;
        private TextBox UserAddress;
        private TextBox UserPhone;
        private TextBox UserFullNAmecom;
        private DataGridView dgv;
        private Label Ibl_count;
        private Button btn_new;
        private Button btn_save;
        private Button btn_update;
        private Button btn_delete;
        private Button btn_search;
        private Button btn_print;
        private Button btn_close;
        private TextBox UserContractMonthSalary;
        private DateTimePicker UserFriTo;
        private DateTimePicker UserFriFrom;
        private DateTimePicker UserThuTo;
        private DateTimePicker UserThuFrom;
        private DateTimePicker UserWedTo;
        private DateTimePicker UserWedFrom;
        private DateTimePicker UserTueTo;
        private DateTimePicker UserTueFrom;
        private DateTimePicker UserMonTo;
        private DateTimePicker UserMonFrom;
        private DateTimePicker UserSunTo;
        private DateTimePicker UserSunFrom;
        private DateTimePicker UserSutTO;
        private DateTimePicker UserSutFrom;
        private CheckBox UserFri;
        private CheckBox UserThu;
        private CheckBox UserWed;
        private CheckBox UserTue;
        private CheckBox UserMon;
        private CheckBox UserSun;
        private CheckBox UserSut;
        private CheckBox ck_password;
        private TextBox UserPassword;
        private TextBox UserName;
        private CheckBox UserForProgram;
        private TextBox textBox3;
        private TextBox textBox2;
        private TextBox textBox1;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewButtonColumn Column4;
        private DataGridViewButtonColumn Column5;
        private DateTimePicker UserDOB;
    }
}
