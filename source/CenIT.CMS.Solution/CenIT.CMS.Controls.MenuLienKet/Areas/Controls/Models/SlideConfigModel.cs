using System.Collections.Generic;
using CenIT.CMS.Core.Models;

namespace CenIT.CMS.Controls.MenuLienKet.Areas.Controls.Models
{
    public class SlideConfigModel : ConfigControlModel
    {
        public SlideConfigModel()
        {
            ListItems = new List<SlideItemModel>();
        }

        //public int Ordinal { get; set; }
        //public int Width { get; set; } = 6;
        //public Guid? PanelId { get; set; }
        //public Guid? ControlId { get; set; }
        public List<SlideItemModel> ListItems { get; set; }

    }
}