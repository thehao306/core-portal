using System;
using System.Collections.Generic;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai
{
    public class QTTBDangKyNhanTinModel
    {
        public int ID { get; set; }
        public string CatID { get; set; }
        public string Headline { get; set; }
        public string Link { get; set; }
        public DateTime? ScheduleDate { get; set; }
        public string EmailList { get; set; }
    }

    public class DangKyNhanTinJobLogModel
    {
        public int ID { get; set; }
        public string Email { get; set; }
        public DateTime? Time { get; set; }
        public int count { get; set; }
        public string ListIDNews { get; set; }

    }

    public class EmailRegisterModel
    {
        public int ID { get; set; }
        public string Email { get; set; }
    }

    public class NewsSendforRegisterModel
    {
        public string HostUrl { get; set; }
        public string SupportEmail { get; set; }
        public string EmailRegister { get; set; }

        public List<NewsLinkModel> ListNews { get; set; }

        //public List<string> listLink { get; set; }
    }

    public class NewsLinkModel
    {
        public string linkNew { get; set; }
        public string Headline { get; set; }
    }

}