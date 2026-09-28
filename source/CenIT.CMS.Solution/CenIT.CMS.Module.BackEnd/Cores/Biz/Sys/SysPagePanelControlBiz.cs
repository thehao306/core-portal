using System;
using System.Collections.Generic;
using CenIT.CMS.Module.BackEnd.Cores.Models.Sys;
using TSFramework.App.Processors;

namespace CenIT.CMS.Module.BackEnd.Cores.Biz.Sys
{
    public class SysPagePanelControlBiz
    {
        private const string DATA_PROVIDER_NAME = "CenITProvider";

        //private readonly string _sysControlDelete = "Sys_Control_Delete";
        //private readonly string _sysControlGet = "Sys_Control_Get";
        //private readonly string _sysControlGetById = "Sys_Control_GetById";
        private readonly string _sysControlGetViaPanel = "Sys_Control_GetViaPanel";

        //private List<SysPagePanelControlModel> Get(out int total, BaseSearchModel search)
        //{
        //    search = search ?? new BaseSearchModel
        //    {
        //        Search = null,
        //        Order = "1",
        //        OrderDir = "ASC",
        //        StartIndex = 0,
        //        PageSize = -1
        //    };

        //    var listControls = AppProcessor.ProcedureProvider.ExecuteTypedList<SysPagePanelControlModel>(_sysControlGet,
        //        DATA_PROVIDER_NAME,
        //        search.Search,
        //        search.Order,
        //        search.OrderDir,
        //        search.StartIndex,
        //        search.PageSize);

        //    total = 0;
        //    if (listControls != null && listControls.Count > 0)
        //        total = int.Parse(listControls.First()?.TotalRow.ToString() ?? "0");
        //    return listControls;
        //}

        //private SysPagePanelControlModel LoadDetail(Guid? pageId)
        //{
        //    var dataPage = AppProcessor.ProcedureProvider.ExecuteScalarObject<SysPagePanelControlModel>(_sysControlGetById, DATA_PROVIDER_NAME, pageId);
        //    return dataPage;
        //}

        //public bool Delete(SysPagePanelControlModel model)
        //{
        //    var result = AppProcessor.ProcedureProvider.Execute(_sysControlDelete, DATA_PROVIDER_NAME, model.PageId, model.UpdatedBy);
        //    return result == 1;
        //}

        //public List<SysPagePanelControlModel> GetAll()
        //{
        //    int total;
        //    var listControls = Get(out total, null);
        //    return listControls;
        //}

        //public SysPagePanelControlModel GetById(Guid? pageId)
        //{
        //    var page = LoadDetail(pageId);
        //    return page;
        //}

        //public List<SysPagePanelControlModel> GetList(out int total, BaseSearchModel search = null)
        //{
        //    var listControls = Get(out total, search);
        //    return listControls;
        //}

        public List<SysPagePanelControlModel> GetViaPanel(Guid? pageId, Guid? panelId)
        {
            var listControls = AppProcessor.ProcedureProvider.ExecuteTypedList<SysPagePanelControlModel>(_sysControlGetViaPanel,
                DATA_PROVIDER_NAME, pageId, panelId);

            return listControls;
        }
    }
}