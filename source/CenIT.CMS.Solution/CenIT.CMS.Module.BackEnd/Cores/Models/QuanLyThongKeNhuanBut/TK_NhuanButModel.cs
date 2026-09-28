using System;
using TSFramework.App.Models;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.QuanLyThongKeNhuanBut
{
    public class TK_NhuanButModel : BaseModel
    {
        public int ID { get; set; }
        public string CatID { get; set; }
        public string Headline { get; set; }
        public string Content { get; set; }
        public string Writer { get; set; }
        public DateTime? ScheduleDate { get; set; }
        public string TheLoai_ID { get; set; }
        public int SumImage { get; set; } = 0;
        public double ImgPrice { get; set; } = 0;
        public double ThanhTien { get; set; } = 0;
        public double NhuanBut { get; set; } = 0;

        public double SoLuong { get; set; } = 0;    // số lượng tin bài được tính theo hệ số nhuận bút
        public string ButDanh { get; set; }
        public string BoPhan { get; set; }
        public string KyHieu { get; set; }
        public string TenTheLoai { get; set; }
        public string NguoiNhap { get; set; }

    }
}