using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;
using CenIT.CMS.Module.BackEnd.Cores.Models.TheLoaiTinBai;
using System.Collections.Generic;
using System.Linq;
using TSFramework.App.Models;
using TSFramework.App.Processors;

namespace CenIT.CMS.Module.BackEnd.Cores.Biz.TheLoaiTinBai
{
    public class TheLoaiTinBaiBiz
    {
        private const string DATA_PROVIDER_NAME = "CenITProvider";
        private const string TU_TheLoaiTinBai_Get = "TU_TheLoaiTinBai_Get";
        private const string TU_TheLoaiTinBai_GetByID = "TU_TheLoaiTinBai_GetByID";
        private const string TU_TheLoaiTinBai_Delete = "TU_TheLoaiTinBai_Delete";
        private const string TU_TheLoaiTinBai_Save = "TU_TheLoaiTinBai_Save";
        private const string TU_TheLoaiTinBai_ExportAll = "TU_TheLoaiTinBai_ExportAll";

        private List<TheLoaiTinBaiModel> Get(out int total, BaseSearchModel search)
        {
            search = search ?? new BaseSearchModel
            {
                Search = null,
                Order = "1",
                OrderDir = "ASC",
                StartIndex = 0,
                PageSize = -1
            };

            var list = AppProcessor.ProcedureProvider.ExecuteTypedList<TheLoaiTinBaiModel>(TU_TheLoaiTinBai_Get,
                DATA_PROVIDER_NAME,
                search.Search,
                search.Order,
                search.OrderDir,
                search.StartIndex,
                search.PageSize);

            total = 0;
            if (list != null && list.Count > 0)
                total = int.Parse(list.First()?.TotalRow.ToString() ?? "0");
            return list;
        }

        public List<TheLoaiTinBaiModel> GetList(out int total, BaseSearchModel search = null)
        {
            var list = Get(out total, search);
            return list;
        }

        public int Save(TheLoaiTinBaiModel model)
        {
            var result = AppProcessor.ProcedureProvider.Execute(TU_TheLoaiTinBai_Save
                , DATA_PROVIDER_NAME,
                model.TheLoai_ID,
                model.KyHieu,
                model.TenTheLoai,
                model.NgayApDung,
                model.NhuanBut,
                model.NguoiTao
                );

            return result.GetValueOrDefault(0);
        }
        private TheLoaiTinBaiModel LoadDetail(int ID)
        {
            var data =
                AppProcessor.ProcedureProvider.ExecuteScalarObject<TheLoaiTinBaiModel>(TU_TheLoaiTinBai_GetByID, DATA_PROVIDER_NAME,
                    ID);
            return data;
        }

        public TheLoaiTinBaiModel GetById(int ID)
        {
            var result = LoadDetail(ID);
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public bool Delete(TheLoaiTinBaiModel model)
        {
            var result = AppProcessor.ProcedureProvider.Execute(TU_TheLoaiTinBai_Delete, DATA_PROVIDER_NAME, model.KyHieu);
            return result > 0;
        }

        /// <summary>
        /// Lấy tất cả thể loại tin bài
        /// </summary>
        /// <returns></returns>
        public List<TheLoaiTinBaiModel> GetAll()
        {
            int total;
            var listTheLoai = Get(out total, null);
            return listTheLoai;
        }

        public List<News_TheLoaiTinBaiExportModel> ExportAll()
        {
            var lst = AppProcessor.ProcedureProvider.ExecuteTypedList<News_TheLoaiTinBaiExportModel>(TU_TheLoaiTinBai_ExportAll, DATA_PROVIDER_NAME);
            return (lst ?? new List<News_TheLoaiTinBaiExportModel>());
        }

    }
}