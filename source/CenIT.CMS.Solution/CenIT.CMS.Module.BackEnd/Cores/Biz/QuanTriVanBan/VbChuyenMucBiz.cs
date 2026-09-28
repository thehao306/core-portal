using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriVanBan;
using System.Collections.Generic;
using System.Linq;
using TSFramework.App.Models;
using TSFramework.App.Processors;

namespace CenIT.CMS.Module.BackEnd.Cores.Biz.QuanTriVanBan
{
    public class VbChuyenMucBiz
    {
        private const string DATA_PROVIDER_NAME = "CenITProvider";
        private const string vb_ChuyenMuc_Get = "vb_ChuyenMuc_Get";
        private const string vb_ChuyenMuc_GetByID = "vb_ChuyenMuc_GetByID";
        private const string vb_ChuyenMuc_Delete = "vb_ChuyenMuc_Delete";
        private const string vb_ChuyenMuc_Save = "vb_ChuyenMuc_Save";

        private List<VbChuyenMucModel> Get(out int total, BaseSearchModel search)
        {
            search = search ?? new BaseSearchModel
            {
                Search = null,
                Order = "1",
                OrderDir = "ASC",
                StartIndex = 0,
                PageSize = -1
            };

            var listChuyenMucs = AppProcessor.ProcedureProvider.ExecuteTypedList<VbChuyenMucModel>(vb_ChuyenMuc_Get,
                DATA_PROVIDER_NAME,
                search.Search,
                search.Order,
                search.OrderDir,
                search.StartIndex,
                search.PageSize);

            total = 0;
            if (listChuyenMucs != null && listChuyenMucs.Count > 0)
                total = int.Parse(listChuyenMucs.First()?.TotalRow.ToString() ?? "0");
            return listChuyenMucs;
        }

        public List<VbChuyenMucModel> GetList(out int total, BaseSearchModel search = null)
        {
            var listChuyenMucs = Get(out total, search);
            return listChuyenMucs;
        }

        public int Save(VbChuyenMucModel model)
        {
            var result = AppProcessor.ProcedureProvider.Execute(vb_ChuyenMuc_Save,
                DATA_PROVIDER_NAME,
                model.ChuyenMucID,
                model.Ten,
                model.ViTri);

            return result.GetValueOrDefault(0);
        }

        private VbChuyenMucModel LoadDetail(int chuyenMucId)
        {
            var dataChuyenMuc =
                AppProcessor.ProcedureProvider.ExecuteScalarObject<VbChuyenMucModel>(vb_ChuyenMuc_GetByID, DATA_PROVIDER_NAME,
                    chuyenMucId);
            return dataChuyenMuc;
        }

        public VbChuyenMucModel GetById(int chuyenMucId)
        {
            var chuyenMuc = LoadDetail(chuyenMucId);
            return chuyenMuc;
        }

        public bool Delete(VbChuyenMucModel model)
        {
            var result = AppProcessor.ProcedureProvider.Execute(vb_ChuyenMuc_Delete, DATA_PROVIDER_NAME, model.ChuyenMucID);
            return result == model.ChuyenMucID;
        }

        public List<VbChuyenMucModel> GetAll()
        {
            int total;
            var list = Get(out total, null);
            return list;
        }
    }
}