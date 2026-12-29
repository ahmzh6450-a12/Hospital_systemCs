using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Hospital_systemCs
{
    public class UsersClass
    {
        private readonly GeneralClass _gen = new GeneralClass();

        #region Classes CRUD & Search

        public void ClearClassesTools(Classes form)
        {
            form.ClassID.Text = _gen.GetNewID("ClassID", "Classes").ToString();
            form.ClassName.Text = string.Empty;
            form.ClassName.Focus();
        }

        public bool SaveOrUpdateClass(int classId, string className, out string message)
        {
            string trimmed = (className ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(trimmed))
            {
                message = "يرجى إدخال اسم القسم.";
                return false;
            }

            string today = DateTime.Now.ToString("yyyy-MM-dd");
            string nowTime = DateTime.Now.ToString("hh:mm tt");

            using (var con = ConnClass.CreateConnection())
            {
                con.Open();
                bool exists;
                using (var checkCmd = new SqlCommand(
                    "SELECT COUNT(*) FROM dbo.Classes WHERE ClassID = @id AND ClassState = 1", con))
                {
                    checkCmd.Parameters.AddWithValue("@id", classId);
                    exists = Convert.ToInt32(checkCmd.ExecuteScalar()) > 0;
                }

                if (exists)
                {
                    using (var updateCmd = new SqlCommand(
                        @"UPDATE dbo.Classes
                          SET ClassName = @name, ClassDate = @date, ClassTime = @time, ClassCurrentUser = @user
                          WHERE ClassID = @id AND ClassState = 1", con))
                    {
                        updateCmd.Parameters.AddWithValue("@name", trimmed);
                        updateCmd.Parameters.AddWithValue("@date", today);
                        updateCmd.Parameters.AddWithValue("@time", nowTime);
                        updateCmd.Parameters.AddWithValue("@user", ConnClass.CurrentUserId);
                        updateCmd.Parameters.AddWithValue("@id", classId);
                        updateCmd.ExecuteNonQuery();
                    }
                    message = "تم تعديل القسم بنجاح.";
                }
                else
                {
                    using (var insertCmd = new SqlCommand(
                        @"INSERT INTO dbo.Classes (ClassID, ClassName, ClassDate, ClassTime, ClassCurrentUser, ClassState)
                          VALUES (@id, @name, @date, @time, @user, 1)", con))
                    {
                        insertCmd.Parameters.AddWithValue("@id", classId);
                        insertCmd.Parameters.AddWithValue("@name", trimmed);
                        insertCmd.Parameters.AddWithValue("@date", today);
                        insertCmd.Parameters.AddWithValue("@time", nowTime);
                        insertCmd.Parameters.AddWithValue("@user", ConnClass.CurrentUserId);
                        insertCmd.ExecuteNonQuery();
                    }
                    message = "تم حفظ القسم بنجاح.";
                }
            }
            return true;
        }

        public bool DeleteClassById(int classId, out string message)
        {
            using (var con = ConnClass.CreateConnection())
            using (var cmd = new SqlCommand(
                "UPDATE dbo.Classes SET ClassState = 0 WHERE ClassID = @id AND ClassState = 1", con))
            {
                cmd.Parameters.AddWithValue("@id", classId);
                con.Open();
                int affected = cmd.ExecuteNonQuery();
                if (affected > 0)
                {
                    message = "تم حذف القسم بنجاح.";
                    return true;
                }
            }
            message = "لم يتم العثور على القسم المطلوب حذفه.";
            return false;
        }

        public DataTable GetClassById(int classId)
        {
            var dt = new DataTable();
            using (var con = ConnClass.CreateConnection())
            using (var cmd = new SqlCommand(
                "SELECT * FROM dbo.Classes WHERE ClassID = @id AND ClassState = 1", con))
            {
                cmd.Parameters.AddWithValue("@id", classId);
                using (var da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }

        public DataTable SearchClassesData(string keyword)
        {
            var dt = new DataTable();
            string term = $"%{(keyword ?? string.Empty).Trim()}%";
            using (var con = ConnClass.CreateConnection())
            using (var cmd = new SqlCommand(
                @"SELECT ClassID, ClassName
                  FROM dbo.Classes
                  WHERE ClassState = 1 AND ClassName LIKE @term
                  ORDER BY ClassID", con))
            {
                cmd.Parameters.AddWithValue("@term", term);
                using (var da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }

        public void SaveUpdateClasses(Classes form)
        {
            if (!int.TryParse(form.ClassID.Text, out int classId))
            {
                MessageBox.Show("رقم القسم غير صالح.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (SaveOrUpdateClass(classId, form.ClassName.Text, out string msg))
            {
                MessageBox.Show(msg, "تم", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearClassesTools(form);
            }
            else
            {
                MessageBox.Show(msg, "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        public void DeleteClasses(Classes form)
        {
            if (!int.TryParse(form.ClassID.Text, out int classId))
            {
                return;
            }
            if (MessageBox.Show("هل تريد حذف هذا القسم؟", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }
            if (DeleteClassById(classId, out string msg))
            {
                MessageBox.Show(msg, "تم", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearClassesTools(form);
            }
            else
            {
                MessageBox.Show(msg, "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        public void ShowDataClasses(Classes form)
        {
            if (form.dgv2.CurrentRow == null)
            {
                return;
            }
            object cellVal = form.dgv2.CurrentRow.Cells[0].Value;
            if (cellVal == null || !int.TryParse(cellVal.ToString(), out int classId))
            {
                return;
            }
            DataTable dt = GetClassById(classId);
            if (dt.Rows.Count > 0)
            {
                form.ClassID.Text = dt.Rows[0]["ClassID"].ToString();
                form.ClassName.Text = dt.Rows[0]["ClassName"].ToString();
            }
        }

        #endregion

        #region Jobs CRUD & Search

        public bool SaveOrUpdateJob(int jobId, string jobName, out string message)
        {
            string trimmed = (jobName ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(trimmed))
            {
                message = "يرجى إدخال اسم الوظيفة.";
                return false;
            }

            string today = DateTime.Now.ToString("yyyy-MM-dd");
            string nowTime = DateTime.Now.ToString("hh:mm tt");

            using (var con = ConnClass.CreateConnection())
            {
                con.Open();
                bool exists;
                using (var checkCmd = new SqlCommand(
                    "SELECT COUNT(*) FROM dbo.Jobs WHERE JobID = @id AND JobState = 1", con))
                {
                    checkCmd.Parameters.AddWithValue("@id", jobId);
                    exists = Convert.ToInt32(checkCmd.ExecuteScalar()) > 0;
                }

                if (exists)
                {
                    using (var updateCmd = new SqlCommand(
                        @"UPDATE dbo.Jobs
                          SET JobName = @name, JobDate = @date, JobTime = @time, JobCurrentUser = @user
                          WHERE JobID = @id AND JobState = 1", con))
                    {
                        updateCmd.Parameters.AddWithValue("@name", trimmed);
                        updateCmd.Parameters.AddWithValue("@date", today);
                        updateCmd.Parameters.AddWithValue("@time", nowTime);
                        updateCmd.Parameters.AddWithValue("@user", ConnClass.CurrentUserId);
                        updateCmd.Parameters.AddWithValue("@id", jobId);
                        updateCmd.ExecuteNonQuery();
                    }
                    message = "تم تعديل الوظيفة بنجاح.";
                }
                else
                {
                    using (var insertCmd = new SqlCommand(
                        @"INSERT INTO dbo.Jobs (JobID, JobName, JobDate, JobTime, JobCurrentUser, JobState)
                          VALUES (@id, @name, @date, @time, @user, 1)", con))
                    {
                        insertCmd.Parameters.AddWithValue("@id", jobId);
                        insertCmd.Parameters.AddWithValue("@name", trimmed);
                        insertCmd.Parameters.AddWithValue("@date", today);
                        insertCmd.Parameters.AddWithValue("@time", nowTime);
                        insertCmd.Parameters.AddWithValue("@user", ConnClass.CurrentUserId);
                        insertCmd.ExecuteNonQuery();
                    }
                    message = "تم حفظ الوظيفة بنجاح.";
                }
            }
            return true;
        }

        public bool DeleteJobById(int jobId, out string message)
        {
            using (var con = ConnClass.CreateConnection())
            using (var cmd = new SqlCommand(
                "UPDATE dbo.Jobs SET JobState = 0 WHERE JobID = @id AND JobState = 1", con))
            {
                cmd.Parameters.AddWithValue("@id", jobId);
                con.Open();
                if (cmd.ExecuteNonQuery() > 0)
                {
                    message = "تم حذف الوظيفة بنجاح.";
                    return true;
                }
            }
            message = "لم يتم العثور على الوظيفة المطلوبة.";
            return false;
        }

        public DataTable GetJobById(int jobId)
        {
            var dt = new DataTable();
            using (var con = ConnClass.CreateConnection())
            using (var cmd = new SqlCommand(
                "SELECT * FROM dbo.Jobs WHERE JobID = @id AND JobState = 1", con))
            {
                cmd.Parameters.AddWithValue("@id", jobId);
                using (var da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }

        public DataTable SearchJobsData(string keyword)
        {
            var dt = new DataTable();
            string term = $"%{(keyword ?? string.Empty).Trim()}%";
            using (var con = ConnClass.CreateConnection())
            using (var cmd = new SqlCommand(
                @"SELECT JobID, JobName
                  FROM dbo.Jobs
                  WHERE JobState = 1 AND JobName LIKE @term
                  ORDER BY JobID", con))
            {
                cmd.Parameters.AddWithValue("@term", term);
                using (var da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }

        #endregion

        #region Users CRUD, Search & Auth

        public bool SaveEmployee(EmployeeRecord emp, out string message)
        {
            if (!ValidateEmployee(emp, isNew: true, out message))
            {
                return false;
            }

            string today = DateTime.Now.ToString("yyyy-MM-dd");
            string nowTime = DateTime.Now.ToString("hh:mm tt");

            using (var con = ConnClass.CreateConnection())
            {
                con.Open();
                using (var checkId = new SqlCommand(
                    "SELECT COUNT(*) FROM dbo.Users WHERE UserID = @id", con))
                {
                    checkId.Parameters.AddWithValue("@id", emp.UserID);
                    if (Convert.ToInt32(checkId.ExecuteScalar()) > 0)
                    {
                        message = "رقم الموظف مسجل مسبقاً. استخدم زر التعديل أو أنشئ سجلاً جديداً.";
                        return false;
                    }
                }

                if (emp.UserForProgram && IsUsernameTaken(con, emp.UserName, excludeUserId: null))
                {
                    message = "اسم المستخدم مستخدم بالفعل لموظف آخر.";
                    return false;
                }

                const string sql = @"
INSERT INTO dbo.Users (
    UserID, UserFullName, UserGender, UserPhone, UserAddress, UserBalance,
    UserDOB, UserAge, UserClassID, UserClassName, UserJobID, UserJobName,
    UserContractMonthSalary,
    UserSut, UserSutFrom, UserSutTO,
    UserSun, UserSunFrom, UserSunTo,
    UserMon, UserMonFrom, UserMonTo,
    UserTue, UserTueFrom, UserTueTo,
    UserWed, UserWedFrom, UserWedTo,
    UserThu, UserThuFrom, UserThuTo,
    UserFri, UserFriFrom, UserFriTo,
    UserForProgram, UserName, UserPasswordHash,
    UserVacOrdinary, UserVacCasual, UserVacTotal,
    UserDate, UserTime, UserCurrentUser, UserState
)
VALUES (
    @id, @fullName, @gender, @phone, @address, @balance,
    @dob, @age, @classId, @className, @jobId, @jobName,
    @salary,
    @sut, @sutFrom, @sutTo,
    @sun, @sunFrom, @sunTo,
    @mon, @monFrom, @monTo,
    @tue, @tueFrom, @tueTo,
    @wed, @wedFrom, @wedTo,
    @thu, @thuFrom, @thuTo,
    @fri, @friFrom, @friTo,
    @forProgram, @userName, @pwdHash,
    @vacOrd, @vacCas, @vacTot,
    @date, @time, @curUser, 1
);";
                using (var cmd = new SqlCommand(sql, con))
                {
                    BindEmployeeParameters(cmd, emp, today, nowTime);
                    string pwdHash = emp.UserForProgram
                        ? SecurityHelper.HashPassword(emp.PlainPassword)
                        : null;
                    cmd.Parameters.AddWithValue("@pwdHash", (object)pwdHash ?? DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            }

            message = "تم حفظ بيانات الموظف بنجاح.";
            return true;
        }

        public bool UpdateEmployee(EmployeeRecord emp, out string message)
        {
            if (!ValidateEmployee(emp, isNew: false, out message))
            {
                return false;
            }

            string today = DateTime.Now.ToString("yyyy-MM-dd");
            string nowTime = DateTime.Now.ToString("hh:mm tt");

            using (var con = ConnClass.CreateConnection())
            {
                con.Open();
                string existingHash = null;
                using (var checkCmd = new SqlCommand(
                    "SELECT UserPasswordHash FROM dbo.Users WHERE UserID = @id AND UserState = 1", con))
                {
                    checkCmd.Parameters.AddWithValue("@id", emp.UserID);
                    object raw = checkCmd.ExecuteScalar();
                    if (raw == null)
                    {
                        message = "الموظف غير موجود أو تم حذفه.";
                        return false;
                    }
                    existingHash = raw == DBNull.Value ? null : raw.ToString();
                }

                if (emp.UserForProgram && IsUsernameTaken(con, emp.UserName, excludeUserId: emp.UserID))
                {
                    message = "اسم المستخدم مستخدم بالفعل لموظف آخر.";
                    return false;
                }

                string newHash = existingHash;
                if (!emp.UserForProgram)
                {
                    newHash = null;
                }
                else if (!string.IsNullOrEmpty(emp.PlainPassword))
                {
                    newHash = SecurityHelper.HashPassword(emp.PlainPassword);
                }
                else if (string.IsNullOrEmpty(existingHash))
                {
                    message = "يرجى إدخال كلمة مرور لمستخدم البرنامج.";
                    return false;
                }

                const string sql = @"
UPDATE dbo.Users SET
    UserFullName = @fullName, UserGender = @gender, UserPhone = @phone,
    UserAddress = @address, UserBalance = @balance, UserDOB = @dob, UserAge = @age,
    UserClassID = @classId, UserClassName = @className,
    UserJobID = @jobId, UserJobName = @jobName,
    UserContractMonthSalary = @salary,
    UserSut = @sut, UserSutFrom = @sutFrom, UserSutTO = @sutTo,
    UserSun = @sun, UserSunFrom = @sunFrom, UserSunTo = @sunTo,
    UserMon = @mon, UserMonFrom = @monFrom, UserMonTo = @monTo,
    UserTue = @tue, UserTueFrom = @tueFrom, UserTueTo = @tueTo,
    UserWed = @wed, UserWedFrom = @wedFrom, UserWedTo = @wedTo,
    UserThu = @thu, UserThuFrom = @thuFrom, UserThuTo = @thuTo,
    UserFri = @fri, UserFriFrom = @friFrom, UserFriTo = @friTo,
    UserForProgram = @forProgram, UserName = @userName, UserPasswordHash = @pwdHash,
    UserVacOrdinary = @vacOrd, UserVacCasual = @vacCas, UserVacTotal = @vacTot,
    UserDate = @date, UserTime = @time, UserCurrentUser = @curUser
WHERE UserID = @id AND UserState = 1;";
                using (var cmd = new SqlCommand(sql, con))
                {
                    BindEmployeeParameters(cmd, emp, today, nowTime);
                    cmd.Parameters.AddWithValue("@pwdHash", (object)newHash ?? DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            }

            message = "تم تعديل بيانات الموظف بنجاح.";
            return true;
        }

        public bool DeleteEmployeeById(int userId, out string message)
        {
            using (var con = ConnClass.CreateConnection())
            using (var cmd = new SqlCommand(
                "UPDATE dbo.Users SET UserState = 0 WHERE UserID = @id AND UserState = 1", con))
            {
                cmd.Parameters.AddWithValue("@id", userId);
                con.Open();
                if (cmd.ExecuteNonQuery() > 0)
                {
                    message = "تم حذف الموظف بنجاح.";
                    return true;
                }
            }
            message = "لم يتم العثور على الموظف المطلوب حذفه.";
            return false;
        }

        public EmployeeRecord GetEmployeeById(int userId)
        {
            using (var con = ConnClass.CreateConnection())
            using (var cmd = new SqlCommand(
                "SELECT * FROM dbo.Users WHERE UserID = @id AND UserState = 1", con))
            {
                cmd.Parameters.AddWithValue("@id", userId);
                con.Open();
                using (var r = cmd.ExecuteReader())
                {
                    if (!r.Read())
                    {
                        return null;
                    }
                    return MapEmployee(r);
                }
            }
        }

        public DataTable SearchEmployeesData(string keyword)
        {
            var dt = new DataTable();
            string term = $"%{(keyword ?? string.Empty).Trim()}%";
            using (var con = ConnClass.CreateConnection())
            using (var cmd = new SqlCommand(
                @"SELECT UserID, UserFullName, UserGender, UserPhone, UserClassName, UserJobName, UserContractMonthSalary
                  FROM dbo.Users
                  WHERE UserState = 1
                    AND (
                        UserFullName LIKE @term
                        OR ISNULL(UserPhone, '') LIKE @term
                        OR ISNULL(UserClassName, '') LIKE @term
                        OR ISNULL(UserJobName, '') LIKE @term
                    )
                  ORDER BY UserID", con))
            {
                cmd.Parameters.AddWithValue("@term", term);
                using (var da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }

        public bool AuthenticateProgramUser(string userName, string password, out int userId, out string fullName)
        {
            userId = 0;
            fullName = string.Empty;
            string trimmedUser = (userName ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(trimmedUser) || string.IsNullOrEmpty(password))
            {
                return false;
            }

            using (var con = ConnClass.CreateConnection())
            using (var cmd = new SqlCommand(
                @"SELECT UserID, UserFullName, UserPasswordHash
                  FROM dbo.Users
                  WHERE UserState = 1 AND UserForProgram = 1 AND UserName = @uname", con))
            {
                cmd.Parameters.AddWithValue("@uname", trimmedUser);
                con.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return false;
                    }
                    string storedHash = reader["UserPasswordHash"] as string;
                    if (!SecurityHelper.VerifyPassword(password, storedHash))
                    {
                        return false;
                    }
                    userId = Convert.ToInt32(reader["UserID"]);
                    fullName = reader["UserFullName"].ToString();
                    return true;
                }
            }
        }

        private static bool ValidateEmployee(EmployeeRecord emp, bool isNew, out string message)
        {
            if (emp == null || emp.UserID <= 0)
            {
                message = "رقم الموظف غير صالح.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(emp.UserFullName))
            {
                message = "يرجى إدخال اسم الموظف.";
                return false;
            }
            if (emp.UserContractMonthSalary < 0)
            {
                message = "الراتب الشهري لا يمكن أن يكون سالباً.";
                return false;
            }
            if (emp.UserVacOrdinary < 0 || emp.UserVacCasual < 0)
            {
                message = "رصيد الإجازات لا يمكن أن يكون سالباً.";
                return false;
            }
            if (emp.UserForProgram)
            {
                if (string.IsNullOrWhiteSpace(emp.UserName))
                {
                    message = "يرجى إدخال اسم المستخدم للبرنامج.";
                    return false;
                }
                if (isNew && string.IsNullOrEmpty(emp.PlainPassword))
                {
                    message = "يرجى إدخال كلمة المرور لمستخدم البرنامج.";
                    return false;
                }
            }
            message = string.Empty;
            return true;
        }

        private static bool IsUsernameTaken(SqlConnection con, string userName, int? excludeUserId)
        {
            using (var cmd = new SqlCommand(
                @"SELECT COUNT(*) FROM dbo.Users
                  WHERE UserState = 1 AND UserForProgram = 1 AND UserName = @uname
                    AND (@excludeId IS NULL OR UserID <> @excludeId)", con))
            {
                cmd.Parameters.AddWithValue("@uname", (userName ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@excludeId", (object)excludeUserId ?? DBNull.Value);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        private static void BindEmployeeParameters(SqlCommand cmd, EmployeeRecord emp, string today, string nowTime)
        {
            cmd.Parameters.AddWithValue("@id", emp.UserID);
            cmd.Parameters.AddWithValue("@fullName", emp.UserFullName.Trim());
            cmd.Parameters.AddWithValue("@gender", (object)(emp.UserGender ?? string.Empty).Trim());
            cmd.Parameters.AddWithValue("@phone", (object)(emp.UserPhone ?? string.Empty).Trim());
            cmd.Parameters.AddWithValue("@address", (object)(emp.UserAddress ?? string.Empty).Trim());
            cmd.Parameters.AddWithValue("@balance", emp.UserBalance);
            cmd.Parameters.AddWithValue("@dob", emp.UserDOB.Date);
            cmd.Parameters.AddWithValue("@age", (object)(emp.UserAge ?? string.Empty));
            cmd.Parameters.AddWithValue("@classId", (object)emp.UserClassID ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@className", (object)(emp.UserClassName ?? string.Empty).Trim());
            cmd.Parameters.AddWithValue("@jobId", (object)emp.UserJobID ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@jobName", (object)(emp.UserJobName ?? string.Empty).Trim());
            cmd.Parameters.AddWithValue("@salary", emp.UserContractMonthSalary);

            cmd.Parameters.AddWithValue("@sut", emp.UserSut);
            cmd.Parameters.AddWithValue("@sutFrom", emp.UserSutFrom ?? string.Empty);
            cmd.Parameters.AddWithValue("@sutTo", emp.UserSutTO ?? string.Empty);
            cmd.Parameters.AddWithValue("@sun", emp.UserSun);
            cmd.Parameters.AddWithValue("@sunFrom", emp.UserSunFrom ?? string.Empty);
            cmd.Parameters.AddWithValue("@sunTo", emp.UserSunTo ?? string.Empty);
            cmd.Parameters.AddWithValue("@mon", emp.UserMon);
            cmd.Parameters.AddWithValue("@monFrom", emp.UserMonFrom ?? string.Empty);
            cmd.Parameters.AddWithValue("@monTo", emp.UserMonTo ?? string.Empty);
            cmd.Parameters.AddWithValue("@tue", emp.UserTue);
            cmd.Parameters.AddWithValue("@tueFrom", emp.UserTueFrom ?? string.Empty);
            cmd.Parameters.AddWithValue("@tueTo", emp.UserTueTo ?? string.Empty);
            cmd.Parameters.AddWithValue("@wed", emp.UserWed);
            cmd.Parameters.AddWithValue("@wedFrom", emp.UserWedFrom ?? string.Empty);
            cmd.Parameters.AddWithValue("@wedTo", emp.UserWedTo ?? string.Empty);
            cmd.Parameters.AddWithValue("@thu", emp.UserThu);
            cmd.Parameters.AddWithValue("@thuFrom", emp.UserThuFrom ?? string.Empty);
            cmd.Parameters.AddWithValue("@thuTo", emp.UserThuTo ?? string.Empty);
            cmd.Parameters.AddWithValue("@fri", emp.UserFri);
            cmd.Parameters.AddWithValue("@friFrom", emp.UserFriFrom ?? string.Empty);
            cmd.Parameters.AddWithValue("@friTo", emp.UserFriTo ?? string.Empty);

            cmd.Parameters.AddWithValue("@forProgram", emp.UserForProgram);
            cmd.Parameters.AddWithValue(
                "@userName",
                emp.UserForProgram ? (object)emp.UserName.Trim() : DBNull.Value);

            cmd.Parameters.AddWithValue("@vacOrd", emp.UserVacOrdinary);
            cmd.Parameters.AddWithValue("@vacCas", emp.UserVacCasual);
            cmd.Parameters.AddWithValue("@vacTot", emp.UserVacOrdinary + emp.UserVacCasual);
            cmd.Parameters.AddWithValue("@date", today);
            cmd.Parameters.AddWithValue("@time", nowTime);
            cmd.Parameters.AddWithValue("@curUser", ConnClass.CurrentUserId);
        }

        private static EmployeeRecord MapEmployee(SqlDataReader r)
        {
            return new EmployeeRecord
            {
                UserID = Convert.ToInt32(r["UserID"]),
                UserFullName = r["UserFullName"]?.ToString() ?? string.Empty,
                UserGender = r["UserGender"]?.ToString() ?? string.Empty,
                UserPhone = r["UserPhone"]?.ToString() ?? string.Empty,
                UserAddress = r["UserAddress"]?.ToString() ?? string.Empty,
                UserBalance = r["UserBalance"] == DBNull.Value ? 0m : Convert.ToDecimal(r["UserBalance"]),
                UserDOB = r["UserDOB"] == DBNull.Value ? DateTime.Today : Convert.ToDateTime(r["UserDOB"]),
                UserAge = r["UserAge"]?.ToString() ?? string.Empty,
                UserClassID = r["UserClassID"] == DBNull.Value ? (int?)null : Convert.ToInt32(r["UserClassID"]),
                UserClassName = r["UserClassName"]?.ToString() ?? string.Empty,
                UserJobID = r["UserJobID"] == DBNull.Value ? (int?)null : Convert.ToInt32(r["UserJobID"]),
                UserJobName = r["UserJobName"]?.ToString() ?? string.Empty,
                UserContractMonthSalary = r["UserContractMonthSalary"] == DBNull.Value
                    ? 0m
                    : Convert.ToDecimal(r["UserContractMonthSalary"]),

                UserSut = Convert.ToBoolean(r["UserSut"]),
                UserSutFrom = r["UserSutFrom"]?.ToString() ?? "08:00 AM",
                UserSutTO = r["UserSutTO"]?.ToString() ?? "04:00 PM",
                UserSun = Convert.ToBoolean(r["UserSun"]),
                UserSunFrom = r["UserSunFrom"]?.ToString() ?? "08:00 AM",
                UserSunTo = r["UserSunTo"]?.ToString() ?? "04:00 PM",
                UserMon = Convert.ToBoolean(r["UserMon"]),
                UserMonFrom = r["UserMonFrom"]?.ToString() ?? "08:00 AM",
                UserMonTo = r["UserMonTo"]?.ToString() ?? "04:00 PM",
                UserTue = Convert.ToBoolean(r["UserTue"]),
                UserTueFrom = r["UserTueFrom"]?.ToString() ?? "08:00 AM",
                UserTueTo = r["UserTueTo"]?.ToString() ?? "04:00 PM",
                UserWed = Convert.ToBoolean(r["UserWed"]),
                UserWedFrom = r["UserWedFrom"]?.ToString() ?? "08:00 AM",
                UserWedTo = r["UserWedTo"]?.ToString() ?? "04:00 PM",
                UserThu = Convert.ToBoolean(r["UserThu"]),
                UserThuFrom = r["UserThuFrom"]?.ToString() ?? "08:00 AM",
                UserThuTo = r["UserThuTo"]?.ToString() ?? "04:00 PM",
                UserFri = Convert.ToBoolean(r["UserFri"]),
                UserFriFrom = r["UserFriFrom"]?.ToString() ?? "08:00 AM",
                UserFriTo = r["UserFriTo"]?.ToString() ?? "04:00 PM",

                UserForProgram = Convert.ToBoolean(r["UserForProgram"]),
                UserName = r["UserName"]?.ToString() ?? string.Empty,
                PlainPassword = string.Empty,

                UserVacOrdinary = Convert.ToInt32(r["UserVacOrdinary"]),
                UserVacCasual = Convert.ToInt32(r["UserVacCasual"]),
                UserVacTotal = Convert.ToInt32(r["UserVacTotal"])
            };
        }

        #endregion
    }
}
