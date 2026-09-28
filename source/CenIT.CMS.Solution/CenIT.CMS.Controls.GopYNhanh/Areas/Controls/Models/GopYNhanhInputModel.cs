using System;
using System.ComponentModel.DataAnnotations;

namespace CenIT.CMS.Controls.GopYNhanh.Areas.Controls.Models
{
    public class GopYNhanhInputModel
    {
        public Guid? ControlId { get; set; }
        public string Culture { get; set; }

        [Display(Name = "Họ tên")]
        public string FullName { get; set; }

        [Display(Name = "Email")]
        public string Email { get; set; }

        //[Display(Name = "Điện thoại")]
        //public string Phone { get; set; }

        [Display(Name = "Nội dung ")]
        public string Content { get; set; }

        public string CaptchaInputText { get; set; }
    }
}
