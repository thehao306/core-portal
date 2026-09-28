using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using TSFramework.App.Attributes;
using TSFramework.App.Models;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.DiSanVanHoa
{
    public class LCT_NgayKhoaDangKyModel : BaseSearchModel
    {
        //ID 
        public int ID { get; set; }
        //Date 
        [CustomRequired]
        [CustomDisplayName("NgayKhoaDangKy_Date")]
        public DateTime Date { get; set; }
        //Reason 
        [CustomRequired]
        [CustomDisplayName("NgayKhoaDangKy_Reason")]
        public string Reason { get; set; }
        //IsDeleted 
        public bool IsDeleted { get; set; }
        //NgayTao 
        public DateTime NgayTao { get; set; }
        //NguoiTao 
        public string NguoiTao { get; set; }
        //NgayCapNhat 
        public DateTime NgayCapNhat { get; set; }
        //NguoiCapNhat 
        public string NguoiCapNhat { get; set; }
        public int DateNumber { get; set; }
        public string DiaDiemBiKhoaIDs { get; set; }
        public List<int> SelectedDiaDiem { get; set; } = new List<int>();
        public string TenCacDiaDiemBiKhoa { get; set; }
    }
}