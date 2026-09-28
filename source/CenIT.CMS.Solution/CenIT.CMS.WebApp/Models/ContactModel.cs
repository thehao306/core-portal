using System.ComponentModel.DataAnnotations;
using System.Web;
using System.Web.Mvc;
using TSFramework.App.Attributes;

namespace CenIT.CMS.WebApp.Models
{
    public class ContactModel
    {
        //[CustomDisplayName("Contact_Name")]
        //[CustomRequired]
        public string ten { get; set; }

        //[CustomDisplayName("Contact_Email")]
        //[CustomRequired]
        public string email { get; set; }

        //[CustomDisplayName("Contact_Phone")]
        //[CustomRequired]
        public string phone { get; set; }

        //[CustomDisplayName("Contact_Title")]
        //[CustomRequired]
        public string title { get; set; }

        [AllowHtml]
        //[CustomDisplayName("Contact_Content")]
        //[CustomRequired]
        public string content { get; set; }

        public string AdminName { get; set; }

        public string HostUrl { get; set; }

        public string CaptchaInputText { get; set; }

        // tệp đính kèm gửi cùng liên hệ, không bắt buộc
        public HttpPostedFileBase[] TepDinhKem { get; set; }
    }

    /*
    public class SysContactEmailModel
    {
        [CustomDisplayName("Contact_Name")]
        [CustomRequired]
        public string ten { get; set; }

        [CustomDisplayName("Contact_Email")]
        [CustomRequired]
        public string email { get; set; }

        [CustomDisplayName("Contact_Title")]
        [CustomRequired]
        public string title { get; set; }

        [CustomDisplayName("Contact_Content")]
        [CustomRequired]
        public string content { get; set; }
    }
    */
}