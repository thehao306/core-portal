using TSFramework.App.Models;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.QuanLyKhaoSat
{
    public class SurveyResultsModel: BaseModel
    {
        public int SurveyResultID { get; set; }
        public int SurveyOptionID { get; set; }
        public int UserID { get; set; }
    }
}