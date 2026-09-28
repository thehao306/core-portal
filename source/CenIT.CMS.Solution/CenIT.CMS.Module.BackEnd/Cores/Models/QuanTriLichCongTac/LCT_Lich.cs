using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;
using TSFramework.App.Attributes;
using TSFramework.App.Models;
using TSFramework.Core.Utils;

namespace CenIT.CMS.Module.BackEnd.Cores.Models
{
    // theo mẫu module LichCongTacViewFile
    public class LCT_Lich : BaseModel
    {
        public LCT_Lich()
        {
            this.WeekCurrent = EWeekISO.GetWeek(DateTime.Today);
        }

        public LCT_Lich(WeekISO wk)
        {
            this.WeekCurrent = wk;
        }

        public int LichId { get; set; }

        [CustomRequired]
        [CustomDisplayName("LCT_Lich_LanhDaoId")]
        public int LanhDaoId { get; set; }

        [CustomRequired]
        [CustomDisplayName("LCT_Lich_Nam")]
        public int Nam { get; set; }

        [CustomRequired]
        [CustomDisplayName("LCT_Lich_Tuan")]
        public int Tuan { get; set; }

        [CustomDisplayName("LCT_Lich_ChinhThuc")]
        public bool ChinhThuc { get; set; } = true;

        [CustomRequired]
        [CustomDisplayName("LCT_Lich_PathFile")]
        public string PathFile { get; set; }

        public string TenFile { get; set; }
        public string KieuFile { get; set; }
        public DateTime NgayCapNhat { get; set; } = DateTime.Now;

        // bonus

        // chuyên dùng để view và điều chỉnh tăng / giảm
        private WeekISO _WeekCurrent;
        public WeekISO WeekCurrent
        {
            get
            {
                return _WeekCurrent;
            }
            set
            {
                _WeekCurrent = value;
                if (_WeekCurrent != null)
                {
                    Nam = _WeekCurrent.WeekYear;
                    Tuan = _WeekCurrent.WeekNumber;
                }
            }
        }
        public HttpPostedFileBase LichFileBase { get; set; }
        public string UploadExtensions { get; set; } = (ConfigurationManager.AppSettings["ExtensionLich"] ?? ".pdf");
        public string ViewerSrc { get; set; }
        //public List<ListItem> ListNam { get; set; } = new List<ListItem>();
        //public List<WeekISO> ListTuan { get; set; } = new List<WeekISO>();
        public List<LCT_LanhDao> ListLanhDao { get; set; } = new List<LCT_LanhDao>();
    }
}