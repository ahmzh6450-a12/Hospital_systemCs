using System;
using System.Data;
using System.Data.SqlClient;

namespace Hospital_systemCs.Repositories
{
    public class DepartmentRepository
    {
        public bool SaveOrUpdate(int classId, string className, out string message)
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

                string sql = exists
                    ? @"UPDATE dbo.Classes
                        SET ClassName = @name, ClassDate = @date, ClassTime = @time, ClassCurrentUser = @user
                        WHERE ClassID = @id AND ClassState = 1"
                    : @"INSERT INTO dbo.Classes (ClassID, ClassName, ClassDate, ClassTime, ClassCurrentUser, ClassState)
                        VALUES (@id, @name, @date, @time, @user, 1)";

                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@id", classId);
                    cmd.Parameters.AddWithValue("@name", trimmed);
                    cmd.Parameters.AddWithValue("@date", today);
                    cmd.Parameters.AddWithValue("@time", nowTime);
                    cmd.Parameters.AddWithValue("@user", ConnClass.CurrentUserId);
                    cmd.ExecuteNonQuery();
                }

                message = exists ? "تم تعديل القسم بنجاح." : "تم حفظ القسم بنجاح.";
                return true;
            }
        }

        public bool Delete(int classId, out string message)
        {
            if (SqlHelper.SoftDeleteById("Classes", "ClassID", "ClassState", classId))
            {
                message = "تم حذف القسم بنجاح.";
                return true;
            }
            message = "لم يتم العثور على القسم المطلوب حذفه.";
            return false;
        }

        public DataTable GetById(int classId)
        {
            return SqlHelper.QueryTable(
                "SELECT * FROM dbo.Classes WHERE ClassID = @id AND ClassState = 1",
                new SqlParameter("@id", classId));
        }

        public DataTable Search(string keyword)
        {
            string term = $"%{(keyword ?? string.Empty).Trim()}%";
            return SqlHelper.QueryTable(
                @"SELECT ClassID, ClassName
                  FROM dbo.Classes
                  WHERE ClassState = 1 AND ClassName LIKE @term
                  ORDER BY ClassID",
                new SqlParameter("@term", term));
        }
    }
}
