using System.ComponentModel;

namespace TSFramework.Core.Enums
{
    public enum EnumProcessType
    {
        [Description("Add")] Add = 1,
        [Description("Edit")] Edit = 2,
        [Description("Delete")] Delete = 3,
        [Description("Approve")] Approve = 8,
        [Description("Common_DataExisted")] DataExisted = 4,
        [Description("Common_DataNotExist")] DataNotExist = 5,
        [Description("Common_NonFormat")] NonFormat = 6,
        [Description("Common_DataLimit")] DataLimit = 7
    }
}