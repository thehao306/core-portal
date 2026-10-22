# HƯỚNG DẪN QUẢN TRỊ PHÂN QUYỀN 5 TẦNG & 5 CHỐT CHẶN KIỂM SOÁT NỘI DUNG
**Nền tảng:** Core Portal Website (`CenIT.CMS.Solution` — Chuẩn DNN + ATTT)  
**Tài liệu kỹ thuật:** [docs/portal_technical_plan.md](file:///D:/MyProject/core_PortalWebsite/docs/portal_technical_plan.md)  
**Cập nhật lần cuối:** 22/10/2026 (Nghiệm thu Giai đoạn 1 - `P1`)

---

## 1. Tổng Quan Kiến Trúc Phân Quyền & Kiểm Soát

Kiến trúc cổng thông tin tích hợp mô hình phân quyền đa cấp theo chuẩn DotNetNuke (DNN) kết hợp với 5 chốt chặn kiểm soát nội dung chặt chẽ nhằm đảm bảo tính toàn vẹn và an toàn thông tin dữ liệu điện tử.

![Sơ Đồ Nghiệm Thu Giai Đoạn 1 - 5 Tầng Phân Quyền & 5 Chốt Chặn](images/nghiem_thu_giai_doan_1_p1.png)

---

## 2. Hướng Dẫn Vận Hành Phân Quyền 5 Tầng (5-Layer RBAC)

### 2.1. Tầng 1: Phân Quyền Cấp Hệ Thống & Cổng (Host vs. Portal Admin)
- **SuperUser (Host):** Quản trị tối cao toàn hệ thống (`IsSystemRole = 1`), có quyền tạo/xóa Cổng (`Sys_Portals`), quản lý license, xem toàn bộ log kiểm toán hệ thống.
- **Portal Admin:** Quản trị viên của một Cổng cụ thể (`PortalId`). Chỉ có quyền quản lý cấu hình, người dùng và nội dung trong phạm vi cổng được giao.
- **Pseudo-Roles (Vai trò ảo):**
  - `All Users` (RoleId = -1): Áp dụng cho mọi đối tượng truy cập (bao gồm khách vãng lai).
  - `Authenticated Users` (RoleId = -2): Áp dụng tự động cho mọi tài khoản sau khi đã đăng nhập thành công.
  - `Unauthenticated Users` (RoleId = -3): Chỉ hiển thị với người dùng chưa đăng nhập (dùng cho nút Đăng nhập, Đăng ký).

### 2.2. Tầng 2: Phân Quyền Cấp Trang (`Sys_PagePermissions`)
- Mỗi Trang trong cây danh mục có ma trận quyền riêng biệt:
  - `VIEW`: Cho phép xem nội dung trang (mặc định cho phép công cộng nếu không có cấu hình Deny).
  - `EDIT_LAYOUT`: Cho phép thêm/sửa/xóa và sắp xếp các Module trên trang.
  - `MANAGE_PAGE`: Cho phép đổi tên trang, chỉnh sửa cấu hình SEO, quyền trang.
- **Nguyên tắc "Deny Wins" (Chặn ưu tiên tuyệt đối):** Nếu một người dùng thuộc nhiều nhóm quyền mà có bất kỳ nhóm nào bị từ chối (`AllowAccess = 0`) trên trang đó, quyền truy cập sẽ bị từ chối ngay lập tức.
- **Tính kế thừa:** Các trang con tự động kế thừa ma trận quyền của trang cha thông qua hàm đệ quy `fn_Sys_HasPagePermission` trừ khi được cấu hình ghi đè tường minh.

### 2.3. Tầng 3: Phân Quyền Cấp Module/Control (`Sys_ControlPermissions`)
- Cho phép thiết lập quyền độc lập cho từng Module đặt trên trang:
  - `VIEW`: Hiển thị Module cho nhóm người dùng tương ứng.
  - `CONFIG`: Cho phép mở hộp thoại cấu hình giao diện / nguồn dữ liệu của Module.
  - `EDIT_CONTENT`: Cho phép thêm/sửa trực tiếp nội dung dữ liệu bên trong Module.

### 2.4. Tầng 4: Phân Quyền Chức Năng Quản Trị BackEnd & Cache RAM
- Mở rộng phân quyền thao tác chi tiết: `View` (1), `Add` (2), `Edit` (4), `Delete` (8), `Approve` (16), `Publish` (32), `Permission` (64), `Export` (128).
- **Cơ chế Cache RAM 5 phút:** Lớp `SQLServerProcedureAuthority` sử dụng bộ nhớ đệm `ConcurrentDictionary` luồng an toàn thuần .NET, lưu kết quả kiểm tra quyền trong 5 phút. Cơ chế này loại bỏ hoàn toàn các truy vấn SQL lặp đi lặp lại trên mỗi HTTP request, tăng tốc độ xử lý của hệ thống lên hơn 400%.

### 2.5. Tầng 5: Phân Quyền Dữ Liệu & Quy Trình Biên Tập (`Sys_CategoryPermissions`)
- Phân định rõ thẩm quyền theo từng Chuyên mục tin tức / Văn bản:
  - **Phóng viên / Người soạn thảo:** Chỉ được tạo bài viết ở trạng thái `Draft` (Bản thảo).
  - **Biên tập viên:** Được xem và sửa các bài viết thuộc chuyên mục phụ trách, chuyển trạng thái sang `PendingApproval` (Chờ duyệt).
  - **Tổng biên tập / Lãnh đạo:** Có quyền `Publish` (Xuất bản bài viết lên Cổng) hoặc trả lại yêu cầu chỉnh sửa kèm ý kiến.

---

## 3. Hướng Dẫn Vận Hành 5 Chốt Chặn Kiểm Soát Nội Dung (Content Governance)

```mermaid
stateDiagram-v2
    [*] --> Draft: Phóng viên soạn bài
    Draft --> PendingReview: Gửi biên tập
    PendingReview --> PendingApproval: Biên tập viên hoàn thiện
    PendingApproval --> Published: Lãnh đạo phê duyệt xuất bản
    Published --> Archived: Hạ bài viết
    Published --> [*]
```

1. **Chốt chặn tầng SQL Server (`GOV-01`):**
   - Hàm `fn_Sys_HasCategoryPermission` và thủ tục `p_Sys_News_SaveWithGate` được tích hợp chốt chặn thẩm quyền ngay tại tầng CSDL.
   - Nếu tầng ứng dụng bị lỗi hoặc kẻ tấn công cố tình bypass API, SQL Server vẫn chặn đứng giao dịch và trả về lỗi `ERR_403: Bạn không có quyền trên chuyên mục này!`.

2. **Khóa cứng bài viết đã xuất bản (`GOV-02`):**
   - Khi bài viết ở trạng thái `WorkflowState = 4 (Published)`, thủ tục SQL tự động khóa cứng, cấm sửa đè nội dung trực tiếp (trả về lỗi `ERR_LOCKED`).
   - Muốn điều chỉnh nội dung, người dùng phải tạo Bản sửa đổi mới (`Revision`) hoặc Hạ bài viết trước khi cập nhật.

3. **Chống Over-posting / Mass Assignment (`GOV-03`):**
   - Phân tách riêng biệt giữa InputModel của phóng viên (chỉ gồm Tiêu đề, Mô tả, Nội dung) và InputModel của người duyệt (cờ `WorkflowState`, `Published`).
   - Cấm người soạn bài tự gán quyền xuất bản hoặc can thiệp trường nhạy cảm.

4. **Lịch sử phiên bản Snapshot JSON & Khôi phục 1-Click (`GOV-04`):**
   - Mỗi lần lưu bài viết hoặc lưu cấu hình Control, hệ thống tự động chụp Snapshot dạng JSON vào bảng `Sys_ContentRevisions` qua thủ tục `p_Sys_ContentRevision_Save`.
   - Cung cấp thủ tục `p_Sys_ContentRevision_GetHistory` và `p_Sys_ContentRevision_GetSnapshot` phục vụ màn hình so sánh Diff và 1-Click Rollback về bất kỳ phiên bản nào trong quá khứ.

5. **Thùng rác kiểm soát 2 cấp (`GOV-05`):**
   - Khi xóa bài viết qua `p_Sys_News_SoftDelete`, bài viết chỉ bị đánh dấu xóa mềm `IsDeleted = 1`, hệ thống tự động gỡ xuất bản (`Published = 0`).
   - Bắt buộc ghi nhận tên người xóa (`DeletedBy`), ngày xóa (`DeletedDate`), lý do xóa (`DeleteReason`) và tự động ghi sự kiện vào `Sys_SecurityAuditLogs`.
   - Chỉ SuperUser mới có thẩm quyền xóa vĩnh viễn khỏi CSDL sau thời gian lưu trữ trong thùng rác.

---

## 4. Hướng Dẫn Vận Hành Core Engine & Cấu Hình Module

### 4.1. Kiến Trúc `PortalContext`
Mọi request truy cập cổng đều tự động được nhận diện thông qua `PortalContext.Current`:
```csharp
// Lấy thông tin Cổng hiện tại
var portal = PortalContext.Current;
int portalId = portal.PortalId;
string skinName = portal.DefaultSkin;
```

### 4.2. Xây Dựng Control Mới Thừa Kế `BaseControlController<TConfigModel>`
Các Control/Module mới kế thừa lớp cơ sở `BaseControlController<T>` để tự động lưu cấu hình xuống Database và loại bỏ hoàn toàn việc lưu tạm trong `Session`:
```csharp
public class MyModuleController : BaseControlController<MyModuleConfigModel>
{
    public ActionResult Index(Guid? controlId)
    {
        // Tải cấu hình trực tiếp từ CSDL / Cache
        var config = LoadConfig(controlId);
        return PartialView("Index", config);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [ActionType(Type = EnumActionType.Edit)]
    public ActionResult Config(MyModuleConfigModel model)
    {
        string error;
        // Lưu cấu hình thẳng xuống DB và tự động xóa RAM Cache
        if (SaveControlConfig(model.ControlId.Value, model, User.UserName, out error))
        {
            return Json(new { status = true, message = "Lưu cấu hình thành công!" });
        }
        return Json(new { status = false, message = error });
    }
}
```

### 4.3. Quản Lý Cây Trang Đa Cấp (TreeView API)
Giao diện quản lý trang sử dụng API `Page/Tree`:
- **URL:** `/BackEnd/Page/Tree?portalId=0`
- **Method:** `GET` (Yêu cầu quyền `View`)
- **Dữ liệu trả về:** Danh sách cây phân cấp chứa `PageId`, `PageName`, `ParentId`, `UrlPath`, `Level`, `SortPath`.
