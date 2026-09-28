using TSFramework.App.Attributes;
using TSFramework.App.Models;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.QuanLyKhaoSat
{
    public class SurveyOptionsModel: BaseModel
    {
        public int SurveyOptionID { get; set; }
        public int SurveyID { get; set; }
        [CustomDisplayName("Option_Label_ViewOrder")]
        [CustomRequired]
        public int ViewOrder { get; set; }
        [CustomDisplayName("Option_Label_Name")]
        [CustomRequired]
        public string OptionName { get; set; }
        [CustomDisplayName("Option_Label_Vote")]
        public int Votes { get; set; }
        [CustomDisplayName("Option_Label_IsCorrect")]
        public bool IsCorrect { get; set; }
    }
}