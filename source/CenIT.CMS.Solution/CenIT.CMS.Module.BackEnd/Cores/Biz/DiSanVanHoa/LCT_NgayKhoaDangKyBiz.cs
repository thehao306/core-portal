using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using CenIT.CMS.Module.BackEnd.Cores.Models.DiSanVanHoa;
using TSFramework.App.Models;
using TSFramework.App.Processors;

namespace CenIT.CMS.Module.BackEnd.Cores.Biz.DiSanVanHoa
{
    public class LCT_NgayKhoaDangKyBiz
    {
        private const string DATA_PROVIDER_NAME = "CenITProvider";
        private readonly string _lct_ngaykhoadangky_Save = "LCT_NgayKhoaDangKy_Save_v2";
        private readonly string _lct_ngaykhoadangky_Get = "LCT_NgayKhoaDangKy_Get_v2";
        private readonly string _lct_ngaykhoadangky_Delete = "LCT_NgayKhoaDangKy_Delete";
        private readonly string _lct_ngaykhoadangky_GetByID = "LCT_NgayKhoaDangKy_GetByID";
        private readonly string _lct_ngaykhoadangky_GetByDate = "LCT_NgayKhoaDangKy_GetByDate";
        private readonly string _lct_ngaykhoadangky_GetDSByMonthAndYear = "LCT_NgayKhoaDangKy_GetDSByMonthAndYear";


        /// <summary>
        /// Lấy toàn bộ danh sách theo giá trị lọc
        /// </summary>
        /// <returns>Danh sách LCT_NgayKhoaDangKy</returns>
        public List<LCT_NgayKhoaDangKyModel> LoadList(out int total, BaseSearchModel search)
        {
            search = search ?? new BaseSearchModel { Search = null, Order = "1", OrderDir = "ASC", StartIndex = 0, PageSize = -1 };
            var data = AppProcessor.ProcedureProvider.ExecuteTypedList<LCT_NgayKhoaDangKyModel>(_lct_ngaykhoadangky_Get,
                DATA_PROVIDER_NAME, search.Search, search.Order, search.OrderDir, search.StartIndex, search.PageSize);
            total = 0;
            if (data != null && data.Count > 0)
                total = int.Parse(data.First()?.TotalRecord.ToString() ?? "0");
            return data;
        }

        /// <summary>
        /// Lấy toàn bộ danh sách theo giá trị lọc
        /// </summary>
        /// <returns>Danh sách LCT_NgayKhoaDangKy</returns>
        public List<LCT_NgayKhoaDangKyModel> LoadListByMonthAndYear(int month, int year)
        {
            var data = AppProcessor.ProcedureProvider.ExecuteTypedList<LCT_NgayKhoaDangKyModel>(_lct_ngaykhoadangky_GetDSByMonthAndYear,
                DATA_PROVIDER_NAME, month, year);
            return data;
        }

        /// <summary>
        /// Lấy toàn bộ danh sách LCT_NgayKhoaDangKy
        /// </summary>
        /// <returns>Danh sách LCT_NgayKhoaDangKy</returns>
        public List<LCT_NgayKhoaDangKyModel> GetAll()
        {
            int total;
            var list = LoadList(out total, null);
            return list;
        }

        /// <summary>
        /// Lấy danh sách LCT_NgayKhoaDangKy theo ID
        /// </summary>
        /// <returns>Danh sách LCT_NgayKhoaDangKy</returns>
        public LCT_NgayKhoaDangKyModel LoadDetail(int ID)
        {
            var data = AppProcessor.ProcedureProvider.ExecuteScalarObject<LCT_NgayKhoaDangKyModel>(_lct_ngaykhoadangky_GetByID, DATA_PROVIDER_NAME, ID);
            return data;
        }

        /// <summary>
        /// Lấy danh sách LCT_NgayKhoaDangKy theo Ngay
        /// </summary>
        /// <returns>Danh sách LCT_NgayKhoaDangKy</returns>
        public LCT_NgayKhoaDangKyModel LoadDetailByDate(DateTime Ngay)
        {
            var data = AppProcessor.ProcedureProvider.ExecuteScalarObject<LCT_NgayKhoaDangKyModel>(_lct_ngaykhoadangky_GetByDate, DATA_PROVIDER_NAME, Ngay);
            return data;
        }

        /// <summary>
        /// Xóa danh sách LCT_NgayKhoaDangKy theo ID
        /// </summary>
        /// <returns> Kết quả thực hiện</returns>
        public int Delete(int ID, string UserName)
        {
            var result = AppProcessor.ProcedureProvider.Execute(_lct_ngaykhoadangky_Delete, DATA_PROVIDER_NAME, ID, UserName);
            return result.GetValueOrDefault(0);
        }

        /// <summary>
        /// Cập nhật danh sách LCT_NgayKhoaDangKy theo dữ liệu đầu vào
        /// </summary>
        /// <returns> Kết quả thực hiện</returns>
        public int Save(LCT_NgayKhoaDangKyModel model, string savedBy)
        {
            var result = AppProcessor.ProcedureProvider.Execute(_lct_ngaykhoadangky_Save, DATA_PROVIDER_NAME
               , model.ID
               , model.Date
               , model.DiaDiemBiKhoaIDs
               , model.Reason
            , savedBy);
            return result.GetValueOrDefault(0);
        }
    }
}