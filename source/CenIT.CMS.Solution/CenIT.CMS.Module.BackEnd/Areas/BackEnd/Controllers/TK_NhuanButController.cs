using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Biz.QuanLyThongKeNhuanBut;
using CenIT.CMS.Module.BackEnd.Cores.Biz.Sys;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanTriTinBai;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanLyThongKeNhuanBut;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Web.Mvc;
using TSFramework.App.Attributes;
using TSFramework.Core.Enums;

namespace CenIT.CMS.Module.BackEnd.Areas.BackEnd.Controllers
{
    public class TK_NhuanButController : AppController
    {
        //private readonly SysConfigCache _sysConfigCache;
        private readonly SysConfigBiz _sysConfigBiz;
        private readonly TK_NhuanButBiz _tkNhuanButBiz;
        private readonly QTTBTacGiaCache _tacgiaCache;

        public TK_NhuanButController()
        {
            //_sysConfigCache = new SysConfigCache();
            _sysConfigBiz = new SysConfigBiz();
            _tkNhuanButBiz = new TK_NhuanButBiz();
            _tacgiaCache = new QTTBTacGiaCache();
        }

        // GET: BackEnd/TK_NhuanBut
        [HttpGet]
        [ActionType(Type = EnumActionType.View)]
        public ActionResult Index()
        {
            var model = new TK_NhuanButSearchModel
            {
                ListAuthors = _tacgiaCache.TacGiaGetMoney()
            };
            return View(model);
        }

        // [ATTT] Xuất Excel nhuận bút -> yêu cầu quyền View như trang danh sách.
        [ActionType(Type = EnumActionType.View)]
        public ActionResult ExportDataExcel(string DateStart, string DateEnd, string Writer)
        {
            int total;
            DateTime end;
            DateTime start;
            // set auto value datetime is null
            if (DateEnd == "" && DateStart == "")
            {
                end = DateTime.Today;
                start = end.AddMonths(-1);
            }
            else if (DateStart != "" && DateEnd == "")
            {
                start = DateTime.Parse(DateStart);
                end = start.AddMonths(1);
            }
            else if (DateStart == "" && DateEnd != "")
            {
                end = DateTime.Parse(DateEnd);
                start = end.AddMonths(-1);
            }
            else
            {
                end = DateTime.Parse(DateEnd);
                start = DateTime.Parse(DateStart);
                // nếu sai ngày kết thúc thì lấy một tháng
                if (end < start)
                {
                    end = start.AddMonths(1);
                }
            }
            TK_NhuanButSearchModel searchModel = new TK_NhuanButSearchModel
            {
                DateStart = start,
                DateEnd = end,
                Writer = Writer
            };
            var data = _tkNhuanButBiz.GetList(out total, searchModel);

            /*
            // code cũ: đã chuyển phần tính toán này vào sql-procedure
            var conf = _sysConfigBiz.GetViaKey("NhuanBut_HinhAnh");
            string _nhuanButHinhAnh = (conf == null ? "0" : conf.ConfigValue.Trim());
            foreach (var item in data)
            {
                if (CoTinhNhuanButHinhAnh(item.TheLoai_ID)) // cấu hình: "NhuanBut_DSMaTheLoai"
                {
                    var img = HTHtmlUtils.CountImage(item.Content);
                    item.SumImage = img;
                }
                else
                {
                    item.SumImage = 0;
                }
                item.ImgPrice = double.Parse(_nhuanButHinhAnh);
                //item.ThanhTien = item.NhuanBut + (item.SumImage * item.ImgPrice); // nghiệp vụ cũ tính theo ảnh
                item.ThanhTien = item.ThanhTien + (item.SumImage * item.ImgPrice); // tính thêm ảnh nếu có (cấu hình giá > 0)
            }
            */

            string fileTemplateName = "thong_ke_nhuan_but.xlsx";
            //save the file to server temp folder
            string folderTemp = "/Contents/Modules/Backend/ExcelBase";
            //string fullPath = Path.Combine(Server.MapPath(folderTemp), fileTemplateName);
            // create excel
            ExcelPackage excel = new ExcelPackage(new FileInfo(Path.Combine(Server.MapPath(folderTemp), fileTemplateName)));
            ExcelWorksheet workSheet = excel.Workbook.Worksheets[1];
            // truyền tham số ngày
            workSheet.Cells[2, 1].Value = $"Từ ngày: {start.ToString("dd/MM/yyyy")} đến ngày: {end.ToString("dd/MM/yyyy")}";
            int rowbegin = 7;   // dòng bắt đầu đổ dữ liệu
            int recordIndex = rowbegin;
            if (data != null && data.Count > 0)
            {
                foreach (var d in data)
                {
                    workSheet.Cells[recordIndex, 1].Value = recordIndex - rowbegin + 1;
                    workSheet.Cells[recordIndex, 2].Value = (d.ScheduleDate == null ? "" : d.ScheduleDate.Value.ToString("dd/MM/yyyy"));
                    workSheet.Cells[recordIndex, 3].Value = d.Writer;
                    workSheet.Cells[recordIndex, 4].Value = d.ButDanh;
                    workSheet.Cells[recordIndex, 5].Value = d.BoPhan;
                    workSheet.Cells[recordIndex, 6].Value = d.Headline;
                    workSheet.Cells[recordIndex, 7].Value = d.KyHieu;
                    workSheet.Cells[recordIndex, 8].Value = d.TenTheLoai;
                    workSheet.Cells[recordIndex, 9].Value = d.SoLuong;
                    workSheet.Cells[recordIndex, 10].Value = d.NhuanBut;
                    workSheet.Cells[recordIndex, 11].Value = d.ThanhTien;
                    workSheet.Cells[recordIndex, 12].Value = d.NguoiNhap;
                    recordIndex++;
                }
                // border inner
                ExcelRange modelTable = workSheet.Cells[rowbegin, 1, recordIndex - 1, 12];
                modelTable.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                modelTable.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                modelTable.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                modelTable.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
            }

            DateTime tkDay = DateTime.Now;
            fileTemplateName = "thong_ke_nhuan_but_" + searchModel.DateStart.Value.ToString("dd_MM_yyyy") + "-" + searchModel.DateEnd.Value.ToString("dd_MM_yyyy") + "-" + tkDay.ToString("HH_mm_ss") + ".xlsx";
            return File(excel.GetAsByteArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileTemplateName);
        }

        // kiểm tra thể loại có tính nhuận bút theo hình ảnh
        bool CoTinhNhuanButHinhAnh(string MaTheLoai)
        {
            var conf = _sysConfigBiz.GetViaKey("NhuanBut_DSMaTheLoai");
            if (conf != null)
            {
                string conf_dsMaTheLoai = conf.ConfigValue ?? "";
                string[] dsMaTheLoai = conf_dsMaTheLoai.Split(',');
                foreach (var tl in dsMaTheLoai)
                {
                    if (tl.Trim() == MaTheLoai)
                    {
                        return true;
                    }
                }
            }
            return false;
        }
    }

    /// <summary>
    /// count character in News
    /// </summary>
    public static class HTHtmlUtils
    {
        public static bool IsHtmlFragment(string value)
        {
            return Regex.IsMatch(value, @"");
        }
        /// <summary>
        /// Remove tags from a html string
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string RemoveTags(string value)
        {
            if (value != null)
            {
                value = CleanHtmlComments(value);
                value = CleanHtmlBehaviour(value);
                value = Regex.Replace(value, @"</[^>]+?>", " ");
                value = Regex.Replace(value, @"<[^>]+?>", "");
                value = value.Trim();
            }
            return value;
        }

        //--------------------- Handel count character in news ------------------------------
        /// <summary>
        /// Replace the html commens (also html ifs of msword).
        /// </summary>
        public static string CleanHtmlComments(string value)
        {
            //Remove disallowed html tags.
            value = Regex.Replace(value, "<!--.+?-->", "", RegexOptions.IgnoreCase | RegexOptions.Singleline);

            return value;
        }

        /// <summary>
        /// Adds rel=nofollow to html anchors
        /// </summary>
        public static string HtmlLinkAddNoFollow(string value)
        {
            return Regex.Replace(value, "<a[^>]+href=\"?'?(?!#[\\w-]+)([^'\">]+)\"?'?[^>]*>(.*?)</a>", "<a href=\"$1\" rel=\"nofollow\" target=\"_blank\">$2</a>", RegexOptions.IgnoreCase | RegexOptions.Compiled);
        }

        /// <summary>
        /// Clean script and styles html tags and content
        /// </summary>
        /// <returns></returns>
        public static string CleanHtmlBehaviour(string value)
        {
            value = Regex.Replace(value, "(<style.+?</style>)|(<script.+?</script>)", "", RegexOptions.IgnoreCase | RegexOptions.Singleline);
            return value;
        }

        /// <summary>
        /// đếm số hình ảnh trong nội dung bài viết (chỉ tối đa 2 ảnh được nhận nhuận bút)
        /// </summary>
        public static int CountImage(string str)
        {
            if (string.IsNullOrEmpty(str))
            {
                return 0;
            }
            var text = @"<img[^>]*>";
            Regex rg = new Regex(text);
            MatchCollection matchedImage = rg.Matches(str); // matchedImage will be number of images
            var sumImage = matchedImage.Count;
            // tối đa 2 ảnh nhận nhuận bút
            if (sumImage > 2)
            {
                sumImage = 2;
            }
            return sumImage;
        }

    }
}