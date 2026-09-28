using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using CenIT.CMS.Module.BackEnd.Cores.Models.DiSanVanHoa;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.DiSanVanHoa
{
    public class DSVH_TraCuuModel
    {
        public string Keyword { get; set; }

        public string CatID { get; set; } 

        public int? CapDiTich_ID { get; set; }

        public int? DiaBan_ID { get; set; }

        public int? LoaiHinhDS_ID { get; set; }

        public List<Cate_CapDiTichModel> CapDiTichIDs { get; set; }

        public List<Cate_DiaBanModel> DiaBanIDs { get; set; }

        public List<Cate_LoaiHinhDiTichModel> LoaiHinhDiTichIDs { get; set; }
        public List<CatDSVHModel> lsCats { get; set; }
    }

    public class CatDSVHModel
    {
        public string CatID { get; set; }
        public string CatName { get; set; }
        public string ImageUrl { get; set; }
        public int SoLuong { get; set; }
        public int? CapDiTich_ID { get; set; }
        public int? DiaBan_ID { get; set; }
        public int? LoaiHinhDS_ID { get; set; }
        public List<ArticleDSVHGroupByCat> lsArticles { get; set; }
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public int PageSize { get; set; }
        public int TotalItems { get; set; }
    }

    /// <summary>
    /// Danh sach tin bài
    /// </summary>
    public class ArticleDSVHGroupByCat
    {
        public string CatID { get; set; }
        public string CatName { get; set; }
        public string Headline { get; set; }
        public int ID { get; set; }
        public string DESCRIPTION { get; set; }
        public int SoLuong { get; set; }

        public string ImageUrl { get; set; }
    }
}