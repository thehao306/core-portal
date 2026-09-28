using CenIT.CMS.Module.BackEnd.Cores.Models.TheLoaiTinBai;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using TSFramework.App.Models;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai
{
    /*
    public class TinBaiTreeExportModel
    {
        [JsonProperty(Order = int.MinValue)]
        public string Ten_Du_Lieu { get; set; } = "ExportTinBai";
        public List<News_CategoryExportModel> ChuyenMucs { get; set; } = new List<News_CategoryExportModel>();
        public List<News_TheLoaiTinBaiExportModel> TheLoais { get; set; } = new List<News_TheLoaiTinBaiExportModel>();
        public List<News_TagsExportModel> Tags { get; set; } = new List<News_TagsExportModel>();
        public List<News_AuthorExportModel> TacGias { get; set; } = new List<News_AuthorExportModel>();
        public List<News_NewsExportModel> TinBais { get; set; } = new List<News_NewsExportModel>();
        public List<News_Tags_NewsExportModel> TinBai_Tags { get; set; } = new List<News_Tags_NewsExportModel>();
        public List<News_MucLucExportModel> TinBai_MucLucs { get; set; } = new List<News_MucLucExportModel>();
        public List<News_MapExportModel> TinBai_TinLienQuans { get; set; } = new List<News_MapExportModel>();
        public List<News_DanhGiaExportModel> TinBai_DanhGias { get; set; } = new List<News_DanhGiaExportModel>();
    }
    */
    public class TinBaiTreeExportModel_v2 {
        [JsonProperty(Order = int.MinValue)]
        public string Ten_Du_Lieu { get; set; } = "ExportTinBai";
        public List<News_CategoryExportModel> ChuyenMucs { get; set; } = new List<News_CategoryExportModel>();
        public List<News_TheLoaiTinBaiExportModel> TheLoais { get; set; } = new List<News_TheLoaiTinBaiExportModel>();
        public List<News_NewsExportModel> TinBais { get; set; } = new List<News_NewsExportModel>();
        public List<News_Tags_NewsExportModel> TinBai_Tags { get; set; } = new List<News_Tags_NewsExportModel>();
        public List<News_MucLucExportModel> TinBai_MucLucs { get; set; } = new List<News_MucLucExportModel>();
    }
    public class News_CategoryExportModel
    {
        public string CatID { get; set; }
        public string CatName { get; set; }
        public string ParentID { get; set; }
        public string Description { get; set; }
        public int OrderNumber { get; set; }
        public int DesktopListID { get; set; }
        public int DesktopViewID { get; set; }
        public int NewsID { get; set; }
        public int PortalID { get; set; }
        public string CategoryCode { get; set; } = "";
        public bool PublicRss { get; set; }
        public bool Visible { get; set; }
        public string CatKey { get; set; }
    }
    /*
    public class News_AuthorExportModel
    {
        public int ID { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Note { get; set; }
        public bool IsLock { get; set; }
        public bool IsCalMoney { get; set; }
    }

 

    public class News_DanhGiaExportModel
    {
        public int DanhGiaID { get; set; }
        public int NewsID { get; set; }
        public int DiemDanhGia { get; set; }
    }

    public class News_MapExportModel
    {
        public int NewsID { get; set; }
        public int NewsIDMap { get; set; }
    }
    */
    public class News_MucLucExportModel
    {
        // sql table News_News_MucLuc
        public string UniqueKey { get; set; }
        //public long MucLuc_ID { get; set; }
        public string MaMucLuc { get; set; }
        public string TenMucLuc { get; set; }
        public long MucLuc_Cha_ID { get; set; }
        public int ThuTu { get; set; }
        public string SapXep { get; set; }
        public int LevelMucLuc { get; set; }
        public string TaoBoi { get; set; }
        public DateTime NgayTao { get; set; }
        public string CapNhatBoi { get; set; }
        public DateTime NgayCapNhat { get; set; }
        public string NoiDungLuaChon { get; set; }
    }

    public class News_NewsExportModel
    {
        //public int ID { get; set; } ver2 bỏ ID
        public string CatID { get; set; }
        public string Headline { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public string Source { get; set; }
        public bool AllowComment { get; set; }
        public bool Published { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreateID { get; set; }
        public DateTime ModifyDate { get; set; }
        public int ModifyID { get; set; }
        public int TotalView { get; set; }
        public string Content { get; set; }
        public string KeyWords { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Feature { get; set; }
        public string Writer { get; set; }
        public string DonVi { get; set; }
        public int FromOuter { get; set; } = 100; // dùng làm [Hệ số nhuận bút] (đơn vị phần trăm)
        public bool PostFace { get; set; }
        public bool AllowShare { get; set; }
        public string ImageDesc { get; set; }
        public int StatusType { get; set; }
        public DateTime ScheduleDate { get; set; }
        public bool IsSetAlarm { get; set; }
        public string UniqueKey { get; set; }
        public string TheLoai_ID { get; set; }
        public string ImageFbUrl { get; set; }
        public bool Infographic { get; set; }
        public bool ToiUuAnhDaiDien { get; set; }
    }

    public class News_Tags_NewsExportModel
    {
        // sql table: TU_Tags_News
        public string UniqueKey { get; set; } // uniquekey cua tin bai
        public string TagsName { get; set; } // ten tag
        //public int Tags_ID { get; set; }
        //public int News_ID { get; set; }
    }
    public class News_TheLoaiTinBaiExportModel
    {
        // sql table: TU_TheLoaiTinBai
        //public int TheLoai_ID { get; set; }
        public string KyHieu { get; set; }
        public double NhuanBut { get; set; }
        public DateTime NgayApDung { get; set; }
        public string TenTheLoai { get; set; }
        public string NguoiTao { get; set; }
        public DateTime NgayTao { get; set; }
        public string NguoiCapNhat { get; set; }
        public DateTime NgayCapNhat { get; set; }
        public string TheLoaiKey { get; set; }
    }
    /*
    public class News_TagsExportModel
    {
        // sql table: TU_Tags
        public int Tags_ID { get; set; }
        public string TagsName { get; set; }
        public string UserCreated { get; set; }
        public string UserUpdated { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime DateUpdated { get; set; }
    }
   
    */

    /// <summary>
    /// Model tim kiem chuc nanwg export tin bai
    /// </summary>
    public class ExportNewsSearchModel
    {
        public DateTime DateStart { get; set; } = DateTime.Today;
        public DateTime DateEnd { get; set; } = DateTime.Today;
    }

    /// <summary>
    /// Model import file tin bai
    /// </summary>
    public class ImportNewsViewModel
    {
        public HttpPostedFileBase FileDataImport { get; set; }
    }

}