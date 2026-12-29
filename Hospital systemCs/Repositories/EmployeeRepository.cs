using System;
using System.Data;
using System.Data.SqlClient;

namespace Hospital_systemCs.Repositories
{
    public class EmployeeRepository
    {
        public bool Save(EmployeeRecord emp, out string message)
        {
            if (!Validate(emp, isNew: true, out message))
            {
                return false;
            }

            string today = DateTime.Now.ToString("yyyy-MM-dd");
            string nowTime = DateTime.Now.ToString("hh:mm tt");

            using (var con = ConnClass.CreateConnection())
            {
                con.Open();
                using (var checkId = new SqlCommand("SELECT COUNT(*) FROM dbo.Users WHERE UserID = @id", con))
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
                    BindParameters(cmd, emp, today, nowTime);
                    string pwdHash = emp.UserForProgram ? SecurityHelper.HashPassword(emp.PlainPassword) : null;
                    cmd.Parameters.AddWithValue("@pwdHash", (object)pwdHash ?? DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            }

            message = "تم حفظ بيانات الموظف بنجاح.";
            return true;
        }

        public bool Update(EmployeeRecord emp, out string message)
        {
            if (!Validate(emp, isNew: false, out message))
            {
                return false;
            }

            string today = DateTime.Now.ToString("yyyy-MM-dd");
            string nowTime = DateTime.Now.ToString("hh:mm tt");

            using (var con = ConnClass.CreateConnection())
            {
                con.Open();
                string existingHash;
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
                    BindParameters(cmd, emp, today, nowTime);
                    cmd.Parameters.AddWithValue("@pwdHash", (object)newHash ?? DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            }

            message = "تم تعديل بيانات الموظف بنجاح.";
            return true;
        }

        public bool Delete(int userId, out string message)
        {
            if (SqlHelper.SoftDeleteById("Users", "UserID", "UserState", userId))
            {
                message = "تم حذف الموظف بنجاح.";
                return true;
            }
            message = "لم يتم العثور على الموظف المطلوب حذفه.";
            return false;
        }

        public EmployeeRecord GetById(int userId)
        {
            using (var con = ConnClass.CreateConnection())
            using (var cmd = new SqlCommand("SELECT * FROM dbo.Users WHERE UserID = @id AND UserState = 1", con))
            {
                cmd.Parameters.AddWithValue("@id", userId);
                con.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    return reader.Read() ? Map(reader) : null;
                }
            }
        }

        public DataTable Search(string keyword)
        {
            string term = $"%{(keyword ?? string.Empty).Trim()}%";
            return SqlHelper.QueryTable(
                @"SELECT UserID, UserFullName, UserGender, UserPhone, UserClassName, UserJobName, UserContractMonthSalary
                  FROM dbo.Users
                  WHERE UserState = 1
                    AND (
                        UserFullName LIKE @term
                        OR ISNULL(UserPhone, '') LIKE @term
                        OR ISNULL(UserClassName, '') LIKE @term
                        OR ISNULL(UserJobName, '') LIKE @term
                    )
                  ORDER BY UserID",
                new SqlParameter("@term", term));
        }

        public bool Authenticate(string userName, string password, out int userId, out string fullName)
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

        private static bool Validate(EmployeeRecord emp, bool isNew, out string message)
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

        private static void BindParameters(SqlCommand cmd, EmployeeRecord emp, string today, string nowTime)
        {
            cmd.Parameters.AddWithValue("@id", emp.UserID);
            cmd.Parameters.AddWithValue("@fullName", emp.UserFullName.Trim());
            cmd.Parameters.AddWithValue("@gender", (emp.UserGender ?? string.Empty).Trim());
            cmd.Parameters.AddWithValue("@phone", (emp.UserPhone ?? string.Empty).Trim());
            cmd.Parameters.AddWithValue("@address", (emp.UserAddress ?? string.Empty).Trim());
            cmd.Parameters.AddWithValue("@balance", emp.UserBalance);
            cmd.Parameters.AddWithValue("@dob", emp.UserDOB.Date);
            cmd.Parameters.AddWithValue("@age", emp.UserAge ?? string.Empty);
            cmd.Parameters.AddWithValue("@classId", (object)emp.UserClassID ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@className", (emp.UserClassName ?? string.Empty).Trim());
            cmd.Parameters.AddWithValue("@jobId", (object)emp.UserJobID ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@jobName", (emp.UserJobName ?? string.Empty).Trim());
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
            cmd.Parameters.AddWithValue("@userName", emp.UserForProgram ? (object)emp.UserName.Trim() : DBNull.Value);
            cmd.Parameters.AddWithValue("@vacOrd", emp.UserVacOrdinary);
            cmd.Parameters.AddWithValue("@vacCas", emp.UserVacCasual);
            cmd.Parameters.AddWithValue("@vacTot", emp.UserVacOrdinary + emp.UserVacCasual);
            cmd.Parameters.AddWithValue("@date", today);
            cmd.Parameters.AddWithValue("@time", nowTime);
            cmd.Parameters.AddWithValue("@curUser", ConnClass.CurrentUserId);
        }

        private static EmployeeRecord Map(SqlDataReader r)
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
    }
}
