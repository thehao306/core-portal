using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriVanBan;
using System.Collections.Generic;
using System.Linq;
using TSFramework.App.Models;
using TSFramework.App.Processors;

namespace CenIT.CMS.Module.BackEnd.Cores.Biz.QuanTriVanBan
{
    public class VbLinhVucBiz
    {
        private const string DATA_PROVIDER_NAME = "CenITProvider";
        private const string vb_LinhVuc_Get = "vb_LinhVuc_Get";
        private const string vb_LinhVuc_GetAllByVBID = "vb_LinhVuc_GetAllByVBID";
        private const string vb_LinhVuc_GetByID = "vb_LinhVuc_GetByID";
        private const string vb_LinhVuc_Delete = "vb_LinhVuc_Delete";
        private const string vb_LinhVuc_Save = "vb_LinhVuc_Save";
        private const string vb_LinhVuc_ExportAll = "vb_LinhVuc_ExportAll";
        private const string vb_LinhVuc_ExportByVBID = "vb_LinhVuc_ExportByVBID";

        private List<VbLinhVucModel> Get(out int total, BaseSearchModel search)
        {
            search = search ?? new BaseSearchModel
            {
                Search = null,
                Order = "1",
                OrderDir = "ASC",
                StartIndex = 0,
                PageSize = -1
            };

            var lst = AppProcessor.ProcedureProvider.ExecuteTypedList<VbLinhVucModel>(vb_LinhVuc_Get,
                DATA_PROVIDER_NAME,
                search.Search,
                search.Order,
                search.OrderDir,
                search.StartIndex,
                search.PageSize);

            total = 0;
            if (lst != null && lst.Count > 0)
                total = int.Parse(lst.First()?.TotalRow.ToString() ?? "0");
            return lst ?? (new List<VbLinhVucModel>());
        }

        public List<VbLinhVucModel> GetList(out int total, BaseSearchModel search = null)
        {
            var listLinhVucs = Get(out total, search);
            return listLinhVucs;
        }

        public int Save(VbLinhVucModel model)
        {
            var result = AppProcessor.ProcedureProvider.Execute(vb_LinhVuc_Save
                , DATA_PROVIDER_NAME,
                model.TheLoaiID,
                model.Ten,
                model.ViTri);

            return result.GetValueOrDefault(0);
        }

        private VbLinhVucModel LoadDetail(int linhvucID)
        {
            var dataLinhVuc =
                AppProcessor.ProcedureProvider.ExecuteScalarObject<VbLinhVucModel>(vb_LinhVuc_GetByID, DATA_PROVIDER_NAME,
                    linhvucID);
            return dataLinhVuc;
        }

        public VbLinhVucModel GetById(int linhvucID)
        {
            var linhVuc = LoadDetail(linhvucID);
            return linhVuc;
        }

        public bool Delete(VbLinhVucModel model)
        {
            var result = AppProcessor.ProcedureProvider.Execute(vb_LinhVuc_Delete, DATA_PROVIDER_NAME, model.TheLoaiID);
            return result == model.TheLoaiID;
        }

        public List<VbLinhVucModel> GetAll()
        {
            int total;
            var listLVBs = Get(out total, null);
            return listLVBs;
        }

        // lấy danh sách lĩnh vực đã sử dụng trong văn bản
        public List<VbLinhVucModel> GetAllByVBID(int VBID)
        {
            var lst = AppProcessor.ProcedureProvider.ExecuteTypedList<VbLinhVucModel>(vb_LinhVuc_GetAllByVBID, DATA_PROVIDER_NAME,
                    VBID);
            return lst ?? (new List<VbLinhVucModel>());
        }

        public List<VB_LinhVucsExportModel> ExportAll()
        {
            var lst = AppProcessor.ProcedureProvider.ExecuteTypedList<VB_LinhVucsExportModel>(vb_LinhVuc_ExportAll, DATA_PROVIDER_NAME);
            return (lst ?? new List<VB_LinhVucsExportModel>());
        }

        public List<VB_VanBan_LinhVucExportModel> ExportByVBID(string ListVBID) // ListVBID = "3,24,88"
        {
            var lst = AppProcessor.ProcedureProvider.ExecuteTypedList<VB_VanBan_LinhVucExportModel>(vb_LinhVuc_ExportByVBID, DATA_PROVIDER_NAME,
                    ListVBID);
            return (lst ?? new List<VB_VanBan_LinhVucExportModel>());
        }

    }
}