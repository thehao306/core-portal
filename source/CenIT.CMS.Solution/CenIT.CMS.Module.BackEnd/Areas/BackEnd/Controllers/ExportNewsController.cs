using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Biz.QuanTriTinBai;
using CenIT.CMS.Module.BackEnd.Cores.Biz.TheLoaiTinBai;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;
using HtmlAgilityPack;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Hosting;
using System.Web.Mvc;
using TSFramework.App.Attributes;
using TSFramework.App.Models;
using TSFramework.Core.Enums;

namespace CenIT.CMS.Module.BackEnd.Areas.BackEnd.Controllers
{
    public class ExportNewsController : AppController
    {
        private readonly string _newsFolderPath = ConfigurationManager.AppSettings["Image_News_Path"];          //   /Contents/imgs/news
        private readonly string _recordsFolderPath = ConfigurationManager.AppSettings["Record_News_Path"];      //   /Contents/records
        private readonly string _exportFolderPath = @"\Contents\Export";
        private readonly string _tempFolderPath = @"\Contents\Export\Temp";
        private readonly QTTBNewsBiz _tinBaiBiz;
        private readonly QTTBNewsRelatedBiz _tinLienQuanBiz;
        private readonly QTTBChuyenMucBiz _chuyenMucBiz;
        private readonly TheLoaiTinBaiBiz _theLoaiTinBaiBiz;
        private readonly QTTBQuanLyTagBiz _tagBiz;
        private readonly QTTBTacGiaBiz _tacGiaBiz;
        private readonly QTTBMucLucBiz _mucLucBiz;

        public ExportNewsController()
        {
            _tinBaiBiz = new QTTBNewsBiz();
            _tinLienQuanBiz = new QTTBNewsRelatedBiz();
            _chuyenMucBiz = new QTTBChuyenMucBiz();
            _theLoaiTinBaiBiz = new TheLoaiTinBaiBiz();
            _tagBiz = new QTTBQuanLyTagBiz();
            _tacGiaBiz = new QTTBTacGiaBiz();
            _mucLucBiz = new QTTBMucLucBiz();
        }

        // GET: BackEnd/ExportNews
        [HttpGet]
        [ActionType(Type = EnumActionType.View)]
        public ActionResult Index()
        {
            var searchModel = new ExportNewsSearchModel();
            return View(searchModel);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.View)]
        public ActionResult GetExport(ExportNewsSearchModel searchModel)
        {
            var search = Request.Form.GetValues("search[value]")?[0];
            var draw = Request.Form.GetValues("draw")?[0];
            var order = Request.Form.GetValues("order[0][column]")?[0];
            var orderDir = Request.Form.GetValues("order[0][dir]")?[0];
            var startRec = Convert.ToInt32(Request.Form.GetValues("start")?[0]);
            var pageSize = Convert.ToInt32(Request.Form.GetValues("length")?[0]);
            var dataSearch = new BaseSearchModel
            {
                Search = string.IsNullOrEmpty(search) ? null : search,
                Order = order,
                OrderDir = orderDir,
                StartIndex = startRec,
                PageSize = pageSize
            };
            int total;
            var data = _tinBaiBiz.GetExport(out total, dataSearch, searchModel);
            var result = Json(new { draw = Convert.ToInt32(draw), recordsTotal = total, recordsFiltered = total, data }, JsonRequestBehavior.AllowGet);
            return result;
        }

        #region export image and record

        /*
        Export
        |___Temp (---> nén thư mục này)
            |___Contents
            |    |___imgs
            |    |   |___20230110
            |    |   |___20230111
            |    |   |___20230112
            |    |___export_tin_bai_{yyyyMMddHHmmss}.json
            |___ThuMucChuaFileNen (<--- nén xong đưa vô đây)
        */

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.View)]
        public ActionResult ExportData(ExportNewsSearchModel searchModel)
        {
            ClearLastDataExport();
            string thuMucChuaFileZip = HostingEnvironment.MapPath(_exportFolderPath);
            thuMucChuaFileZip = Path.Combine(thuMucChuaFileZip, "ThuMucChuaFileNen");   // {host}/Contents/Export/ThuMucChuaFileNen
            string thuMucNen = HostingEnvironment.MapPath(_tempFolderPath);             // {host}/Contents/Export/Temp - nén từ folder Temp

            var lsNews = _tinBaiBiz.ExportData(searchModel);
            foreach (var item in lsNews)
            {
                // xu ly anh dai dien & anh share FB
                XuLyHinhAnh(item.ImageUrl);
                XuLyHinhAnh(item.ImageFbUrl);
                // xu ly anh trong content
                XuLyNoiDungTinBai(item.Content);
                // Xu ly am thanh
                XuLyAmThanh(item.UniqueKey);
            }
            // bo file josn vo
            JsonData2(searchModel);
            // nén thư mục 
            string tenFileExport = "ExportNews_" + DateTime.Now.ToString("ddMMyyyy") + ".zip";
            var fileZipPath = thuMucChuaFileZip + '\\' + tenFileExport;
            ZipFile.CreateFromDirectory(thuMucNen, fileZipPath);

            return Json(new { status = true, message = "", pathFile = _exportFolderPath + "\\ThuMucChuaFileNen\\" + tenFileExport });
        }

        /// <summary>
        /// Copy ảnh từ thư mục có sẵn qua thư mục tạm để nén, chỉ lấy các ảnh tin bài có đường dẫn dạng /Contents/imgs/news/{yyyyMMdd}
        /// </summary>
        /// <param name="duongDanAnh"></param>
        void XuLyHinhAnh(string duongDanAnh)
        {
            if (!string.IsNullOrEmpty(duongDanAnh))
            {
                //string thuMucChuaAnh = HostingEnvironment.MapPath(_newsFolderPath);
                //string thuMucChuaAnhTemp = HostingEnvironment.MapPath(_tempFolderPath + _newsFolderPath); // {host}/Contents/Export/Temp/Contents/imgs/news
                if (duongDanAnh.Contains(_newsFolderPath))
                {
                    // chuyển ảnh qua temp (với đường dẫn bất kỳ)
                    string hinhGoc = HostingEnvironment.MapPath(duongDanAnh);                       // {host}/Contents/imgs/news/20221231/abc.png
                    string hinhTemp = HostingEnvironment.MapPath(_tempFolderPath + duongDanAnh);    // {host}/Contents/Export/Temp/Contents/imgs/news/20221231/abc.png
                    if (System.IO.File.Exists(hinhGoc))
                    {
                        // tạo cây thư mục tạm chứa ảnh
                        new FileInfo(hinhTemp).Directory.Create();
                        // sao chép ảnh
                        System.IO.File.Copy(hinhGoc, hinhTemp, true);
                    }

                    /*
                    var arr = duongDanAnh.Split('/');
                    string tenThuMuc = arr[4];  // tên thư mục 
                    string tenAnh = arr[5];     // tên file ảnh

                    // kiểm tra xem có folder ảnh đó trong thư mục temp chưa, nếu chưa thì tạo 
                    var albumCode = Path.Combine(thuMucChuaAnhTemp, tenThuMuc);    // WebApp\Contents\imgs\temp\{yyyyMMdd}
                    if (!Directory.Exists(albumCode)) Directory.CreateDirectory(albumCode);

                    string from = Path.Combine(thuMucChuaAnh, tenThuMuc);
                    if (System.IO.Directory.Exists(from))
                    {
                        string[] files = System.IO.Directory.GetFiles(from); // ds anh
                        foreach (string s in files)
                        {
                            var fileName = System.IO.Path.GetFileName(s);
                            if (fileName == tenAnh)
                            {
                                var destFile = System.IO.Path.Combine(albumCode, fileName);
                                System.IO.File.Copy(s, destFile, true);
                            }
                        }
                    }
                    */
                }
            }
        }

        /// <summary>
        /// Vào nội dung bài viết tìm đường dẫn ảnh và thực hiện Lưu ảnh
        /// </summary>
        /// <param name="htmlContent"></param>
        void XuLyNoiDungTinBai(string htmlContent)
        {
            var doc = new HtmlDocument();
            doc.LoadHtml(htmlContent);
            var imageInContentKey = "(//img)[{0}]";

            int soLuongAnh = CountImage(htmlContent);
            if (soLuongAnh > 0)
            {
                for (int i = 1; i <= soLuongAnh; i++)
                {
                    string key = String.Format(imageInContentKey, i);
                    var urlAnh = doc.DocumentNode.SelectSingleNode(key).Attributes["src"].Value;
                    XuLyHinhAnh(urlAnh);
                }
            }
        }

        /// <summary>
        /// Đếm ảnh trong đoạn Html
        /// </summary>
        /// <returns></returns>
        int CountImage(string str)
        {
            if (string.IsNullOrEmpty(str)) return 0;

            var text = @"<img[^>]*>";
            Regex rg = new Regex(text);
            MatchCollection matchedImage = rg.Matches(str);
            var sumImage = matchedImage.Count;
            return sumImage;
        }

        /// <summary>
        /// Copy file am thanh qua thu muc Temp
        /// </summary>
        /// <param name="strUniqueKey"></param>
        void XuLyAmThanh(string strUniqueKey)
        {
            if (!string.IsNullOrEmpty(strUniqueKey))
            {
                string fullPath = HostingEnvironment.MapPath(_recordsFolderPath) + strUniqueKey + ".mp3";
                string newPath = HostingEnvironment.MapPath(_exportFolderPath) + "/Temp/" + _recordsFolderPath + '/' + strUniqueKey + ".mp3";
                if (System.IO.File.Exists(fullPath))
                {
                    System.IO.File.Copy(fullPath, newPath, true);
                }
            }
        }

        /// <summary>
        /// Xoa du lieu export truoc do
        /// </summary>
        void ClearLastDataExport()
        {
            string thuMucExport = HostingEnvironment.MapPath(_exportFolderPath); //  \Contents\Export
            // xóa dữ liệu export trước đó
            if (Directory.Exists(thuMucExport)) Directory.Delete(thuMucExport, true);
            // tao thu muc Export
            Directory.CreateDirectory(thuMucExport);
            // tao thu muc Temp
            var thuMucTemp = HostingEnvironment.MapPath(_tempFolderPath);
            Directory.CreateDirectory(thuMucTemp);
            // tạo thư mục mới để chứa ảnh có dạng [\Export\Temp\Contents\imgs\news]
            var thuMucContents = Path.Combine(thuMucTemp, "Contents");
            Directory.CreateDirectory(thuMucContents);
            var thuMucImgs = Path.Combine(thuMucContents, "imgs");
            Directory.CreateDirectory(thuMucImgs);
            var thuMucNews = Path.Combine(thuMucImgs, "news");
            Directory.CreateDirectory(thuMucNews);

            // tạo thư mục mới có dạng [\Export\Temp\Contents\records] để chứa âm thanh
            var thuMucRecords = Path.Combine(thuMucContents, "records");
            Directory.CreateDirectory(thuMucRecords);

            // tao thu muc chua file nen
            var thuMucChuaFileNen = Path.Combine(thuMucExport, "ThuMucChuaFileNen");
            Directory.CreateDirectory(thuMucChuaFileNen);      // tao Thư mục chứa file nén
        }

        //void JsonData(ExportNewsSearchModel searchModel)
        //{
        //    var lstTinBai = _tinBaiBiz.ExportData(searchModel);
        //    string strListNewsID = "";
        //    // lấy danh sách các NewsID
        //    foreach (var tb in lstTinBai)
        //    {
        //        strListNewsID += "," + tb.ID.ToString();
        //    }
        //    // lấy danh sách tag đã sử dụng trong các tin
        //    var lstTinBai_Tag = _tagBiz.ExportByNewsID(strListNewsID);
        //    // lấy danh sách mục lục trong các tin
        //    var lstTinBai_MucLuc = _mucLucBiz.ExportByNewsID(strListNewsID);
        //    // lấy danh sách tag đã sử dụng trong các tin
        //    var lstTinBai_TinLienQuan = _tinLienQuanBiz.ExportByNewsID(strListNewsID);
        //    // lấy danh sách đánh giá trong các tin
        //    var lstTinBai_DanhGia = _tinBaiBiz.DanhGia_ExportByNewsID(strListNewsID);

        //    // lấy danh sách danh mục mới nhất
        //    var lstChuyenMuc = _chuyenMucBiz.ExportAll();
        //    var lstTheLoai = _theLoaiTinBaiBiz.ExportAll();
        //    var lstTag = _tagBiz.ExportAll();
        //    var lstTacGia = _tacGiaBiz.ExportAll();

        //    // cây dữ liệu tổng hợp
        //    var jsonTree = new TinBaiTreeExportModel
        //    {
        //        Ten_Du_Lieu = "ExportTinBai",
        //        ChuyenMucs = lstChuyenMuc,
        //        TheLoais = lstTheLoai,
        //        Tags = lstTag,
        //        TacGias = lstTacGia,
        //        TinBais = lstTinBai,
        //        TinBai_Tags = lstTinBai_Tag,
        //        TinBai_MucLucs = lstTinBai_MucLuc,
        //        TinBai_TinLienQuans = lstTinBai_TinLienQuan,
        //        TinBai_DanhGias = lstTinBai_DanhGia,
        //    };

        //    string jsonData = JsonConvert.SerializeObject(jsonTree, Formatting.Indented, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.Objects });

        //    // tạo file download
        //    byte[] byteArray = Encoding.UTF8.GetBytes(jsonData);
        //    string fileDown = string.Format(@"export_tin_bai_{0}.json", DateTime.Now.ToString("yyyyMMddHHmmss"));
        //    string pathJson = HostingEnvironment.MapPath(Path.Combine(_tempFolderPath, fileDown));
        //    var writer = new BinaryWriter(System.IO.File.OpenWrite(pathJson));
        //    // Writer raw data                
        //    writer.Write(byteArray);
        //    writer.Flush();
        //    writer.Close();
        //}

        /// <summary>
        /// EXPORT JSON VER2 (kèm theo key chuyên mục, key thể loại)
        /// </summary>
        /// <param name="searchModel"></param>
        void JsonData2(ExportNewsSearchModel searchModel)
        {
            var lstTinBai = _tinBaiBiz.ExportData(searchModel);
            string strListUniqueKey = "";
            // lấy danh sách các UniqueKey
            foreach (var tb in lstTinBai)
            {
                strListUniqueKey += "," + tb.UniqueKey.ToString();
            }
            // lấy danh sách mục lục trong các tin
            var lstTinBai_MucLuc = _mucLucBiz.ExportByNewsUniqueKey(strListUniqueKey);
            // lấy dsTag trong các tin
            var lstTinBai_Tags = _tagBiz.ExportByNewsUniqueKey(strListUniqueKey);
            // lấy danh sách danh mục mới nhất
            var lstChuyenMuc = _chuyenMucBiz.ExportAll();
            var lstTheLoai = _theLoaiTinBaiBiz.ExportAll();

            // cây dữ liệu tổng hợp
            var jsonTree = new TinBaiTreeExportModel_v2
            {
                Ten_Du_Lieu = "ExportTinBai",
                ChuyenMucs = lstChuyenMuc,
                TheLoais = lstTheLoai,
                TinBais = lstTinBai,
                TinBai_MucLucs = lstTinBai_MucLuc,
                TinBai_Tags = lstTinBai_Tags
            };

            string jsonData = JsonConvert.SerializeObject(jsonTree, Formatting.Indented, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.Objects });

            // tạo file download
            byte[] byteArray = Encoding.UTF8.GetBytes(jsonData);
            string fileDown = string.Format(@"export_tin_bai_{0}.json", DateTime.Now.ToString("yyyyMMddHHmmss"));
            string pathJson = HostingEnvironment.MapPath(Path.Combine(_tempFolderPath, fileDown));
            var writer = new BinaryWriter(System.IO.File.OpenWrite(pathJson));
            // Writer raw data                
            writer.Write(byteArray);
            writer.Flush();
            writer.Close();
        }
        #endregion
    }
}