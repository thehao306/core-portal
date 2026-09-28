using CenIT.CMS.Module.BackEnd.Cores.Models.DiSanVanHoa;
using System.Collections.Generic;
using System.Linq;
using TSFramework.App.Models;
using TSFramework.App.Processors;

namespace CenIT.CMS.Module.BackEnd.Cores.Biz.DiSanVanHoa
{
    public class Cate_LoaiHinhDiTichBiz
    {
        private const string DATA_PROVIDER_NAME = "CenITProvider";
        private readonly string _Cate_LoaiHinhDiTich_Save = "Cate_LoaiHinhDiTich_Save";
        private readonly string _Cate_LoaiHinhDiTich_Get = "Cate_LoaiHinhDiTich_Get";
        private readonly string _Cate_LoaiHinhDiTich_Delete = "Cate_LoaiHinhDiTich_Delete";
        private readonly string _Cate_LoaiHinhDiTich_GetByID = "Cate_LoaiHinhDiTich_GetByID";
        
        /// <summary>
        /// Lấy toàn bộ danh sách theo giá trị lọc
        /// </summary>
        /// <returns>Danh sách Cate_LoaiHinhDiTich</returns>
        public List<Cate_LoaiHinhDiTichModel> LoadList(out int total, BaseSearchModel search)
        {
            search = search ?? new BaseSearchModel 
            { 
                Search = null, 
                Order = "0", 
                OrderDir = "ASC", 
                StartIndex = 0, 
                PageSize = -1 
            };
            var data = AppProcessor.ProcedureProvider.ExecuteTypedList<Cate_LoaiHinhDiTichModel>(_Cate_LoaiHinhDiTich_Get,
                DATA_PROVIDER_NAME, search.Search, search.Order, search.OrderDir, search.StartIndex, search.PageSize);
            total = 0;
            if (data != null && data.Count > 0)
                total = int.Parse(data.First()?.TotalRow.ToString() ?? "0");
            return data;
        }

        /// <summary>
        /// Lấy toàn bộ danh sách Cate_LoaiHinhDiTich
        /// </summary>
        /// <returns>Danh sách Cate_LoaiHinhDiTich</returns>
        public List<Cate_LoaiHinhDiTichModel> GetAll()
        {
            int total;
            var list = LoadList(out total, null);
            return list;
        }

        /// <summary>
        /// Lấy danh sách Cate_LoaiHinhDiTich theo ID
        /// </summary>
        /// <returns>Danh sách Cate_LoaiHinhDiTich</returns>
        public Cate_LoaiHinhDiTichModel LoadDetail(int ID)
        {
            var data = AppProcessor.ProcedureProvider.ExecuteScalarObject<Cate_LoaiHinhDiTichModel>(_Cate_LoaiHinhDiTich_GetByID, DATA_PROVIDER_NAME, ID);
            return data;
        }

        /// <summary>
        /// Xóa danh sách Cate_LoaiHinhDiTich theo ID
        /// </summary>
        /// <returns> Kết quả thực hiện</returns>
        public int Delete(Cate_LoaiHinhDiTichModel model, string username)
        {
            var result = AppProcessor.ProcedureProvider.Execute(_Cate_LoaiHinhDiTich_Delete, DATA_PROVIDER_NAME, model.LoaiDiSanVH_ID, username);
            return result.GetValueOrDefault(0);
        }

        /// <summary>
        /// Cập nhật danh sách Cate_LoaiHinhDiTich theo dữ liệu đầu vào
        /// </summary>
        /// <returns> Kết quả thực hiện</returns>
        public int Save(Cate_LoaiHinhDiTichModel model, string username)
        {
            var result = AppProcessor.ProcedureProvider.Execute(_Cate_LoaiHinhDiTich_Save, DATA_PROVIDER_NAME
               , model.LoaiDiSanVH_ID
               , model.TenLoaiDiSanVH
               , model.MaLoaiDiSanVH
               , model.ThuTu
               , model.SuDung
               , username);
            return result.GetValueOrDefault(0);
        }
    }
}
