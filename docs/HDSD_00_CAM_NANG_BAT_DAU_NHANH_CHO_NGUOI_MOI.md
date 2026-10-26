# CẨM NANG BẮT ĐẦU NHANH: HƯỚNG DẪN TỪ CON SỐ 0 ĐỂ HIỂU VÀ CẤU HÌNH WEBSITE (CORE PORTAL CMS)
**(Dành cho người mới tiếp xúc lần đầu với phần mềm)**

---

## PHẦN 1: HIỂU NHANH BỨC TRANH TỔNG THỂ TRONG 3 PHÚT

Nếu bạn lần đầu tiếp xúc với phần mềm Cổng Thông tin Điện tử (**Core Portal CMS**), bạn chỉ cần hình dung toàn bộ hệ thống giống như **việc xây và bày trí một tòa nhà hành chính**:

```
┌────────────────────────────────────────────────────────────────────────────┐
│ 1. PORTAL (CỔNG THÔNG TIN)  = Tòa nhà riêng của từng đơn vị (Tỉnh/Sở/Xã) │
│    └── 2. PAGE (TRANG WEB)  = Các phòng chức năng (Trang chủ, Giới thiệu) │
│         └── 3. PANEL (KHUNG BỐ CỤC) = Các kệ tủ chia cột (Trái 8 - Phải 4)│
│              └── 4. CONTROL (KHỐI HIỂN THỊ) = Đồ vật đặt lên kệ           │
│                   (Khối Tin nổi bật, Khối Văn bản, Khối Banner, Video...) │
│                   └── 5. DỮ LIỆU (CHUYÊN MỤC & TIN BÀI) = Nội dung bên trong│
└────────────────────────────────────────────────────────────────────────────┘
```

1. **Portal (Cổng thông tin):** Một hệ thống phần mềm duy nhất có thể chạy nhiều website (Cổng) độc lập. Ví dụ: Cổng Tỉnh (`portal.tdt.vn`), Cổng Sở KH&CN (`skhcn.portal.tdt.vn`), Cổng Phường Tân Tiến (`phuongtantien.portal.tdt.vn`).
2. **Page (Trang) & Menu:** Mỗi Cổng có các trang như *Trang chủ*, *Tin tức*, *Văn bản*, *Lịch công tác*. Các trang này được gắn lên thanh Menu ngang màu xanh/đỏ ở đầu website để người dân bấm vào.
3. **Panel (Khung chia cột ngoài trang chủ):** Một trang web được chia theo lưới **12 phần bằng nhau (12 cột)** theo chiều ngang:
   * Muốn làm 1 băng ngang rộng toàn màn hình (như Banner lớn): Tạo Panel độ rộng = **`12`**.
   * Muốn chia 2 cột (Cột chính bên trái rộng 2/3, cột phụ bên phải rộng 1/3): Tạo 2 Panel có độ rộng lần lượt là **`8`** và **`4`** (`8 + 4 = 12`).
   * Muốn chia 3 cột bằng nhau: Tạo 3 Panel có độ rộng **`4`**, **`4`**, **`4`** (`4 + 4 + 4 = 12`).
4. **Control (Khối chức năng / Widget):** Panel chỉ là cái khung trống. Để hiển thị nội dung, bạn **kéo thả các Control** (như *Tin mới nhận*, *Tin theo chuyên mục*, *Banner quảng cáo*, *Văn bản chỉ đạo*) bỏ vào trong Panel, rồi bấm nút **Bánh răng ⚙️** trên Control đó để chọn xem nó lấy tin từ chuyên mục nào.
5. **Chuyên mục & Tin bài:** Là nơi biên tập viên vào hậu trường (`/BackEnd`) để viết bài, đăng văn bản, tải ảnh/video hàng ngày. Khi bài viết được **"Xuất bản"**, Control ngoài trang chủ sẽ tự động lấy bài đó ra hiển thị.

---

## PHẦN 2: QUY TRÌNH 6 BƯỚC CẤU HÌNH MỘT WEBSITE HOÀN CHỈNH TỪ A – Z

Dưới đây là trình tự chuẩn nhất dành cho người mới. Bạn chỉ cần làm đúng từ **Bước 1 đến Bước 6** là tự tay dựng xong một Cổng thông tin hoàn chỉnh.

---

### BƯỚC 1: Đăng nhập vào Hệ thống Quản trị (Hậu trường - BackEnd)

Website có 2 mặt:
* **Mặt trước (FrontEnd - Dành cho người dân xem):** `http://portal.tdt.vn/`
* **Mặt sau (BackEnd - Dành cho Quản trị viên & Biên tập viên):** `http://portal.tdt.vn/BackEnd`

**Cách thực hiện:**
1. Mở trình duyệt (Chrome/Edge), truy cập: `http://portal.tdt.vn/Account/Login` (hoặc `http://portal.tdt.vn/BackEnd`).
2. Nhập **Tên đăng nhập** (ví dụ: `admin` hoặc tài khoản quản trị được cấp) và **Mật khẩu** $\rightarrow$ Bấm **Đăng nhập**.
3. Sau khi đăng nhập thành công, bạn sẽ thấy **Thanh Menu Quản trị màu tối nằm dọc bên tay trái** (gồm tất cả các chức năng quản lý hệ thống).

---

### BƯỚC 2: Khởi tạo Cổng thông tin (Portal) & Gán Tên miền (Nếu tạo Cổng mới)

*(Nếu bạn chỉ cấu hình trên Cổng chính `portal.tdt.vn` đã có sẵn thì có thể lướt qua bước này. Nếu bạn muốn đẻ thêm Cổng Sở/Ngành/Phường/Xã mới thì làm như sau):*

1. Trên thanh Menu dọc bên trái, chọn:
   **Mạng lưới Cổng & Xuất bản** $\rightarrow$ **Mạng lưới Cổng thành viên & Sync**
   *(Đường dẫn trực tiếp: `http://portal.tdt.vn/Controls/NetworkHubModule?viewTemplate=_NetworkPortalList`)*.
2. Ở bảng đầu tiên (**"Quản Lý & Khởi Tạo Portal Hệ Thống"**), bấm nút màu xanh **"+ Khởi tạo Portal mới & Gán Tên miền"**.
3. Điền 4 thông tin cơ bản:
   * **Mã Portal:** Ví dụ `PORTAL_SOGD` (viết liền, không dấu).
   * **Tên Cổng thông tin:** Ví dụ `Cổng TTĐT Sở Giáo dục và Đào tạo`.
   * **Tên miền chính (Primary HttpAlias):** Ví dụ `sogd.portal.tdt.vn`.
   * **Đường dẫn phụ (Secondary Alias):** Ví dụ `portal.tdt.vn/sogd` (giúp mở thử ngay mà chưa cần mua tên miền thật).
   * **Giao diện mặc định (Skin):** Chọn mẫu giao diện (*Cổng Chính*, *Sở/Ban/Ngành*, hoặc *Phường/Xã*).
4. Bấm **"Lưu & Áp dụng cấu hình Portal"**.

---

### BƯỚC 3: Tạo Cây Chuyên mục Tin bài (Để phân loại nội dung)

Trước khi viết bài hay thiết kế trang chủ, bạn cần tạo các "ngăn kéo" chứa tin (gọi là **Chuyên mục**, ví dụ: *Tin tức - Sự kiện*, *Hoạt động Lãnh đạo*, *Chuyển đổi số*, *Thông báo*).

1. Trên Menu trái tại `/BackEnd`, vào mục:
   **Quản trị Tin bài** $\rightarrow$ **Quản lý Chuyên mục** (`/BackEnd/Category`).
2. Bấm nút **"+ Thêm mới"** ở góc trên bên phải.
3. Điền thông tin:
   * **Tên chuyên mục:** Ví dụ `Chuyển đổi số`.
   * **Chuyên mục cha:** Để trống nếu là chuyên mục gốc, hoặc chọn `Tin tức - Sự kiện` nếu muốn `Chuyển đổi số` nằm con bên trong.
   * **Thứ tự hiển thị:** Nhập số `1`, `2`, `3`...
   * Tích chọn **Hiển thị (Active)**.
4. Bấm **Lưu**.

---

### BƯỚC 4: Tạo Trang (Page) và Gắn lên Thanh Menu Ngang

Để người dân nhìn thấy các mục trên thanh Menu ngang của website và bấm vào xem được:

#### 4.1. Quản lý Trang (`/BackEnd/Page`)
1. Trên Menu trái, vào **Quản trị Hệ thống** (hoặc **Cấu hình Giao diện**) $\rightarrow$ **Quản lý Trang** (`/BackEnd/Page`).
2. Tại đây hệ thống đã có sẵn trang gốc là **`trang-chu`** (*Trang chủ*).
3. Nếu muốn tạo thêm một trang bố cục riêng (ví dụ trang chuyên đề *Chuyển đổi số*), bấm **Thêm mới**, nhập **Tên trang** và **Mã đường dẫn (PageKey)** (ví dụ `chuyen-doi-so`) rồi bấm **Lưu**.

#### 4.2. Cấu hình Menu ngang ngoài mặt trước
1. Trên Menu trái, vào **Quản trị Nội dung / Hệ thống** $\rightarrow$ **Quản lý Menu hiển thị** (hoặc cấu hình thông qua Control Menu trên trang).
2. Khai báo tên mục Menu (ví dụ: *Giới thiệu*, *Tin tức*, *Văn bản*, *Dịch vụ công*) và trỏ đường dẫn URL tương ứng vào Chuyên mục hoặc Trang vừa tạo.

---

### BƯỚC 5: Bố trí Giao diện Mặt trước (Thêm Panel & Kéo thả Control ngoài Trang chủ)

Đây là phần thú vị và trực quan nhất của phần mềm: **Bạn nhìn thấy giao diện người dân như thế nào thì kéo thả trực tiếp ngay trên màn hình đó!**

#### 5.1. Mở chế độ Thiết kế trực quan ngoài Trang chủ
1. Hãy đảm bảo bạn **đã đăng nhập tài khoản quản trị (`admin` hoặc `quantri`)** ở Bước 1.
2. Mở một tab mới (hoặc gõ trực tiếp lên thanh địa chỉ): `http://portal.tdt.vn/`
3. Ngay phía dưới thanh Menu ngang của Trang chủ, bạn sẽ thấy **Thanh công cụ Thiết kế trang** gồm 4 nút màu nổi bật:
   * 🟢 **`+ Thêm Panel`** (Tạo khung chia cột mới)
   * 🟠 **`Kho Control (Kéo thả)`** (Mở danh sách các khối chức năng để kéo vào trang)
   * 🔵 **`Lưu`** (Lưu lại toàn bộ bố cục sau khi xếp xong)
   * 🟣 **`Reset`** (Hủy thao tác vừa kéo nếu muốn làm lại)

#### 5.2. Cách tạo bố cục cột bằng Panel (Quy tắc 12 cột)
1. Bấm nút 🟢 **`+ Thêm Panel`**:
   * Một khung trống mới có viền xuất hiện ở cuối trang.
2. Chỉnh độ rộng cho Panel:
   * Nhìn lên góc phải trên của khung Panel vừa tạo, bấm vào biểu tượng **Mũi tên 2 đầu (<i class="fas fa-expand-alt"></i> `Kích thước`)**.
   * Nhập con số từ **`1` đến `12`**:
     * Nhập **`12`**: Khung rộng kín màn hình (dùng để đặt Banner ngang hoặc Chuyên đề lớn).
     * Nhập **`8`**: Khung chiếm 2/3 bên trái (dùng làm cột tin tức chính). Tiếp tục bấm **`+ Thêm Panel`** một lần nữa và chỉnh kích thước thành **`4`** để làm cột bên phải (`8 + 4 = 12`).
3. Muốn đổi vị trí Panel lên trên hoặc xuống dưới: **Nhấn giữ chuột trái vào thanh tiêu đề của Panel** và kéo lên/xuống vị trí mong muốn.

#### 5.3. Cách Kéo thả Control vào trong Panel
1. Bấm nút 🟠 **`Kho Control (Kéo thả)`** (hoặc bấm nút hình **Bánh răng ⚙️ màu cam** nằm sát mép phải màn hình).
2. Một ngăn kéo tên là **`Controls`** sẽ trượt ra từ bên phải, chứa tất cả các khối mẫu của phần mềm:
   * *Tin nổi bật (Slide tin tiêu điểm)*
   * *Danh sách tin theo Chuyên mục*
   * *Banner / Hình ảnh liên kết*
   * *Văn bản chỉ đạo điều hành*
   * *Video / Thư viện ảnh / Lịch công tác...*
3. **Thao tác kéo thả:**
   * Đưa chuột vào **thanh tiêu đề (Header)** của một Control trong ngăn kéo bên phải (con trỏ chuột sẽ biến thành hình mũi tên 4 chiều ✥).
   * **Nhấn giữ chuột trái**, kéo khối đó sang bên trái và **thả vào bên trong vùng trống của Panel** mà bạn muốn đặt.

#### 5.4. Cách chỉnh kích thước & chọn Chuyên mục cho từng Control
Sau khi thả Control vào trong Panel, nhìn lên góc phải của khối Control đó bạn sẽ thấy **3 biểu tượng nhỏ**:

```
┌───────────────────────────────────────────────────────────────────────┐
│ 📰 Danh sách tin theo chuyên mục                    [ ⤢ ] [ ⚙️ ] [ ✕ ] │
├───────────────────────────────────────────────────────────────────────┤
│ (Nội dung bài viết của chuyên mục sẽ tự động hiển thị tại đây)        │
└───────────────────────────────────────────────────────────────────────┘
```

1. **Nút `[ ⤢ ]` (Kích thước Control):**
   * Bên trong một Panel cũng được chia làm 12 phần nhỏ.
   * Khi mới kéo vào, Control mặc định rộng = `6` (tức là chiếm một nửa chiều ngang của Panel).
   * Nếu bạn muốn khối đó rộng kín cả Panel $\rightarrow$ bấm vào `[ ⤢ ]` và đổi thành **`12`**.
   * Nếu muốn 2 khối nằm song song cạnh nhau trong cùng 1 Panel $\rightarrow$ để cả hai cùng là **`6`**.
2. **Nút `[ ⚙️ ]` (Cấu hình Module):**
   * Bấm vào biểu tượng bánh răng `[ ⚙️ ]` trên Control $\rightarrow$ Một hộp thoại hiện ra.
   * Tại đây bạn chọn: **Chuyên mục cần lấy tin** (ví dụ: *Tin hoạt động*), **Số lượng tin hiển thị** (ví dụ: `5` tin), và **Kiểu trình bày (Template)** $\rightarrow$ Bấm **Lưu**.
   * Ngay lập tức, khối Control sẽ tự động tải đúng các bài viết của chuyên mục đó lên màn hình!
3. **Nút `[ ✕ ]` (Xóa Control):**
   * Nếu kéo nhầm, bấm `[ ✕ ]` để gỡ Control đó khỏi Panel.

#### 5.5. Bấm LƯU Bố cục (Rất quan trọng!)
* Sau khi đã thêm Panel, kéo Control và sắp xếp ưng ý, bạn **BẮT BUỘC bấm nút 🔵 `Lưu`** ở thanh công cụ đầu trang $\rightarrow$ Bấm **Xác nhận**.
* Khi đó toàn bộ bố cục mới được ghi vào cơ sở dữ liệu để người dân truy cập nhìn thấy.

---

### BƯỚC 6: Đăng Tin bài & Xuất bản ra nhiều Cổng (Hàng ngày)

Sau khi đã thiết kế xong khung giao diện ở Bước 5, công việc hàng ngày của Biên tập viên chỉ là đăng bài:

1. Vào lại hậu trường `/BackEnd` $\rightarrow$ Chọn **Quản trị Tin bài** $\rightarrow$ **Quản lý Tin bài** (`/BackEnd/News`).
2. Bấm nút **"+ Thêm mới"** để mở màn hình soạn thảo bài viết.
3. Nhập các thông tin chính:
   * **Tiêu đề bài viết**, **Tóm tắt (Sapo)**, **Ảnh đại diện**, và **Nội dung chi tiết**.
   * **Chuyên mục chính:** Chọn chuyên mục mà bạn đã cấu hình ở Bước 5 (ví dụ: *Tin tức - Sự kiện*).
   * **Chuyên mục phụ (Đa chuyên mục):** Nếu muốn bài viết này xuất hiện đồng thời ở cả mục *Chuyển đổi số* và *Thông báo*, hãy tích chọn thêm ở khung **Chuyên mục phụ**.
   * **Thể loại tin bài (Đa thể loại):** Chọn thể loại chính (để tính nhuận bút) và tích thêm các thể loại phụ nếu bài viết có kèm Video/Infographic.
   * **Xuất bản Đa Cổng (Multi-Portal):** Ở khung bên phải, nếu bạn muốn đăng 1 lần mà bài viết tự động xuất hiện trên cả **Cổng Tỉnh**, **Cổng Sở KH&CN**, và **Cổng Phường Tân Tiến**, chỉ cần tích chọn vào các Cổng đó.
4. Bấm **Lưu** $\rightarrow$ Sau đó duyệt và **Xuất bản** bài viết.
5. Ra ngoài trang chủ `http://portal.tdt.vn/` tải lại trang (`F5`), bài viết mới sẽ tự động hiện lên đúng khối Control mà bạn đã đặt ở Bước 5!

---

## PHẦN 3: BẢNG TRA CỨU NHANH "MUỐN LÀM VIỆC NÀY THÌ VÀO ĐÂU?"

| Nhu cầu của bạn | Đường dẫn / Vị trí thao tác |
| :--- | :--- |
| **1. Đăng nhập Quản trị** | `http://portal.tdt.vn/Account/Login` (hoặc `/BackEnd`) |
| **2. Tạo thêm Cổng mới (Sở/Ngành/Xã) & Gán tên miền** | Menu trái: **Mạng lưới Cổng & Xuất bản** $\rightarrow$ **Mạng lưới Cổng thành viên & Sync** (`/Controls/NetworkHubModule?viewTemplate=_NetworkPortalList`) |
| **3. Đổi Banner đầu trang / Đổi màu chủ đạo website** | Menu trái: **Quản trị Hệ thống** $\rightarrow$ **Cấu hình Giao diện / Slide Banner** |
| **4. Tạo / Sửa Chuyên mục tin tức** | Menu trái: **Quản trị Tin bài** $\rightarrow$ **Quản lý Chuyên mục** (`/BackEnd/Category`) |
| **5. Thêm cột (Panel) & Kéo thả khối hiển thị (Control)** | Đăng nhập Admin $\rightarrow$ Mở trang chủ `http://portal.tdt.vn/` $\rightarrow$ Dùng thanh công cụ **🟢 Thêm Panel**, **🟠 Kho Control (Kéo thả)** và **🔵 Lưu** |
| **6. Viết bài mới, gắn nhiều chuyên mục & đăng lên nhiều Cổng** | Menu trái: **Quản trị Tin bài** $\rightarrow$ **Quản lý Tin bài** (`/BackEnd/News`) |
| **7. Đăng Văn bản pháp규 / Lịch công tác / Dự thảo lấy ý kiến** | Menu trái: Chọn đúng phân hệ **Văn bản**, **Lịch công tác**, hoặc **Lấy ý kiến dự thảo** tương ứng |
| **8. Tạo tài khoản cho Biên tập viên / Phân quyền** | Menu trái: **Quản trị Hệ thống** $\rightarrow$ **Quản lý Người dùng / Nhóm quyền** |
