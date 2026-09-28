using System.Collections.Generic;
using System.Linq;
using CenIT.CMS.Module.BackEnd.Cores.Models.DiSanVanHoa;
using TSFramework.App.Models;
using TSFramework.App.Processors;

namespace CenIT.CMS.Module.BackEnd.Cores.Biz.DiSanVanHoa
{
    public class Cate_CapDiTichBiz
    {
        private const string DATA_PROVIDER_NAME = "CenITProvider";
        private readonly string _Cate_CapDiTich_Save = "Cate_CapDiTich_Save";
        private readonly string _Cate_CapDiTich_Get = "Cate_CapDiTich_Get";
        private readonly string _Cate_CapDiTich_Get_IsUsing = "Cate_CapDiTich_Get_IsUsing";
        private readonly string _Cate_CapDiTich_Delete = "Cate_CapDiTich_Delete";
        private readonly string _Cate_CapDiTich_GetByID = "Cate_CapDiTich_GetByID";
        
        /// <summary>
        /// Lấy toàn bộ danh sách theo giá trị lọc
        /// </summary>
        /// <returns>Danh sách Cate_CapDiTich</returns>
        public List<Cate_CapDiTichModel> LoadList(out int total, BaseSearchModel search)
        {
            search = search ?? new BaseSearchModel 
            { 
                Search = null, 
                Order = "0", 
                OrderDir = "ASC", 
                StartIndex = 0, 
                PageSize = -1 
            };
            var data = AppProcessor.ProcedureProvider.ExecuteTypedList<Cate_CapDiTichModel>(_Cate_CapDiTich_Get,
                DATA_PROVIDER_NAME, search.Search, search.Order, search.OrderDir, search.StartIndex, search.PageSize);
            total = 0;
            if (data != null && data.Count > 0)
                total = int.Parse(data.First()?.TotalRow.ToString() ?? "0");
            return data;
        }

        public List<Cate_CapDiTichModel> LoadListIsUsing(bool IsUsing)
        {
            var data = AppProcessor.ProcedureProvider.ExecuteTypedList<Cate_CapDiTichModel>(_Cate_CapDiTich_Get_IsUsing,
                DATA_PROVIDER_NAME, IsUsing);
            return data;
        }

        /// <summary>
        /// Lấy toàn bộ danh sách Cate_CapDiTich
        /// </summary>
        /// <returns>Danh sách Cate_CapDiTich</returns>
        public List<Cate_CapDiTichModel> GetAll()
        {
            int total;
            var list = LoadList(out total, null);
            return list;
        }

        /// <summary>
        /// Lấy danh sách Cate_CapDiTich theo ID
        /// </summary>
        /// <returns>Danh sách Cate_CapDiTich</returns>
        public Cate_CapDiTichModel LoadDetail(int ID)
        {
            var data = AppProcessor.ProcedureProvider.ExecuteScalarObject<Cate_CapDiTichModel>(_Cate_CapDiTich_GetByID, DATA_PROVIDER_NAME, ID);
            return data;
        }

        /// <summary>
        /// Xóa danh sách Cate_CapDiTich theo ID
        /// </summary>
        /// <returns> Kết quả thực hiện</returns>
        public int Delete(Cate_CapDiTichModel model, string username)
        {
            var result = AppProcessor.ProcedureProvider.Execute(_Cate_CapDiTich_Delete, DATA_PROVIDER_NAME, model.CapDiTich_ID, username);
            return result.GetValueOrDefault(0);
        }

        /// <summary>
        /// Cập nhật danh sách Cate_CapDiTich theo dữ liệu đầu vào
        /// </summary>
        /// <returns> Kết quả thực hiện</returns>
        public int Save(Cate_CapDiTichModel model, string username)
        {
            var result = AppProcessor.ProcedureProvider.Execute(_Cate_CapDiTich_Save, DATA_PROVIDER_NAME
               , model.CapDiTich_ID
               , model.TenCapDiTich
               , model.MaCapDiTich
               , model.ThuTu
               , model.SuDung
               , username);
            return result.GetValueOrDefault(0);
        }
    }
}
