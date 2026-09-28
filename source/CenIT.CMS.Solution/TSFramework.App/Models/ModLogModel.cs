using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TSFramework.App.Models
{
    public class ModLogModel : BaseModel
    {
        public int Id { get; set; }
        public DateTime LogDate { get; set; }
        public string Message { get; set; }         // thông báo hiển thị cho người dùng xem
        public int ModuleId { get; set; }           // phân hệ: thuộc nhóm chức năng nào đó...
        public string Caller { get; set; }          // nguồn: nơi gửi yêu cầu (ví dụ: SaveFile() in E:\SVN\WebsiteKH\public_html\DesktopModules\MLNews\news_export.ascx.cs: line 55)
        public string Action { get; set; } = "";    // thao tác: thêm, sửa, xóa...
        public string Query { get; set; }           // các tham số đi kèm
        public string LogText { get; set; }         // nội dung dev cần xem
        public string URL { get; set; }             // url có domain
        public string RawURL { get; set; }          // url không domain
        public string IP { get; set; }
        public string LogUser { get; set; }         // username
        public string LogLevel { get; set; }        // phân cấp: INFO: thao tác; WARN: thao tác bị chặn; ERROR: thao tác bị lỗi; FATAL: lỗi hệ thống; DEBUG: dùng cho dev; 
        public string Logger { get; set; }          // phân khu: area, tool, site con...
    }
}