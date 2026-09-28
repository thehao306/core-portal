using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using CenIT.CMS.Module.BackEnd.Cores.Models.DiSanVanHoa;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Text;
using TSFramework.App.Models;
using TSFramework.App.Processors;

namespace CenIT.CMS.Module.BackEnd.Cores.Biz.DiSanVanHoa
{
    public class DSVH_DangKyThamQuanBiz
    {
        private const string DATA_PROVIDER_NAME = "CenITProvider";
        private readonly string _DSVH_DangKyThamQuan_Save = "DSVH_DangKyThamQuan_Save";
        private readonly string _DSVH_DangKyThamQuan_Get = "DSVH_DangKyThamQuan_Get";
        private readonly string _DSVH_DangKyThamQuan_Delete = "DSVH_DangKyThamQuan_Delete";
        private readonly string _DSVH_DangKyThamQuan_GetByID = "DSVH_DangKyThamQuan_GetByID";
        private readonly string _DSVH_DangKyThamQuan_Approve = "DSVH_DangKyThamQuan_Approve";
        private readonly string _DSVH_DangKyThamQuan_GetSoLuongDaDuocPheDuyet = "DSVH_DangKyThamQuan_GetSoLuongDaDuocPheDuyet";
        private readonly string _DSVH_DangKyThamQuan_GetDSByMonthAndYear = "DSVH_DangKyThamQuan_GetDSByMonthAndYear";
        
        /// <summary>
        /// Lấy toàn bộ danh sách theo giá trị lọc
        /// </summary>
        /// <returns>Danh sách DSVH_DangKyThamQuan</returns>
        public List<DSVH_DangKyThamQuanModel> LoadList(out int total, BaseSearchModel search, bool? status)
        {
            search = search ?? new BaseSearchModel 
            { 
                Search = null, 
                Order = "0", 
                OrderDir = "ASC", 
                StartIndex = 0, 
                PageSize = -1
            };
            var data = AppProcessor.ProcedureProvider.ExecuteTypedList<DSVH_DangKyThamQuanModel>(_DSVH_DangKyThamQuan_Get,
                DATA_PROVIDER_NAME, search.Search, search.Order, search.OrderDir, search.StartIndex, search.PageSize, status);
            total = 0;
            if (data != null && data.Count > 0)
                total = int.Parse(data.First()?.TotalRow.ToString() ?? "0");
            return data;
        }

        public DSVH_DangKyThamQuanModel GetSoLuongDaDangKy(DateTime NgayDangKy)
        {
            var data = AppProcessor.ProcedureProvider.ExecuteScalarObject<DSVH_DangKyThamQuanModel>(_DSVH_DangKyThamQuan_GetSoLuongDaDuocPheDuyet, DATA_PROVIDER_NAME, NgayDangKy);
            return data;
        }

        /// <summary>
        /// Lấy toàn bộ danh sách DSVH_DangKyThamQuan
        /// </summary>
        /// <returns>Danh sách DSVH_DangKyThamQuan</returns>
        public List<DSVH_DangKyThamQuanModel> GetAll(bool? status)
        {
            int total;
            var list = LoadList(out total, null, status);
            return list;
        }

        /// <summary>
        /// Lấy danh sách DSVH_DangKyThamQuan theo ID
        /// </summary>
        /// <returns>Danh sách DSVH_DangKyThamQuan</returns>
        public DSVH_DangKyThamQuanModel LoadDetail(int ID)
        {
            var data = AppProcessor.ProcedureProvider.ExecuteScalarObject<DSVH_DangKyThamQuanModel>(_DSVH_DangKyThamQuan_GetByID, DATA_PROVIDER_NAME, ID);
            return data;
        }

        /// <summary>
        /// Xóa danh sách DSVH_DangKyThamQuan theo ID
        /// </summary>
        /// <returns> Kết quả thực hiện</returns>
        public int Delete(DSVH_DangKyThamQuanModel model, string username)
        {
            var result = AppProcessor.ProcedureProvider.Execute(_DSVH_DangKyThamQuan_Delete, DATA_PROVIDER_NAME, model.DangKyThamQuan_ID, username);
            return result.GetValueOrDefault(0);
        }

        /// <summary>
        /// Cập nhật danh sách DSVH_DangKyThamQuan theo dữ liệu đầu vào
        /// </summary>
        /// <returns> Kết quả thực hiện</returns>
        public int Save(DSVH_DangKyThamQuanModel model, string username)
        {
            var result = AppProcessor.ProcedureProvider.Execute(_DSVH_DangKyThamQuan_Save, DATA_PROVIDER_NAME
               , model.DangKyThamQuan_ID
               , model.TenTruong
               , model.TenNguoiLienHe
               , model.SdtNguoiLienHe
               , model.SoLuong
               , model.NgayDangKy
               , model.UrlCongVan
               ,model.ThoiGian
               ,model.DiemThamQuanIDs
               , model.DangKyThuyetMinh
               , username);
            return result.GetValueOrDefault(0);
        }

        /// <summary>
        /// Duyệt DSVH_DangKyThamQuan theo ID
        /// </summary>
        /// <returns> Kết quả thực hiện</returns>
        public int Approve(DSVH_DangKyThamQuanModel model, int maximum, string username)
        {
            var result = AppProcessor.ProcedureProvider.Execute(_DSVH_DangKyThamQuan_Approve, DATA_PROVIDER_NAME, model.DangKyThamQuan_ID, maximum, username);
            return result.GetValueOrDefault(0);
        }
        /// <summary>
        /// Lấy toàn bộ danh sách theo giá trị lọc
        /// </summary>
        /// <returns></returns>
        private List<DSVH_DangKyThamQuanModel> LoadList(int month, int year)
        {
            var dataXH = AppProcessor.ProcedureProvider.ExecuteTypedList<DSVH_DangKyThamQuanModel>(_DSVH_DangKyThamQuan_GetDSByMonthAndYear,
                DATA_PROVIDER_NAME, month, year);

            return dataXH;
        }

        /// <summary>
        /// Lấy toàn bộ danh sách liên kết theo giá trị lọc
        /// </summary>
        /// <returns></returns>
        public List<DSVH_DangKyThamQuanModel> GetList(int month, int year)
        {
            var dataXH = LoadList(month, year);
            return dataXH;
        }
    }
}
