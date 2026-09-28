using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriVanBan;
using System.Collections.Generic;
using System.Linq;
using TSFramework.App.Models;
using TSFramework.App.Processors;

namespace CenIT.CMS.Module.BackEnd.Cores.Biz.QuanTriVanBan
{
    public class VbNoiBanHanhBiz
    {
        private const string DATA_PROVIDER_NAME = "CenITProvider";
        private const string vb_NoiBanHanh_Get = "vb_NoiBanHanh_Get";
        private const string vb_NoiBanHanh_GetByID = "vb_NoiBanHanh_GetByID";
        private const string vb_NoiBanHanh_Delete = "vb_NoiBanHanh_Delete";
        private const string vb_NoiBanHanh_Save = "vb_NoiBanHanh_Save";
        private const string vb_NoiBanHanh_ExportAll = "vb_NoiBanHanh_ExportAll";

        private List<VbNoiBanHanhModel> Get(out int total, BaseSearchModel search)
        {
            search = search ?? new BaseSearchModel
            {
                Search = null,
                Order = "1",
                OrderDir = "ASC",
                StartIndex = 0,
                PageSize = -1
            };

            var list = AppProcessor.ProcedureProvider.ExecuteTypedList<VbNoiBanHanhModel>(vb_NoiBanHanh_Get
                      , DATA_PROVIDER_NAME,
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

        public List<VbNoiBanHanhModel> GetList(out int total, BaseSearchModel search = null)
        {
            var list = Get(out total, search);
            return list;
        }


        public int Save(VbNoiBanHanhModel model)
        {
            var result = AppProcessor.ProcedureProvider.Execute(vb_NoiBanHanh_Save
                , DATA_PROVIDER_NAME,
                model.ID,
                model.Ten,
                model.ViTri);

            return result.GetValueOrDefault(0);
        }

        private VbNoiBanHanhModel LoadDetail(int noiBanHanhID)
        {
            var dataNoiBanHanh =
                AppProcessor.ProcedureProvider.ExecuteScalarObject<VbNoiBanHanhModel>(vb_NoiBanHanh_GetByID, DATA_PROVIDER_NAME,
                    noiBanHanhID);
            return dataNoiBanHanh;
        }
        public VbNoiBanHanhModel GetById(int noiBanHanhID)
        {
            var noiBanHanh = LoadDetail(noiBanHanhID);
            return noiBanHanh;
        }

        public bool Delete(VbNoiBanHanhModel model)
        {
            var result = AppProcessor.ProcedureProvider.Execute(vb_NoiBanHanh_Delete, DATA_PROVIDER_NAME, model.ID);
            return result == model.ID;
        }

        public List<VbNoiBanHanhModel> GetAll()
        {
            int total;
            var listNBHs = Get(out total, null);
            return listNBHs;
        }

        public List<VB_NoiBanHanhExportModel> ExportAll()
        {
            var lst = AppProcessor.ProcedureProvider.ExecuteTypedList<VB_NoiBanHanhExportModel>(vb_NoiBanHanh_ExportAll, DATA_PROVIDER_NAME);
            return (lst ?? new List<VB_NoiBanHanhExportModel>());
        }

    }
}