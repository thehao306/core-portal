using System;
using System.Collections.Generic;
using TSFramework.App.Attributes;
using TSFramework.App.Models;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai
{
    public class QTTBMucLucModel : BaseModel
    {
        public string UniqueKey { get; set; }
        public long MucLuc_ID { get; set; }
        [CustomRequired]
        [CustomDisplayName("QTTBMucLuc_MaMucLuc")]
        public string MaMucLuc { get; set; }
        [CustomRequired]
        [CustomDisplayName("QTTBMucLuc_TenMucLuc")]
        public string TenMucLuc { get; set; }
        public List<QTTBMucLucChaModel> lst_MucLucCha = new List<QTTBMucLucChaModel>();
        public long MucLuc_Cha_ID { get; set; }
        public int ThuTu { get; set; } = 1;
        public string SapXep { get; set; }
        public int LevelMucLuc { get; set; }
        public string TaoBoi { get; set; }
        public DateTime NgayTao { get; set; }
        public string CapNhatBoi { get; set; }
        public DateTime NgayCapNhat { get; set; }
        public string NoiDungLuaChon { get; set; }

        public List<QTTBMucLucModel> MucLucs = new List<QTTBMucLucModel>();
    }

    public class QTTBMucLucChaModel : BaseModel
    {
        public long MucLuc_ID { get; set; }
        public string TenMucLuc { get; set; }
    }
}