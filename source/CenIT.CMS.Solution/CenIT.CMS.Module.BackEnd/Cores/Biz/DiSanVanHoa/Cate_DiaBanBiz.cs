using CenIT.CMS.Module.BackEnd.Cores.Models.DiSanVanHoa;
using System.Collections.Generic;
using System.Linq;
using TSFramework.App.Models;
using TSFramework.App.Processors;


namespace CenIT.CMS.Module.BackEnd.Cores.Biz.DiSanVanHoa
{
    public class Cate_DiaBanBiz
    {
        private const string DATA_PROVIDER_NAME = "CenITProvider";
        private readonly string _Cate_DiaBan_Save = "Cate_DiaBan_Save";
        private readonly string _Cate_DiaBan_Get = "Cate_DiaBan_Get";
        private readonly string _Cate_DiaBan_Delete = "Cate_DiaBan_Delete";
        private readonly string _Cate_DiaBan_GetByID = "Cate_DiaBan_GetByID";
        
        /// <summary>
        /// Lấy toàn bộ danh sách theo giá trị lọc
        /// </summary>
        /// <returns>Danh sách Cate_DiaBan</returns>
        public List<Cate_DiaBanModel> LoadList(out int total, BaseSearchModel search)
        {
            search = search ?? new BaseSearchModel 
            { 
                Search = null, 
                Order = "0", 
                OrderDir = "ASC", 
                StartIndex = 0, 
                PageSize = -1 
            };
            var data = AppProcessor.ProcedureProvider.ExecuteTypedList<Cate_DiaBanModel>(_Cate_DiaBan_Get,
                DATA_PROVIDER_NAME, search.Search, search.Order, search.OrderDir, search.StartIndex, search.PageSize);
            total = 0;
            if (data != null && data.Count > 0)
                total = int.Parse(data.First()?.TotalRow.ToString() ?? "0");
            return data;
        }

        /// <summary>
        /// Lấy toàn bộ danh sách Cate_DiaBan
        /// </summary>
        /// <returns>Danh sách Cate_DiaBan</returns>
        public List<Cate_DiaBanModel> GetAll()
        {
            int total;
            var list = LoadList(out total, null);
            return list;
        }

        /// <summary>
        /// Lấy danh sách Cate_DiaBan theo ID
        /// </summary>
        /// <returns>Danh sách Cate_DiaBan</returns>
        public Cate_DiaBanModel LoadDetail(int ID)
        {
            var data = AppProcessor.ProcedureProvider.ExecuteScalarObject<Cate_DiaBanModel>(_Cate_DiaBan_GetByID, DATA_PROVIDER_NAME, ID);
            return data;
        }

        /// <summary>
        /// Xóa danh sách Cate_DiaBan theo ID
        /// </summary>
        /// <returns> Kết quả thực hiện</returns>
        public int Delete(Cate_DiaBanModel model, string username)
        {
            var result = AppProcessor.ProcedureProvider.Execute(_Cate_DiaBan_Delete, DATA_PROVIDER_NAME, model.DiaBan_ID, username);
            return result.GetValueOrDefault(0);
        }

        /// <summary>
        /// Cập nhật danh sách Cate_DiaBan theo dữ liệu đầu vào
        /// </summary>
        /// <returns> Kết quả thực hiện</returns>
        public int Save(Cate_DiaBanModel model, string username)
        {
            var result = AppProcessor.ProcedureProvider.Execute(_Cate_DiaBan_Save, DATA_PROVIDER_NAME
               , model.DiaBan_ID
               , model.TenDiaBan
               , model.MaDiaBan
               , model.HienThi
               , username);
            return result.GetValueOrDefault(0);
        }
    }
}
