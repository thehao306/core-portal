using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;
using System;
using System.Collections.Generic;
using TSFramework.App.Attributes;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.QuanLyThongKeNhuanBut
{
    public class TK_NhuanButSearchModel
    {
        [CustomDisplayName("TKNB_DateStart")]
        public DateTime? DateStart { get; set; } = DateTime.Today.AddMonths(-1);

        [CustomDisplayName("TKNB_DateEnd")]
        public DateTime? DateEnd { get; set; } = DateTime.Today;

        [CustomDisplayName("TKNB_Author")]
        public string Writer { get; set; } = null;

        public List<QTTBTacGiaModel> ListAuthors = new List<QTTBTacGiaModel>();
    }
}