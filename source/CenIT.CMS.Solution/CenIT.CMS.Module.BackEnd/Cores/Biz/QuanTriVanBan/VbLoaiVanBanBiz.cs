using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriVanBan;
using System.Collections.Generic;
using System.Linq;
using TSFramework.App.Models;
using TSFramework.App.Processors;

namespace CenIT.CMS.Module.BackEnd.Cores.Biz.QuanTriVanBan
{
    public class VbLoaiVanBanBiz
    {
        private const string DATA_PROVIDER_NAME = "CenITProvider";
        private const string vb_LoaiVanBan_Get = "vb_LoaiVanBan_Get";
        private const string vb_LoaiVanBan_GetByID = "vb_LoaiVanBan_GetByID";
        private const string vb_LoaiVanBan_Delete = "vb_LoaiVanBan_Delete";
        private const string vb_LoaiVanBan_Save = "vb_LoaiVanBan_Save";
        private const string vb_LoaiVanBan_ExportAll = "vb_LoaiVanBan_ExportAll";

        private List<VbLoaiVanBanModel> Get(out int total, BaseSearchModel search)
        {
            search = search ?? new BaseSearchModel
            {
                Search = null,
                Order = "1",
                OrderDir = "ASC",
                StartIndex = 0,
                PageSize = -1
            };

            var listLoaiVanBans = AppProcessor.ProcedureProvider.ExecuteTypedList<VbLoaiVanBanModel>(vb_LoaiVanBan_Get,
                DATA_PROVIDER_NAME,
                search.Search,
                search.Order,
                search.OrderDir,
                search.StartIndex,
                search.PageSize);

            total = 0;
            if (listLoaiVanBans != null && listLoaiVanBans.Count > 0)
                total = int.Parse(listLoaiVanBans.First()?.TotalRow.ToString() ?? "0");
            return listLoaiVanBans;
        }

        public List<VbLoaiVanBanModel> GetList(out int total, BaseSearchModel search = null)
        {
            var listLoaiVanBans = Get(out total, search);
            return listLoaiVanBans;
        }

        public int Save(VbLoaiVanBanModel model)
        {
            var result = AppProcessor.ProcedureProvider.Execute(vb_LoaiVanBan_Save
                , DATA_PROVIDER_NAME,
                model.LoaiVanBanID,
                model.Ten,
                model.ViTri);

            return result.GetValueOrDefault(0);
        }

        private VbLoaiVanBanModel LoadDetail(int loaiVanBanId)
        {
            var dataLoaiVanBan =
                AppProcessor.ProcedureProvider.ExecuteScalarObject<VbLoaiVanBanModel>(vb_LoaiVanBan_GetByID, DATA_PROVIDER_NAME,
                    loaiVanBanId);
            return dataLoaiVanBan;
        }

        public VbLoaiVanBanModel GetById(int loaiVanBanId)
        {
            var loaiVanBan = LoadDetail(loaiVanBanId);
            return loaiVanBan;
        }

        public bool Delete(VbLoaiVanBanModel model)
        {
            var result = AppProcessor.ProcedureProvider.Execute(vb_LoaiVanBan_Delete, DATA_PROVIDER_NAME, model.LoaiVanBanID);
            return result == model.LoaiVanBanID;
        }

        public List<VbLoaiVanBanModel> GetAll()
        {
            int total;
            var listLVBs = Get(out total, null);
            return listLVBs;
        }

        public List<VB_LoaiVanBansExportModel> ExportAll()
        {
            var lst = AppProcessor.ProcedureProvider.ExecuteTypedList<VB_LoaiVanBansExportModel>(vb_LoaiVanBan_ExportAll, DATA_PROVIDER_NAME);
            return (lst ?? new List<VB_LoaiVanBansExportModel>());
        }
    }
}