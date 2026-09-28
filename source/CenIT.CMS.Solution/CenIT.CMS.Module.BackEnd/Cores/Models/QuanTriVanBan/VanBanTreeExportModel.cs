using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriVanBan
{
    public class VanBanTreeExportModel
    {
        [JsonProperty(Order = int.MinValue)]
        public string Ten_Du_Lieu { get; set; } = "ExportVanBan";
        public List<VB_LoaiVanBansExportModel> LoaiVanBans = new List<VB_LoaiVanBansExportModel>();
        public List<VB_NoiBanHanhExportModel> NoiBanHanhs = new List<VB_NoiBanHanhExportModel>();
        public List<VB_LinhVucsExportModel> LinhVucs = new List<VB_LinhVucsExportModel>();
        public List<VB_VanBansExportModel> VanBans = new List<VB_VanBansExportModel>();
        public List<VB_VanBan_LinhVucExportModel> VanBan_LinhVucs = new List<VB_VanBan_LinhVucExportModel>();
        public List<VB_FileUploadsExportModel> VanBan_FileUploads = new List<VB_FileUploadsExportModel>();
    }

    public class VB_VanBansExportModel
    {
        public int VBID { get; set; }
        public string TieuDe { get; set; }
        public string TomTat { get; set; }
        public string NoiDung { get; set; }
        public string TuKhoa { get; set; }
        public string SoKyHieu { get; set; }
        public DateTime NgayPhatHanh { get; set; }
        public int NguoiTao { get; set; }
        public DateTime NgayTao { get; set; }
        public int NguoiCapNhat { get; set; }
        public DateTime NgayCapNhat { get; set; }
        public string TheLoaiID { get; set; } = "{}";
        public string LoaiVanBanKey { get; set; } //public int LoaiVanBanID { get; set; }
        public string NoiBanHanhKey { get; set; } //public int NoiBanHanh { get; set; }
        public DateTime NgayHetHieuLuc { get; set; }
        public long LuotXem { get; set; }
        public long LuotTai { get; set; }
        public string VanBanKey { get; set; }
    }

    public class VB_FileUploadsExportModel
    {
        //public int FileID { get; set; }
        public string Ten { get; set; }
        public string NoiDungBase64 { get; set; } //public byte[] NoiDung { get; set; }
        public string KieuFile { get; set; }
        public string VanBanKey { get; set; } //public int VBID { get; set; }
    }

    public class VB_VanBan_LinhVucExportModel
    {
        public string VanBanKey { get; set; } //public int VBID { get; set; }
        public string LinhVucKey { get; set; } //public int LinhVucID { get; set; }
    }

    public class VB_LoaiVanBansExportModel
    {
        public string Ten { get; set; }
        public int ViTri { get; set; }
        public string LoaiVanBanKey { get; set; } //public int LoaiVanBanID { get; set; }
    }

    public class VB_NoiBanHanhExportModel
    {
        public string Ten { get; set; }
        public int ViTri { get; set; }
        public string NoiBanHanhKey { get; set; } //public int ID { get; set; }
    }

    public class VB_LinhVucsExportModel
    {
        public string Ten { get; set; }
        public int ViTri { get; set; }
        public string LinhVucKey { get; set; } //public int TheLoaiID { get; set; }
    }

}