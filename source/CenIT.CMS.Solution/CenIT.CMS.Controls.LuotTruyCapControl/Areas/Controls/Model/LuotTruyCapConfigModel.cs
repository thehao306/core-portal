using CenIT.CMS.Core.Models;
using CenIT.CMS.Module.BackEnd.Cores.Models.XemLuotTruyCap;

namespace CenIT.CMS.Controls.LuotTruyCapControl.Areas.Controls.Model
{
    public class LuotTruyCapConfigModel: ConfigControlModel
    {
        public int DangTruyCap { get; set; }
        public LuotTruyCapModel data { get; set; }
    }
}