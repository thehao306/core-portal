using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.Home
{
    public class TK_Author_CalMoneyModel
    {
        public string Writer { get; set; }
        public int SLHinhAnh { get; set; }          // số lượng hình ảnh được tính nhuận bút
        public double TienHinhAnh { get; set; }     
        public int SLTinBai { get; set; }           // số lượng tin bài
        public double TienTinBai { get; set; }      // tiền theo số lượng tin bài
        public double ThanhTien { get; set; }

        public double SoLuong { get; set; } = 0;    // số lượng tin bài được tính theo hệ số nhuận bút
        public string ButDanh { get; set; }    // phường, xã, sở...
        public string BoPhan { get; set; }          // phòng, ban...

    }
}