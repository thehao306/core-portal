using System.Collections.Generic;
using System.Linq;
using CenIT.CMS.Module.BackEnd.Cores.Models.DiSanVanHoa;
using TSFramework.App.Models;
using TSFramework.App.Processors;

namespace CenIT.CMS.Module.BackEnd.Cores.Biz.DiSanVanHoa
{
    public class Cate_LoaiTaiChinhBiz
    {
        private const string DATA_PROVIDER_NAME = "CenITProvider";
        private readonly string _Cate_LoaiTaiChinh_Save = "Cate_LoaiTaiChinh_Save";
        private readonly string _Cate_LoaiTaiChinh_Get = "Cate_LoaiTaiChinh_Get";
        private readonly string _Cate_LoaiTaiChinh_Delete = "Cate_LoaiTaiChinh_Delete";
        private readonly string _Cate_LoaiTaiChinh_GetByID = "Cate_LoaiTaiChinh_GetByID";
        
        /// <summary>
        /// Lấy toàn bộ danh sách theo giá trị lọc
        /// </summary>
        /// <returns>Danh sách Cate_LoaiTaiChinh</returns>
        public List<Cate_LoaiTaiChinhModel> LoadList(out int total, BaseSearchModel search)
        {
            search = search ?? new BaseSearchModel 
            { 
                Search = null, 
                Order = "0", 
                OrderDir = "ASC", 
                StartIndex = 0, 
                PageSize = -1 
            };
            var data = AppProcessor.ProcedureProvider.ExecuteTypedList<Cate_LoaiTaiChinhModel>(_Cate_LoaiTaiChinh_Get,
                DATA_PROVIDER_NAME, search.Search, search.Order, search.OrderDir, search.StartIndex, search.PageSize);
            total = 0;
            if (data != null && data.Count > 0)
                total = data.First()?.TotalRow ?? 0;
            return data ?? new List<Cate_LoaiTaiChinhModel>();
        }

        /// <summary>
        /// Lấy toàn bộ danh sách Cate_LoaiTaiChinh
        /// </summary>
        /// <returns>Danh sách Cate_LoaiTaiChinh</returns>
        public List<Cate_LoaiTaiChinhModel> GetAll()
        {
            int total;
            var list = LoadList(out total, null);
            return list;
        }

        /// <summary>
        /// Lấy danh sách Cate_LoaiTaiChinh theo ID
        /// </summary>
        /// <returns>Danh sách Cate_LoaiTaiChinh</returns>
        public Cate_LoaiTaiChinhModel LoadDetail(int ID)
        {
            var data = AppProcessor.ProcedureProvider.ExecuteScalarObject<Cate_LoaiTaiChinhModel>(_Cate_LoaiTaiChinh_GetByID, DATA_PROVIDER_NAME, ID);
            return data;
        }

        /// <summary>
        /// Xóa danh sách Cate_LoaiTaiChinh theo ID
        /// </summary>
        /// <returns> Kết quả thực hiện</returns>
        public int Delete(Cate_LoaiTaiChinhModel model, string username)
        {
            var result = AppProcessor.ProcedureProvider.Execute(_Cate_LoaiTaiChinh_Delete, DATA_PROVIDER_NAME, model.LoaiTaiChinh_ID, username);
            return result.GetValueOrDefault(0);
        }

        /// <summary>
        /// Cập nhật danh sách Cate_LoaiTaiChinh theo dữ liệu đầu vào
        /// </summary>
        /// <returns> Kết quả thực hiện</returns>
        public int Save(Cate_LoaiTaiChinhModel model, string username)
        {
            var result = AppProcessor.ProcedureProvider.Execute(_Cate_LoaiTaiChinh_Save, DATA_PROVIDER_NAME
               , model.LoaiTaiChinh_ID
               , model.MaLoaiTaiChinh
               , model.TenLoaiTaiChinh
               , model.ThuTu
               , model.HienThi
               , username);
            return result.GetValueOrDefault(0);
        }
    }
}
