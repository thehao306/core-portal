using System.Collections.Generic;
using System.Configuration;
using TSFramework.App.Models;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriVanBan.ModelView
{
    public class FileUploadViewModel : BaseModel
    {
        public int VBID { get; set; }
        public string UploadExtensions { get; set; } = (ConfigurationManager.AppSettings["ExtensionVanBan"] ?? ".pdf,.txt,.doc,.docx,.xls,.xlsx,.ppt,.pptx,.zip,.rar,.jpg,.jpeg,.png,.gif,.mp3,.mp4");
        public List<VbFileUploadModel> ListFileUploads { get; set; } = new List<VbFileUploadModel>();
    }
}