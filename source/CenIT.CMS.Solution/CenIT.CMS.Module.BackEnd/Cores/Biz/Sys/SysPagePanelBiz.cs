using System;
using System.Collections.Generic;
using System.Linq;
using CenIT.CMS.Module.BackEnd.Cores.Models.Sys;
using TSFramework.App.Models;
using TSFramework.App.Processors;

namespace CenIT.CMS.Module.BackEnd.Cores.Biz.Sys
{
    public class SysPagePanelBiz
    {
        private const string DATA_PROVIDER_NAME = "CenITProvider";
        private readonly string _sysPagePanelDelete = "Sys_PagePanel_Delete";
        private readonly string _sysPagePanelGet = "Sys_PagePanel_Get";
        private readonly string _sysPagePanelGetById = "Sys_PagePanel_GetById";
        private readonly string _sysPagePanelGetByKey = "Sys_PagePanel_GetByKey";
        //private readonly string _sysPagePanelSave = "Sys_PagePanel_Save";

        private List<SysPagePanelModel> Get(Guid? pageId, out int total, BaseSearchModel search)
        {
            search = search ?? new BaseSearchModel
            {
                Search = null,
                Order = "1",
                OrderDir = "ASC",
                StartIndex = 0,
                PageSize = -1
            };

            var listPanels = AppProcessor.ProcedureProvider.ExecuteTypedList<SysPagePanelModel>(_sysPagePanelGet,
                DATA_PROVIDER_NAME,
                pageId,
                search.Search,
                search.Order,
                search.OrderDir,
                search.StartIndex,
                search.PageSize);

            total = 0;
            if (listPanels != null && listPanels.Count > 0)
                total = int.Parse(listPanels.First()?.TotalRow.ToString() ?? "0");
            return listPanels;
        }

        private SysPagePanelModel LoadDetail(string pageKey)
        {
            var dataPage = AppProcessor.ProcedureProvider.ExecuteScalarObject<SysPagePanelModel>(_sysPagePanelGetByKey, DATA_PROVIDER_NAME, pageKey);
            return dataPage;
        }

        private SysPagePanelModel LoadDetail(Guid? pageId)
        {
            var dataPage = AppProcessor.ProcedureProvider.ExecuteScalarObject<SysPagePanelModel>(_sysPagePanelGetById, DATA_PROVIDER_NAME, pageId);
            return dataPage;
        }

        public bool Delete(SysPagePanelModel model)
        {
            var result = AppProcessor.ProcedureProvider.Execute(_sysPagePanelDelete, DATA_PROVIDER_NAME, model.PageId, model.UpdatedBy);
            return result == 1;
        }

        public List<SysPagePanelModel> GetAll(Guid? pageId = null)
        {
            int total;
            var listPanels = Get(pageId, out total, null);
            return listPanels;
        }

        public List<SysPagePanelModel> GetViaPage(Guid? pageId)
        {
            int total;
            var listPanels = Get(pageId, out total, null);
            return listPanels;
        }

        public SysPagePanelModel GetByKey(string labelKey)
        {
            var page = LoadDetail(labelKey);
            return page;
        }

        public SysPagePanelModel GetById(Guid? pageId)
        {
            var page = LoadDetail(pageId);
            return page;
        }

        public List<SysPagePanelModel> GetList(out int total, Guid? pageId = null, BaseSearchModel search = null)
        {
            var listPanels = Get(pageId, out total, search);
            return listPanels;
        }

    }
}