using System;

namespace Hospital_systemCs
{
    public class EmployeeRecord
    {
        public int UserID { get; set; }
        public string UserFullName { get; set; } = string.Empty;
        public string UserGender { get; set; } = string.Empty;
        public string UserPhone { get; set; } = string.Empty;
        public string UserAddress { get; set; } = string.Empty;
        public decimal UserBalance { get; set; }
        public DateTime UserDOB { get; set; } = DateTime.Today;
        public string UserAge { get; set; } = string.Empty;

        public int? UserClassID { get; set; }
        public string UserClassName { get; set; } = string.Empty;
        public int? UserJobID { get; set; }
        public string UserJobName { get; set; } = string.Empty;
        public decimal UserContractMonthSalary { get; set; }

        public bool UserSut { get; set; }
        public string UserSutFrom { get; set; } = "08:00 AM";
        public string UserSutTO { get; set; } = "04:00 PM";

        public bool UserSun { get; set; }
        public string UserSunFrom { get; set; } = "08:00 AM";
        public string UserSunTo { get; set; } = "04:00 PM";

        public bool UserMon { get; set; }
        public string UserMonFrom { get; set; } = "08:00 AM";
        public string UserMonTo { get; set; } = "04:00 PM";

        public bool UserTue { get; set; }
        public string UserTueFrom { get; set; } = "08:00 AM";
        public string UserTueTo { get; set; } = "04:00 PM";

        public bool UserWed { get; set; }
        public string UserWedFrom { get; set; } = "08:00 AM";
        public string UserWedTo { get; set; } = "04:00 PM";

        public bool UserThu { get; set; }
        public string UserThuFrom { get; set; } = "08:00 AM";
        public string UserThuTo { get; set; } = "04:00 PM";

        public bool UserFri { get; set; }
        public string UserFriFrom { get; set; } = "08:00 AM";
        public string UserFriTo { get; set; } = "04:00 PM";

        public bool UserForProgram { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string PlainPassword { get; set; } = string.Empty;

        public int UserVacOrdinary { get; set; }
        public int UserVacCasual { get; set; }
        public int UserVacTotal { get; set; }
    }
}
