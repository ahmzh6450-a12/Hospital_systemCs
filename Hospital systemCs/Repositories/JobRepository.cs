using System;
using System.Data;
using System.Data.SqlClient;

namespace Hospital_systemCs.Repositories
{
    public class JobRepository
    {
        public bool SaveOrUpdate(int jobId, string jobName, out string message)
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

                string sql = exists
                    ? @"UPDATE dbo.Jobs
                        SET JobName = @name, JobDate = @date, JobTime = @time, JobCurrentUser = @user
                        WHERE JobID = @id AND JobState = 1"
                    : @"INSERT INTO dbo.Jobs (JobID, JobName, JobDate, JobTime, JobCurrentUser, JobState)
                        VALUES (@id, @name, @date, @time, @user, 1)";

                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@id", jobId);
                    cmd.Parameters.AddWithValue("@name", trimmed);
                    cmd.Parameters.AddWithValue("@date", today);
                    cmd.Parameters.AddWithValue("@time", nowTime);
                    cmd.Parameters.AddWithValue("@user", ConnClass.CurrentUserId);
                    cmd.ExecuteNonQuery();
                }

                message = exists ? "تم تعديل الوظيفة بنجاح." : "تم حفظ الوظيفة بنجاح.";
                return true;
            }
        }

        public bool Delete(int jobId, out string message)
        {
            if (SqlHelper.SoftDeleteById("Jobs", "JobID", "JobState", jobId))
            {
                message = "تم حذف الوظيفة بنجاح.";
                return true;
            }
            message = "لم يتم العثور على الوظيفة المطلوبة.";
            return false;
        }

        public DataTable GetById(int jobId)
        {
            return SqlHelper.QueryTable(
                "SELECT * FROM dbo.Jobs WHERE JobID = @id AND JobState = 1",
                new SqlParameter("@id", jobId));
        }

        public DataTable Search(string keyword)
        {
            string term = $"%{(keyword ?? string.Empty).Trim()}%";
            return SqlHelper.QueryTable(
                @"SELECT JobID, JobName
                  FROM dbo.Jobs
                  WHERE JobState = 1 AND JobName LIKE @term
                  ORDER BY JobID",
                new SqlParameter("@term", term));
        }
    }
}
