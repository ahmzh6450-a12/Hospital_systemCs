using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.Windows.Forms;

namespace Hospital_systemCs
{
    public partial class Users : Form
    {
        private readonly GeneralClass _gen = new GeneralClass();
        private readonly UsersClass _users = new UsersClass();
        private int? _selectedClassId;
        private int? _selectedJobId;
        private int? _initialUserIdToLoad;

        public Users()
        {
            InitializeComponent();
            this.RightToLeft = RightToLeft.Yes;
        }

        public Users(int userIdToLoad) : this()
        {
            _initialUserIdToLoad = userIdToLoad;
        }

        public void CalculateAge()
        {
            UserAge.Text = GeneralClass.FormatAgeArabic(UserDOB.Value, DateTime.Now);
        }

        private void RefreshGrid()
        {
            _gen.LoadTable("Users", "UserState", dgv);
            Ibl_count.Text = dgv.Rows.Count.ToString();
        }

        private void ClearForm()
        {
            UserID.Text = _gen.GetNewID("UserID", "Users").ToString();
            UserFullNAmecom.Text = string.Empty;
            UserGender.SelectedIndex = UserGender.Items.Count > 0 ? 0 : -1;
            UserPhone.Text = string.Empty;
            UserAddress.Text = string.Empty;
            UserBalance.Text = "0";
            UserDOB.Value = new DateTime(1995, 1, 1);
            CalculateAge();

            _selectedClassId = null;
            UserClass.Text = string.Empty;
            _selectedJobId = null;
            UserJob.Text = string.Empty;
            UserContractMonthSalary.Text = "0";

            SetDayControls(UserSut, UserSutFrom, UserSutTO, true, "08:00 AM", "04:00 PM");
            SetDayControls(UserSun, UserSunFrom, UserSunTo, true, "08:00 AM", "04:00 PM");
            SetDayControls(UserMon, UserMonFrom, UserMonTo, true, "08:00 AM", "04:00 PM");
            SetDayControls(UserTue, UserTueFrom, UserTueTo, true, "08:00 AM", "04:00 PM");
            SetDayControls(UserWed, UserWedFrom, UserWedTo, true, "08:00 AM", "04:00 PM");
            SetDayControls(UserThu, UserThuFrom, UserThuTo, true, "08:00 AM", "04:00 PM");
            SetDayControls(UserFri, UserFriFrom, UserFriTo, false, "08:00 AM", "04:00 PM");

            UserForProgram.Checked = false;
            UserName.Text = string.Empty;
            UserPassword.Text = string.Empty;
            ck_password.Checked = false;

            textBox1.Text = "21";
            textBox3.Text = "7";
            UpdateVacationTotal();

            UserFullNAmecom.Focus();
        }

        private static void SetDayControls(
            CheckBox chk, DateTimePicker fromPicker, DateTimePicker toPicker,
            bool enabled, string fromTime, string toTime)
        {
            chk.Checked = enabled;
            fromPicker.Value = ParseTimeOrDefault(fromTime, 8);
            toPicker.Value = ParseTimeOrDefault(toTime, 16);
        }

        private static DateTime ParseTimeOrDefault(string raw, int defaultHour)
        {
            if (DateTime.TryParse(raw, CultureInfo.InvariantCulture, DateTimeStyles.NoCurrentDateDefault, out DateTime parsed))
            {
                return DateTime.Today.Add(parsed.TimeOfDay);
            }
            return DateTime.Today.AddHours(defaultHour);
        }

        private bool TryBuildEmployeeFromForm(out EmployeeRecord record)
        {
            record = null;
            if (!int.TryParse(UserID.Text, out int userId))
            {
                MessageBox.Show("رقم الموظف غير صالح.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!decimal.TryParse(string.IsNullOrWhiteSpace(UserBalance.Text) ? "0" : UserBalance.Text, out decimal balance))
            {
                MessageBox.Show("الرصيد الحالي يجب أن يكون رقماً صحيحاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!decimal.TryParse(string.IsNullOrWhiteSpace(UserContractMonthSalary.Text) ? "0" : UserContractMonthSalary.Text, out decimal salary))
            {
                MessageBox.Show("الراتب الشهري يجب أن يكون رقماً صحيحاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!int.TryParse(string.IsNullOrWhiteSpace(textBox1.Text) ? "0" : textBox1.Text, out int vacOrd) ||
                !int.TryParse(string.IsNullOrWhiteSpace(textBox3.Text) ? "0" : textBox3.Text, out int vacCas))
            {
                MessageBox.Show("رصيد الإجازات يجب أن يكون أرقاماً صحيحة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            record = new EmployeeRecord
            {
                UserID = userId,
                UserFullName = UserFullNAmecom.Text,
                UserGender = UserGender.Text,
                UserPhone = UserPhone.Text,
                UserAddress = UserAddress.Text,
                UserBalance = balance,
                UserDOB = UserDOB.Value.Date,
                UserAge = UserAge.Text,
                UserClassID = _selectedClassId,
                UserClassName = UserClass.Text,
                UserJobID = _selectedJobId,
                UserJobName = UserJob.Text,
                UserContractMonthSalary = salary,

                UserSut = UserSut.Checked,
                UserSutFrom = UserSutFrom.Value.ToString("hh:mm tt", CultureInfo.InvariantCulture),
                UserSutTO = UserSutTO.Value.ToString("hh:mm tt", CultureInfo.InvariantCulture),
                UserSun = UserSun.Checked,
                UserSunFrom = UserSunFrom.Value.ToString("hh:mm tt", CultureInfo.InvariantCulture),
                UserSunTo = UserSunTo.Value.ToString("hh:mm tt", CultureInfo.InvariantCulture),
                UserMon = UserMon.Checked,
                UserMonFrom = UserMonFrom.Value.ToString("hh:mm tt", CultureInfo.InvariantCulture),
                UserMonTo = UserMonTo.Value.ToString("hh:mm tt", CultureInfo.InvariantCulture),
                UserTue = UserTue.Checked,
                UserTueFrom = UserTueFrom.Value.ToString("hh:mm tt", CultureInfo.InvariantCulture),
                UserTueTo = UserTueTo.Value.ToString("hh:mm tt", CultureInfo.InvariantCulture),
                UserWed = UserWed.Checked,
                UserWedFrom = UserWedFrom.Value.ToString("hh:mm tt", CultureInfo.InvariantCulture),
                UserWedTo = UserWedTo.Value.ToString("hh:mm tt", CultureInfo.InvariantCulture),
                UserThu = UserThu.Checked,
                UserThuFrom = UserThuFrom.Value.ToString("hh:mm tt", CultureInfo.InvariantCulture),
                UserThuTo = UserThuTo.Value.ToString("hh:mm tt", CultureInfo.InvariantCulture),
                UserFri = UserFri.Checked,
                UserFriFrom = UserFriFrom.Value.ToString("hh:mm tt", CultureInfo.InvariantCulture),
                UserFriTo = UserFriTo.Value.ToString("hh:mm tt", CultureInfo.InvariantCulture),

                UserForProgram = UserForProgram.Checked,
                UserName = UserName.Text,
                PlainPassword = UserPassword.Text,

                UserVacOrdinary = vacOrd,
                UserVacCasual = vacCas,
                UserVacTotal = vacOrd + vacCas
            };
            return true;
        }

        public void LoadUserById(int userId)
        {
            EmployeeRecord emp = _users.GetEmployeeById(userId);
            if (emp == null)
            {
                MessageBox.Show("لم يتم العثور على بيانات الموظف.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            UserID.Text = emp.UserID.ToString();
            UserFullNAmecom.Text = emp.UserFullName;
            UserGender.Text = emp.UserGender;
            UserPhone.Text = emp.UserPhone;
            UserAddress.Text = emp.UserAddress;
            UserBalance.Text = emp.UserBalance.ToString("0.##");
            if (emp.UserDOB >= UserDOB.MinDate && emp.UserDOB <= UserDOB.MaxDate)
            {
                UserDOB.Value = emp.UserDOB;
            }
            CalculateAge();

            _selectedClassId = emp.UserClassID;
            UserClass.Text = emp.UserClassName;
            _selectedJobId = emp.UserJobID;
            UserJob.Text = emp.UserJobName;
            UserContractMonthSalary.Text = emp.UserContractMonthSalary.ToString("0.##");

            SetDayControls(UserSut, UserSutFrom, UserSutTO, emp.UserSut, emp.UserSutFrom, emp.UserSutTO);
            SetDayControls(UserSun, UserSunFrom, UserSunTo, emp.UserSun, emp.UserSunFrom, emp.UserSunTo);
            SetDayControls(UserMon, UserMonFrom, UserMonTo, emp.UserMon, emp.UserMonFrom, emp.UserMonTo);
            SetDayControls(UserTue, UserTueFrom, UserTueTo, emp.UserTue, emp.UserTueFrom, emp.UserTueTo);
            SetDayControls(UserWed, UserWedFrom, UserWedTo, emp.UserWed, emp.UserWedFrom, emp.UserWedTo);
            SetDayControls(UserThu, UserThuFrom, UserThuTo, emp.UserThu, emp.UserThuFrom, emp.UserThuTo);
            SetDayControls(UserFri, UserFriFrom, UserFriTo, emp.UserFri, emp.UserFriFrom, emp.UserFriTo);

            UserForProgram.Checked = emp.UserForProgram;
            UserName.Text = emp.UserName;
            UserPassword.Text = string.Empty;

            textBox1.Text = emp.UserVacOrdinary.ToString();
            textBox3.Text = emp.UserVacCasual.ToString();
            UpdateVacationTotal();
        }

        private void UpdateVacationTotal()
        {
            int.TryParse(textBox1.Text, out int ordinary);
            int.TryParse(textBox3.Text, out int casual);
            textBox2.Text = (ordinary + casual).ToString();
        }

        private void VacationBalance_TextChanged(object sender, EventArgs e)
        {
            UpdateVacationTotal();
        }

        private void Users_Load(object sender, EventArgs e)
        {
            try
            {
                RefreshGrid();
                if (_initialUserIdToLoad.HasValue)
                {
                    LoadUserById(_initialUserIdToLoad.Value);
                }
                else
                {
                    ClearForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"تعذر تحميل شاشة الموظفين: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void IbUserClass_Click(object sender, EventArgs e)
        {
            using (var xx = new Classes())
            {
                xx.ShowDialog();
            }
        }

        private void IbUserJob_Click(object sender, EventArgs e)
        {
            using (var xx = new Jobs())
            {
                xx.ShowDialog();
            }
        }

        private void btn_chooseClass_Click(object sender, EventArgs e)
        {
            using (var picker = new Classes_Search())
            {
                if (picker.ShowDialog() == DialogResult.OK && picker.SelectedClassId.HasValue)
                {
                    _selectedClassId = picker.SelectedClassId.Value;
                    UserClass.Text = picker.SelectedClassName;
                }
            }
        }

        private void btn_chooseJob_Click(object sender, EventArgs e)
        {
            using (var picker = new Jobs_Search())
            {
                if (picker.ShowDialog() == DialogResult.OK && picker.SelectedJobId.HasValue)
                {
                    _selectedJobId = picker.SelectedJobId.Value;
                    UserJob.Text = picker.SelectedJobName;
                }
            }
        }

        private void tabPage2_Click(object sender, EventArgs e)
        {
        }

        private void UserForProgram_CheckedChanged(object sender, EventArgs e)
        {
            UserName.Enabled = UserForProgram.Checked;
            UserPassword.Enabled = UserForProgram.Checked;
        }

        private void ck_password_CheckedChanged(object sender, EventArgs e)
        {
            UserPassword.UseSystemPasswordChar = !ck_password.Checked;
        }

        private void btn_new_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            if (!TryBuildEmployeeFromForm(out EmployeeRecord record))
            {
                return;
            }
            try
            {
                if (_users.SaveEmployee(record, out string msg))
                {
                    MessageBox.Show(msg, "تم", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshGrid();
                    ClearForm();
                }
                else
                {
                    MessageBox.Show(msg, "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"تعذر حفظ الموظف: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_update_Click(object sender, EventArgs e)
        {
            if (!TryBuildEmployeeFromForm(out EmployeeRecord record))
            {
                return;
            }
            try
            {
                if (_users.UpdateEmployee(record, out string msg))
                {
                    MessageBox.Show(msg, "تم", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshGrid();
                }
                else
                {
                    MessageBox.Show(msg, "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"تعذر تعديل الموظف: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(UserID.Text, out int userId))
            {
                return;
            }
            if (MessageBox.Show("هل تريد حذف هذا الموظف؟", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }
            try
            {
                if (_users.DeleteEmployeeById(userId, out string msg))
                {
                    MessageBox.Show(msg, "تم", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshGrid();
                    ClearForm();
                }
                else
                {
                    MessageBox.Show(msg, "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"تعذر حذف الموظف: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_search_Click(object sender, EventArgs e)
        {
            using (var searchForm = new Users_Search())
            {
                if (searchForm.ShowDialog() == DialogResult.OK && searchForm.SelectedUserId.HasValue)
                {
                    LoadUserById(searchForm.SelectedUserId.Value);
                }
            }
        }

        private void btn_print_Click(object sender, EventArgs e)
        {
            PrintCurrentEmployeeCard();
        }

        private void PrintCurrentEmployeeCard()
        {
            if (!TryBuildEmployeeFromForm(out EmployeeRecord emp))
            {
                return;
            }

            var doc = new PrintDocument();
            doc.DocumentName = $"بطاقة موظف - {emp.UserFullName}";
            doc.PrintPage += (s, ev) =>
            {
                Graphics g = ev.Graphics;
                using (var titleFont = new Font("Tahoma", 16, FontStyle.Bold))
                using (var bodyFont = new Font("Tahoma", 11, FontStyle.Regular))
                using (var format = new StringFormat(StringFormatFlags.DirectionRightToLeft))
                {
                    float x = ev.MarginBounds.Right;
                    float y = ev.MarginBounds.Top;
                    g.DrawString("نظام إدارة المستشفى - بطاقة بيانات موظف", titleFont, Brushes.DarkSlateGray, x, y, format);
                    y += 45;
                    g.DrawLine(Pens.Gray, ev.MarginBounds.Left, y, ev.MarginBounds.Right, y);
                    y += 20;

                    string[] lines =
                    {
                        $"رقم الموظف: {emp.UserID}",
                        $"الاسم الكامل: {emp.UserFullName}",
                        $"النوع: {emp.UserGender}   |   الهاتف: {emp.UserPhone}",
                        $"العنوان: {emp.UserAddress}",
                        $"تاريخ الميلاد: {emp.UserDOB:yyyy-MM-dd}   |   العمر: {emp.UserAge}",
                        $"القسم: {emp.UserClassName}   |   الوظيفة: {emp.UserJobName}",
                        $"الراتب الشهري: {emp.UserContractMonthSalary:N2}   |   الرصيد الحالي: {emp.UserBalance:N2}",
                        $"الإجازات الاعتيادية: {emp.UserVacOrdinary}   |   العارضة: {emp.UserVacCasual}   |   الإجمالي: {emp.UserVacTotal}"
                    };

                    foreach (string line in lines)
                    {
                        g.DrawString(line, bodyFont, Brushes.Black, x, y, format);
                        y += 30;
                    }
                }
            };

            using (var preview = new PrintPreviewDialog { Document = doc, Width = 800, Height = 600 })
            {
                preview.ShowDialog(this);
            }
        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }
            object rawId = dgv.Rows[e.RowIndex].Cells[0].Value;
            if (rawId == null || !int.TryParse(rawId.ToString(), out int userId))
            {
                return;
            }
            if (e.ColumnIndex == 3)
            {
                LoadUserById(userId);
            }
            else if (e.ColumnIndex == 4)
            {
                LoadUserById(userId);
                PrintCurrentEmployeeCard();
            }
        }

        private void UserDOB_ValueChanged(object sender, EventArgs e)
        {
            CalculateAge();
        }

        private void UserSut_CheckedChanged(object sender, EventArgs e)
        {
        }
    }
}
