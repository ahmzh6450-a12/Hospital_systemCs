using System.Data;
using System.Windows.Forms;
using Hospital_systemCs.Repositories;

namespace Hospital_systemCs
{
    /// <summary>
    /// Facade delegating domain operations to specialized repositories.
    /// </summary>
    public class UsersClass
    {
        private readonly GeneralClass _gen = new GeneralClass();
        private readonly DepartmentRepository _departments = new DepartmentRepository();
        private readonly JobRepository _jobs = new JobRepository();
        private readonly EmployeeRepository _employees = new EmployeeRepository();

        public void ClearClassesTools(Classes form)
        {
            form.ClassID.Text = _gen.GetNewID("ClassID", "Classes").ToString();
            form.ClassName.Text = string.Empty;
            form.ClassName.Focus();
        }

        public bool SaveOrUpdateClass(int classId, string className, out string message)
            => _departments.SaveOrUpdate(classId, className, out message);

        public bool DeleteClassById(int classId, out string message)
            => _departments.Delete(classId, out message);

        public DataTable GetClassById(int classId)
            => _departments.GetById(classId);

        public DataTable SearchClassesData(string keyword)
            => _departments.Search(keyword);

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

        public bool SaveOrUpdateJob(int jobId, string jobName, out string message)
            => _jobs.SaveOrUpdate(jobId, jobName, out message);

        public bool DeleteJobById(int jobId, out string message)
            => _jobs.Delete(jobId, out message);

        public DataTable GetJobById(int jobId)
            => _jobs.GetById(jobId);

        public DataTable SearchJobsData(string keyword)
            => _jobs.Search(keyword);

        public bool SaveEmployee(EmployeeRecord emp, out string message)
            => _employees.Save(emp, out message);

        public bool UpdateEmployee(EmployeeRecord emp, out string message)
            => _employees.Update(emp, out message);

        public bool DeleteEmployeeById(int userId, out string message)
            => _employees.Delete(userId, out message);

        public EmployeeRecord GetEmployeeById(int userId)
            => _employees.GetById(userId);

        public DataTable SearchEmployeesData(string keyword)
            => _employees.Search(keyword);

        public bool AuthenticateProgramUser(string userName, string password, out int userId, out string fullName)
            => _employees.Authenticate(userName, password, out userId, out fullName);
    }
}
