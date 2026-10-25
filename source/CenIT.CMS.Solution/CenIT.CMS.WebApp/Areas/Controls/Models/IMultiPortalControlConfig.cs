using System;

namespace CenIT.CMS.WebApp.Areas.Controls.Models
{
    /// <summary>
    /// [Mục 6] Giao diện cấu hình phạm vi hiển thị dữ liệu cho 1 hoặc nhiều Portal trên các Control.
    /// </summary>
    public interface IMultiPortalControlConfig
    {
        /// <summary>
        /// Chế độ phạm vi Portal:
        /// 0: Chỉ Portal hiện tại (CurrentPortal)
        /// 1: Các Portal được chọn (SelectedPortals)
        /// 2: Tất cả các Portal đang hoạt động (AllPortals)
        /// </summary>
        int PortalScopeMode { get; set; }

        /// <summary>
        /// Danh sách PortalId được chọn (định dạng CSV, ví dụ: "0,1,2")
        /// </summary>
        string TargetPortalIds { get; set; }
    }
}
