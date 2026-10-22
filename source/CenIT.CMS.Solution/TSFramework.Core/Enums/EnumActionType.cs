using System;
using System.ComponentModel;

namespace TSFramework.Core.Enums
{
    [Flags]
    public enum EnumActionType
    {
        [Description("View")] View = 1,
        [Description("Add")] Add = 2,
        [Description("Edit")] Edit = 4,
        [Description("Delete")] Delete = 8,
        // [P1 PERM-04] Mở rộng các loại quyền nghiệp vụ Portal
        [Description("Approve")] Approve = 16,
        [Description("Publish")] Publish = 32,
        [Description("Permission")] Permission = 64,
        [Description("Export")] Export = 128
    }
}
