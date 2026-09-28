using System.Collections.Generic;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai
{

    /// <summary>
    /// bang lien ket bai viet
    /// </summary>
    public class QTTBNewsRelatedModel
    {
        public int HanhDong { get; set; }
        public int NewsID   { get; set; }
        public int NewsIDMap   { get; set; }
        public string HeadlineMap { get; set; }
    }

    public class QTTBNewsRelatedSearchModel
    {
        public int NewsID { get; set; } = 0;
        public string CatID { get; set; }
        public List<QTTBChuyenMucModel> ListChuyenMucs { get; set; }
        public string TieuDe { get; set; }
    }
}