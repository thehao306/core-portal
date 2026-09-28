using System.Collections.Generic;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai
{
    /// <summary>
    /// Model tim kiem o trang chu
    /// </summary>
    public class SearchArticleModel
    {
        public int id { get; set; } = 0;
        public string tg { get; set; }
        public string q { get; set; }
        public string m { get; set; }
        public List<CatModel> lsCats { get; set; }
    }
    /// <summary>
    /// Danh sach chuyen muc
    /// </summary>
    public class CatModel
    {
        public string CatID { get; set; }
        public string CatName { get; set; }
        public int SoLuong { get; set; }
        public string ActionViewAll { get; set; }
        public string tg { get; set; }
        public string q { get; set; }
        public string m { get; set; }
        public List<ArticleGroupByCat> lsArticles { get; set; }
    }

    /// <summary>
    /// Danh sach tin bài
    /// </summary>
    public class ArticleGroupByCat
    {
        public string CatID { get; set; }
        public string CatName { get; set; }
        public string Headline { get; set; }
        public int ID { get; set; }
        public string DESCRIPTION { get; set; }
        public int SoLuong { get; set; }
    }
}