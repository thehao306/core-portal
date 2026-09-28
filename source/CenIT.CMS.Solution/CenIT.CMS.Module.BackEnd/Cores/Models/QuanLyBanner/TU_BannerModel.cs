using System.Collections.Generic;
using System.Configuration;
using System.Web;
using System.Web.UI.WebControls;
using System.Web.Mvc;
using TSFramework.App.Attributes;
using TSFramework.App.Models;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.QuanLyBanner
{
    public class TU_BannerModel : BaseModel
    {
        public int Banner_ID { get; set; }
        public string URL_Image { get; set; }

        [CustomRequired]
        [CustomDisplayName("Language_Title")]
        public string LanguageKey { get; set; } = "";

        public List<SelectListItem> lstNgonNgu { get; set; } = new List<SelectListItem>
        {
            new SelectListItem
            {
                Text = "Tiếng Việt",
                Value = "vi-VN"
            },
            new SelectListItem
            {
                Text = "Tiếng Anh",
                Value = "en-US"
            }
        };

        [CustomDisplayName("Banner_Label_Link")]
        [CustomRequired]
        public string Link_Banner { get; set; }

        [CustomDisplayName("Banner_Label_Description")]
        [CustomRequired]
        public string DescriptionBanner { get; set; }

        [CustomDisplayName("Banner_Label_Type")]
        [CustomRequired]
        public int? Type_Banner { get; set; }

        public List<ListItem> ListTypeBanner = new List<ListItem>
        {
            new ListItem { Value = "0", Text = "Dạng trượt (slide)" },
            new ListItem { Value = "1", Text = "Dạng lưới (grid)" }
        };

        [CustomDisplayName("Banner_Label_TagName")]
        [CustomRequired]
        public string TagName { get; set; }
        public double? NumberOrder { get; set; }
        public int? NumberShow { get; set; }

        [CustomDisplayName("Banner_Label_Show")]
        public bool Is_Show { get; set; }
        public string UserName { get; set; }
        public HttpPostedFileBase ImageFileBase { get; set; }

        [CustomDisplayName("Banner_Label_URL")]
        public string Name_Image { get; set; }

        public string UploadExtensions { get; set; } = (ConfigurationManager.AppSettings["ExtensionAnh"] ?? ".jpeg,.png,.gif,.jpg");
    }

    public class TU_BannerGetAllTagModel
    {
        public string TagName { get; set; }
        public string LanguageKey { get; set; }
    }
}