# HƯỚNG DẪN SỬ DỤNG: THÊM PANEL, KÉO THẢ PANEL VÀ CHÈN CONTROL TRỰC QUAN TRÊN WEBSITE

> **Đối tượng áp dụng:** Quản trị viên Hệ thống (`admin`, `quantri`, `admindisan` và các tài khoản có quyền biên tập bố cục trang).  
> **Phạm vi áp dụng:** Trang chủ (`http://portal.tdt.vn/`) và tất cả các trang chuyên đề ngoài giao diện cổng (FrontEnd).

---

## 1. KHÁI NIỆM CƠ BẢN (HIỂU TRONG 30 GIÂY)

Giao diện của mỗi trang trên Cổng Thông tin Điện tử được ghép từ 2 thành phần chính theo chuẩn lưới **12 cột (Bootstrap Grid)**:

1. **Panel (Khung vùng bố cục):**
   - Là các "chiếc hộp lớn" chia mặt bằng của trang (ví dụ: cột trái rộng `9/12`, cột phải rộng `3/12`, hoặc băng ngang rộng `12/12` toàn màn hình).
   - Mỗi trang có thể có nhiều Panel xếp cạnh nhau hoặc xếp chồng lên nhau.
2. **Control / Module (Khối chức năng hiển thị):**
   - Là các tiện ích nằm **bên trong Panel** (ví dụ: *Tin nổi bật, Tin theo chuyên mục, Banner quảng cáo, Văn bản mới, Lịch công tác, Video, Thống kê ngân sách...*).
   - Một Panel có thể chứa 1 hoặc nhiều Control xếp nối tiếp nhau.

```
+-------------------------------------------------------------------+
| THANH CÔNG CỤ PORTAL BUILDER (Đầu trang)                          |
| [Layout Mode]  [+ Thêm Panel] [Kéo thả Control] [+ Thêm Module] [Lưu]|
+-------------------------------------------------------------------+
| +-- PANEL 1 (Độ rộng: 9/12 cột) --+  +-- PANEL 2 (3/12 cột) ----+ |
| | [<-> Kéo thả Panel (Content)]   |  | [<-> Kéo thả Panel (Right)]| |
| | +-----------------------------+ |  | +-----------------------+ | |
| | | Control: Tin nổi bật (12/12)| |  | | Control: Thông báo    | | |
| | +-----------------------------+ |  | +-----------------------+ | |
| | | Control: Tin chuyên mục     | |  | | Control: Banner dọc   | | |
| | +-----------------------------+ |  | +-----------------------+ | |
| +---------------------------------+  +---------------------------+ |
+-------------------------------------------------------------------+
```

---

## 2. ĐIỀU KIỆN ĐỂ HIỂN THỊ CHẾ ĐỘ KÉO THẢ

1. **Bước 1:** Đăng nhập vào trang quản trị tại địa chỉ: `http://portal.tdt.vn/BackEnd` (hoặc `http://portal.tdt.vn/Account/Login`).
2. **Bước 2:** Sau khi đăng nhập thành công, mở tab mới hoặc truy cập ra trang ngoài: `http://portal.tdt.vn/` (hoặc trang con cần chỉnh sửa, ví dụ: `http://portal.tdt.vn/vi-vn/tin-bai`).
3. **Bước 3:** Kiểm tra thanh công cụ màu đen **`Portal Builder`** ở sát mép trên màn hình:
   - Đảm bảo nút **`Layout Mode`** (màu xanh dương) đang được bật sáng.
   - *(Lưu ý: Nếu bạn bấm sang `View Mode`, toàn bộ đường viền nét đứt và thanh kéo thả sẽ ẩn đi để bạn xem trước giao diện giống như người dân truy cập).*

---

## 3. HƯỚNG DẪN THAO TÁC VỚI PANEL (THÊM, KÉO THẢ, ĐỔI ĐỘ RỘNG, XÓA)

### 3.1. Thêm một Panel mới vào trang
- **Cách 1:** Bấm nút **`+ Thêm Panel`** (màu vàng) trên thanh **`Portal Builder`** ở mép trên cùng màn hình.
- **Cách 2:** Bấm nút **`+ Thêm Panel`** (màu xanh lá) ở thanh công cụ đầu vùng nội dung trang.
- **Cách 3:** Nếu có vùng trống ghi `(Đang trống)`, bấm trực tiếp vào dòng chữ **`+ Nhấn vào đây để Thêm Panel mới`**.
- **Kết quả:** Màn hình sẽ tự động cuộn xuống **Panel mới** vừa được tạo (có nhãn màu xanh lá **`Kéo thả Panel (Panel mới) | Độ rộng: 12/12 cột`**).

### 3.2. Kéo thả để đổi vị trí các Panel
1. Đưa chuột vào **thanh tiêu đề trên cùng của Panel** (nơi có biểu tượng mũi tên 4 chiều **`<-> Kéo thả Panel (...)`**). Con trỏ chuột sẽ chuyển thành hình mũi tên 4 chiều (`move`).
2. **Nhấn giữ chuột trái** và kéo Panel đó lên trên, xuống dưới, hoặc sang trái/phải qua vị trí của Panel khác.
3. Thả chuột ra khi Panel đã nằm đúng vị trí mong muốn.

### 3.3. Thay đổi độ rộng của Panel (Chia cột 1–12)
Màn hình website được chia làm **12 phần bằng nhau** (12 cột):
- Muốn Panel tràn ngang cả màn hình: chọn **`12`**.
- Muốn chia 2 cột (Cột tin tức lớn bên trái + Cột banner nhỏ bên phải): đặt Panel trái = **`9`**, Panel phải = **`3`** (hoặc **`8`** và **`4`**).
- Muốn chia 2 cột bằng nhau: đặt mỗi Panel = **`6`**.
- Muốn chia 3 cột bằng nhau: đặt mỗi Panel = **`4`**.

**Cách thực hiện:**
1. Trên thanh tiêu đề của Panel, bấm vào biểu tượng **mũi tên chéo màu xanh lá** (`Đổi kích thước Panel`).
2. Hộp thoại hiện ra, chọn con số từ **`1`** đến **`12`** tại ô **Kích thước (Width)**.
3. Bấm **`Lưu`** trong hộp thoại -> Panel sẽ co giãn ngay lập tức trên màn hình.

### 3.4. Xóa một Panel
- Trên thanh tiêu đề của Panel cần xóa, bấm vào biểu tượng dấu **`X`** màu đỏ (`Xoá Panel`).
- *(Lưu ý: Nếu xóa nhầm khi chưa bấm Lưu, bạn chỉ cần bấm nút **`Reset`** hoặc tải lại trang `F5` để khôi phục).*

---

## 4. HƯỚNG DẪN ĐƯA CONTROL (MODULE) VÀO PANEL

Bạn có **2 cách** để đưa một Control (Tin tức, Banner, Văn bản, Lịch công tác...) vào trong Panel:

### Cách 1: Kéo thả trực tiếp từ "Kho Control (Kéo thả)"
1. Bấm nút **`Kéo thả Control`** (màu xanh ngọc trên thanh `Portal Builder`) hoặc nút **`Kho Control (Kéo thả)`** (màu cam).
2. Một bảng danh sách các Control sẽ trượt ra ở bên phải màn hình.
3. Đưa chuột vào **thanh tiêu đề của Control** bạn muốn lấy, **nhấn giữ chuột trái** và kéo thẳng thả vào lòng của **Panel** (vùng có viền nét đứt).
4. Ngay khi thả chuột, Control sẽ xuất hiện bên trong Panel và tự động tải dữ liệu hiển thị.

### Cách 2: Tìm kiếm và bấm "+ Thêm" nhanh từ ngăn kéo "Thêm Module"
1. Bấm nút **`+ Thêm Module`** (màu xanh lá) trên thanh `Portal Builder` ở góc trên bên phải.
2. Ngăn kéo **`Kho Module & Control`** mở ra, bạn có thể gõ từ khóa vào ô tìm kiếm (ví dụ: *tin, banner, văn bản, lịch...*).
3. Bấm nút **`+ Thêm`** ở dòng Module tương ứng -> Hệ thống sẽ tự động chèn Module đó vào Panel trên trang.

---

## 5. SẮP XẾP, ĐỔI KÍCH THƯỚC VÀ CẤU HÌNH CONTROL BÊN TRONG PANEL

Mỗi Control khi nằm trong Panel đều có một **thanh tiêu đề màu xám nhạt** ở phía trên cùng với 3 nút công cụ ở góc phải:

1. **Kéo thả đổi chỗ các Control:**
   - Nhấn giữ chuột trái vào **thanh tiêu đề của Control** và kéo lên/xuống trong cùng một Panel, hoặc **kéo từ Panel này sang thả vào Panel khác**.
2. **Đổi độ rộng của Control trong Panel (Biểu tượng mũi tên chéo màu xanh lá):**
   - Mặc định Control chiếm `12/12` (tràn hết chiều ngang của Panel chứa nó), hoặc `6/12` (nửa chiều ngang của Panel).
   - Bấm biểu tượng **mũi tên chéo màu xanh lá** (`Kích thước Resize`) trên thanh tiêu đề của Control -> Chọn độ rộng từ `1` đến `12` để xếp 2 hoặc 3 Control nằm ngang cạnh nhau bên trong cùng 1 Panel.
3. **Cấu hình dữ liệu hiển thị của Control (Biểu tượng bánh răng màu xanh dương):**
   - Bấm biểu tượng **Bánh răng (`Cấu hình Module`)** trên thanh tiêu đề của Control.
   - Hộp thoại cấu hình mở ra cho phép bạn chọn: *Chuyên mục tin bài cần lấy, Số lượng tin hiển thị, Kiểu giao diện (Slide, Lưới, Danh sách), Chọn Banner hiển thị...*
   - Bấm **`Lưu`** trong hộp thoại cấu hình -> Control sẽ tự động làm mới dữ liệu ngay lập tức mà không cần tải lại trang.
4. **Xóa Control khỏi Panel (Biểu tượng dấu `X` màu đỏ):**
   - Bấm dấu **`X`** màu đỏ trên thanh tiêu đề của Control để gỡ Control đó ra khỏi Panel.

---

## 6. BƯỚC QUAN TRỌNG NHẤT: BẤM "LƯU" ĐỂ GHI NHẬN BỐ CỤC

> **CẢNH BÁO QUAN TRỌNG:**  
> Mọi thao tác **Thêm Panel, Xóa Panel, Kéo thả đổi vị trí, Đổi kích thước cột** trên màn hình mới chỉ là bản nháp trực quan trên trình duyệt.

Sau khi đã ưng ý với bố cục:
1. Bấm nút **`Lưu`** (màu xanh dương) trên thanh `Portal Builder` trên cùng (hoặc nút **`Lưu`** ở thanh công cụ đầu trang).
2. Hộp thoại xác nhận hiện ra (*"Bạn có chắc chắn muốn lưu thay đổi?"*), bấm **`Đồng ý / Xác nhận`**.
3. Hệ thống báo **"Cập nhật thành công"** -> Lúc này bố cục mới chính thức được áp dụng cho toàn bộ người dùng truy cập website!
4. Nếu trong quá trình kéo thả bạn muốn hủy bỏ các thao tác vừa làm để quay về trạng thái cũ trước khi lưu, hãy bấm nút **`Reset`** (màu tím).
