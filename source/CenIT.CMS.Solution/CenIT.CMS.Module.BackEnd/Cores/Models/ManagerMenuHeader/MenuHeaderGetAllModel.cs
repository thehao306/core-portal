using TSFramework.App.Models;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.ManagerMenuHeader
{
    public class MenuHeaderGetAllModel : BaseModel
    {
        public int Menu_ID { get; set; }
        public string NameMenu { get; set; }
        public string LinkURL { get; set; }
        public int ParentID { get; set; }
    }
}