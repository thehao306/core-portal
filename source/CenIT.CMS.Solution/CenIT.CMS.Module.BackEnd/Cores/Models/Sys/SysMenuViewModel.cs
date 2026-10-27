using System.Collections.Generic;
using TSFramework.App.Models;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.Sys
{
    public class SysMenuViewModel : BaseModel
    {
        public int Id { get; set; }
        public string ModuleName { get; set; }
        public string Name { get; set; }
        public int Position { get; set; } = 1;
        public int LevelMenu { get; set; } = 1;
        public string Depth { get; set; }
        public string Link { get; set; }
        public string Icon { get; set; }
        public int FunctionActionId { get; set; }

        public new int? TotalRow { get; set; } = 0;

        public List<SysMenuViewModel> Childs { get; set; }

        public int TotalSubFunctionsCount
        {
            get
            {
                if (Childs != null && Childs.Count > 0)
                {
                    int count = 0;
                    foreach (var c in Childs)
                    {
                        if (c.Childs != null && c.Childs.Count > 0)
                        {
                            count += c.TotalSubFunctionsCount;
                            if (!string.IsNullOrEmpty(c.Link) && c.Link != "#") count++;
                        }
                        else
                        {
                            count++;
                        }
                    }
                    return count;
                }
                return (!string.IsNullOrEmpty(Link) && Link != "#") ? 1 : 0;
            }
        }
    }
}