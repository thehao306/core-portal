using System;
using System.Collections.Generic;
using CenIT.CMS.Module.BackEnd.Cores.Models;

namespace CenIT.CMS.WebApp.Areas.Controls.Models
{
    public class WorkScheduleConfigModel
    {
        public Guid? ControlId { get; set; }
        public Guid? PanelId { get; set; }
        public Guid? PageId { get; set; }

        public string Title { get; set; } = "Lịch Công Tác Lãnh Đạo";
        public string ViewTemplate { get; set; } = "TodayWidget"; // TodayWidget, WeeklyTable
        public DateTime SelectedDate { get; set; } = DateTime.Today;

        public List<LCT_Lich> ListSchedules { get; set; } = new List<LCT_Lich>();
    }
}
