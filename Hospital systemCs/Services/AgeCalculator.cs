using System;

namespace Hospital_systemCs.Services
{
    public static class AgeCalculator
    {
        public static (int Years, int Months, int Days) CalculateAgeParts(DateTime dob, DateTime today)
        {
            DateTime birthDate = dob.Date;
            DateTime referenceDate = today.Date;
            if (birthDate > referenceDate)
            {
                return (0, 0, 0);
            }

            int years = referenceDate.Year - birthDate.Year;
            int months = referenceDate.Month - birthDate.Month;
            int days = referenceDate.Day - birthDate.Day;

            if (days < 0)
            {
                DateTime prevMonth = referenceDate.AddMonths(-1);
                days += DateTime.DaysInMonth(prevMonth.Year, prevMonth.Month);
                months--;
            }

            if (months < 0)
            {
                months += 12;
                years--;
            }

            return (years, months, days);
        }

        public static string FormatAgeArabic(DateTime dob, DateTime today)
        {
            var (years, months, days) = CalculateAgeParts(dob, today);
            return $"{years} سنة و {months} شهر و {days} يوم";
        }
    }
}
