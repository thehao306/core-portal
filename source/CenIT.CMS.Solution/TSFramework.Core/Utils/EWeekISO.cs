using NodaTime;
using NodaTime.Calendars;
using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;

namespace TSFramework.Core.Utils
{
    public class WeekISO
    {
        /// khởi tạo
        public WeekISO()
        {
        }

        public WeekISO(DateTime date)
        {
            var wk = EWeekISO.GetWeek(date);
            StartDate = wk.StartDate;
            EndDate = wk.EndDate;
            WeekNumber = wk.WeekNumber;
            WeekYear = wk.WeekYear;
        }

        /// các thuộc tính
        public int WeekYear { get; set; }
        public int WeekNumber { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        // tuần lớn nhất trong năm 
        public int WeekMax { get { return EWeekISO.GetIsoWeekMax(this.WeekYear); } }
    }

    public static class EWeekISO
    {
        ///// THƯ VIỆN HÀM TẠO TUẦN VÀ THỜI GIAN THEO QUY ĐỊNH ISO 8601 /////
        ///// Chuẩn này quy định tuần bắt đầu từ Thứ Hai và tuần đầu tiên của năm là tuần chứa ngày 1 tháng 1 

        /// lấy lịch tuần từ ngày
        public static WeekISO GetWeek(DateTime date)
        {
            var wk = new WeekISO();
            // chuyển dạng ngày iso
            var isoDate = LocalDate.FromDateTime(date);
            var isoYear = WeekYearRules.Iso.GetWeekYear(isoDate);
            var isoWeek = WeekYearRules.Iso.GetWeekOfWeekYear(isoDate);
            wk.WeekYear = isoYear;
            wk.WeekNumber = isoWeek;
            // khoảng cách ngày cần điều chỉnh để đến Thứ Hai ISO (cách 1)
            int daysToMonday = (int)IsoDayOfWeek.Monday - (int)isoDate.DayOfWeek;
            LocalDate monday = isoDate.PlusDays(daysToMonday);
            wk.StartDate = monday.ToDateTimeUnspecified();
            wk.EndDate = monday.PlusDays(6).ToDateTimeUnspecified();
            return wk;
        }

        /// lấy lịch tuần từ năm và tuần
        public static WeekISO GetWeek(int year, int week)
        {
            var wk = new WeekISO();
            // lấy ngày Thứ Hai ISO (cách 2)
            LocalDate monday = LocalDate.FromWeekYearWeekAndDay(year, week, IsoDayOfWeek.Monday);
            wk.WeekYear = year;
            wk.WeekNumber = week;
            wk.StartDate = monday.ToDateTimeUnspecified();
            wk.EndDate = monday.PlusDays(6).ToDateTimeUnspecified();
            return wk;
        }

        /// lấy lịch tuần tiếp theo
        public static WeekISO NextWeek(int year, int week)
        {
            var wk = new WeekISO();
            // lấy ngày Thứ Hai ISO
            LocalDate monday = LocalDate.FromWeekYearWeekAndDay(year, week, IsoDayOfWeek.Monday);
            // tăng 7 ngày
            monday = monday.PlusDays(7);
            wk.WeekYear = WeekYearRules.Iso.GetWeekYear(monday);
            wk.WeekNumber = WeekYearRules.Iso.GetWeekOfWeekYear(monday);
            wk.StartDate = monday.ToDateTimeUnspecified();
            wk.EndDate = monday.PlusDays(6).ToDateTimeUnspecified();
            return wk;
        }

        /// lấy lịch tuần trước đó
        public static WeekISO PrevWeek(int year, int week)
        {
            var wk = new WeekISO();
            // lấy ngày Thứ Hai ISO
            LocalDate monday = LocalDate.FromWeekYearWeekAndDay(year, week, IsoDayOfWeek.Monday);
            // giảm 7 ngày
            monday = monday.PlusDays(-7);
            wk.WeekYear = WeekYearRules.Iso.GetWeekYear(monday);
            wk.WeekNumber = WeekYearRules.Iso.GetWeekOfWeekYear(monday);
            wk.StartDate = monday.ToDateTimeUnspecified();
            wk.EndDate = monday.PlusDays(6).ToDateTimeUnspecified();
            return wk;
        }

        /// NodaTime WeekYearRules.Iso: lấy thứ tự tuần
        public static int GetIsoWeek(this LocalDate date)
        {
            var isoYear = WeekYearRules.Iso.GetWeekYear(date);
            var isoWeek = WeekYearRules.Iso.GetWeekOfWeekYear(date);
            return isoWeek;
        }

        /// NodaTime WeekYearRules.Iso: lấy thứ tự tuần từ ngày
        public static int GetIsoWeekByDate(DateTime date)
        {
            // chuyển dạng ngày iso
            var localDate = LocalDate.FromDateTime(date);
            return localDate.GetIsoWeek();
        }

        /// NodaTime WeekYearRules.Iso: lấy thứ tự tuần max của năm
        public static int GetIsoWeekMax(int year)
        {
            return WeekYearRules.Iso.GetWeeksInWeekYear(year);
        }

        ///// BONUS ///// 

        /// tạo danh sách top năm trở về trước, EndYear = 0: năm hiện tại
        public static List<ListItem> CreateListTopYears(int EndYear, int top = 10)
        {
            if (EndYear == 0) EndYear = DateTime.Today.Year;
            var listYears = new List<ListItem>();
            for (var year = EndYear; year > EndYear - top; year--)
                listYears.Add(new ListItem { Text = year.ToString(), Value = year.ToString() });
            return listYears;
        }

        /// tạo danh sách từ năm ... đến năm
        public static List<ListItem> CreateListFromYears(int BeginYear, int EndYear)
        {
            var listYears = new List<ListItem>();
            for (var year = BeginYear; year <= EndYear; year++)
                listYears.Add(new ListItem { Text = year.ToString(), Value = year.ToString() });
            return listYears;
        }

        ///// CÁCH CỔ ĐIỂN ///// 

        /// tạo danh sách tuần theo năm (cách cổ điển không theo NodaTime: nếu năm có tuần 53, hàm sẽ tự động tính toán và đưa vào danh sách)
        public static List<WeekISO> GenerateWeeks(int year)
        {
            var weeks = new List<WeekISO>();
            var firstDayOfYear = new DateTime(year, 1, 1);
            var firstDayOfWeek = firstDayOfYear.AddDays(-(int)firstDayOfYear.DayOfWeek + 1); // chỉnh về Thứ Hai
            int weekNumber = 1;
            while (firstDayOfWeek.Year == year)
            {
                var lastDayOfWeek = firstDayOfWeek.AddDays(6);
                weeks.Add(new WeekISO
                {
                    StartDate = firstDayOfWeek,
                    EndDate = lastDayOfWeek,
                    WeekNumber = weekNumber
                });
                firstDayOfWeek = firstDayOfWeek.AddDays(7);
                weekNumber++;
            }
            return weeks;
        }

        /// lấy tuần từ ngày (cách cổ điển không theo NodaTime)
        public static int GetWeekByDate(DateTime fromDate)
        {
            // Get jan 1st of the year
            DateTime startOfYear = fromDate.AddDays(-fromDate.Day + 1).AddMonths(-fromDate.Month + 1);
            // Get dec 31st of the year
            DateTime endOfYear = startOfYear.AddYears(1).AddDays(-1);
            // ISO 8601 weeks start with Monday, The first week of a year includes the first Thursday, DayOfWeek returns 0 for sunday up to 6 for saterday
            int[] iso8601Correction = { 6, 7, 8, 9, 10, 4, 5 };
            int nds = fromDate.Subtract(startOfYear).Days + iso8601Correction[(int)startOfYear.DayOfWeek];
            int wn = nds / 7;
            switch (wn)
            {
                case 0: // thay bằng tuần cuối của năm trước (return weeknumber of dec 31st of the previous year)
                    wn = GetWeekByDate(startOfYear.AddDays(-1));
                    break;
                case 53: // nếu 31/12 nhỏ hơn 'Thứ Năm' thì nó thuộc tuần 1 năm sau (if dec 31st falls before Thursday it is week 01 of next year)
                    if (endOfYear.DayOfWeek < DayOfWeek.Thursday)
                        wn = 1;
                    break;
            }
            return wn;
        }

    }
}