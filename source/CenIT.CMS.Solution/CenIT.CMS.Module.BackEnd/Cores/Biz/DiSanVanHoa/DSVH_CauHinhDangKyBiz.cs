using System.Collections.Generic;
using System.Linq;
using CenIT.CMS.Module.BackEnd.Cores.Models.DiSanVanHoa;
using TSFramework.App.Models;
using TSFramework.App.Processors;

namespace CenIT.CMS.Module.BackEnd.Cores.Biz.DiSanVanHoa
{
    public class DSVH_CauHinhDangKyBiz
    {
        private const string DATA_PROVIDER_NAME = "CenITProvider";
        private readonly string _DSVH_CauHinhDangKy_Save = "DSVH_CauHinhDangKy_Save";
        private readonly string _DSVH_CauHinhDangKy_Get = "DSVH_CauHinhDangKy_Get";
        private readonly string _DSVH_CauHinhDangKy_Delete = "DSVH_CauHinhDangKy_Delete";
        private readonly string _DSVH_CauHinhDangKy_GetByID = "DSVH_CauHinhDangKy_GetByID";
        
        /// <summary>
        /// Lấy toàn bộ danh sách theo giá trị lọc
        /// </summary>
        /// <returns>Danh sách DSVH_CauHinhDangKy</returns>
        public List<DSVH_CauHinhDangKyModel> LoadList(out int total, BaseSearchModel search)
        {
            search = search ?? new BaseSearchModel 
            { 
                Search = null, 
                Order = "0", 
                OrderDir = "ASC", 
                StartIndex = 0, 
                PageSize = -1 
            };
            var data = AppProcessor.ProcedureProvider.ExecuteTypedList<DSVH_CauHinhDangKyModel>(_DSVH_CauHinhDangKy_Get,
                DATA_PROVIDER_NAME, search.Search, search.Order, search.OrderDir, search.StartIndex, search.PageSize);
            total = 0;
            if (data != null && data.Count > 0)
                total = int.Parse(data.First()?.TotalRow.ToString() ?? "0");
            return data;
        }

        /// <summary>
        /// Lấy toàn bộ danh sách DSVH_CauHinhDangKy
        /// </summary>
        /// <returns>Danh sách DSVH_CauHinhDangKy</returns>
        public List<DSVH_CauHinhDangKyModel> GetAll()
        {
            int total;
            var list = LoadList(out total, null);
            return list;
        }

        /// <summary>
        /// Lấy danh sách DSVH_CauHinhDangKy theo ID
        /// </summary>
        /// <returns>Danh sách DSVH_CauHinhDangKy</returns>
        public DSVH_CauHinhDangKyModel LoadDetail(int ID)
        {
            var data = AppProcessor.ProcedureProvider.ExecuteScalarObject<DSVH_CauHinhDangKyModel>(_DSVH_CauHinhDangKy_GetByID, DATA_PROVIDER_NAME, ID);
            return data;
        }

        /// <summary>
        /// Xóa danh sách DSVH_CauHinhDangKy theo ID
        /// </summary>
        /// <returns> Kết quả thực hiện</returns>
        public int Delete(DSVH_CauHinhDangKyModel model, string username)
        {
            var result = AppProcessor.ProcedureProvider.Execute(_DSVH_CauHinhDangKy_Delete, DATA_PROVIDER_NAME, model.CauHinh_ID, username);
            return result.GetValueOrDefault(0);
        }

        /// <summary>
        /// Cập nhật danh sách DSVH_CauHinhDangKy theo dữ liệu đầu vào
        /// </summary>
        /// <returns> Kết quả thực hiện</returns>
        public int Save(DSVH_CauHinhDangKyModel model, string username)
        {
            var result = AppProcessor.ProcedureProvider.Execute(_DSVH_CauHinhDangKy_Save, DATA_PROVIDER_NAME
               , model.CauHinh_ID
               , model.NgayDangKy
               , model.SoLuong
               , username);
            return result.GetValueOrDefault(0);
        }
    }
}
