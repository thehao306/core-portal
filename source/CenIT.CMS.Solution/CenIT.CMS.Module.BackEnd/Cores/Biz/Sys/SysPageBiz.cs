using System;
using System.Collections.Generic;
using System.Linq;
using CenIT.CMS.Module.BackEnd.Cores.Models.Sys;
using TSFramework.App.Models;
using TSFramework.App.Processors;

namespace CenIT.CMS.Module.BackEnd.Cores.Biz.Sys
{
    public class SysPageBiz
    {
        private const string DATA_PROVIDER_NAME = "CenITProvider";
        private readonly string _sysPageDelete = "Sys_Page_Delete";
        private readonly string _sysPageGet = "Sys_Page_Get";
        private readonly string _sysPageGetById = "Sys_Page_GetById";
        private readonly string _sysPageGetByKey = "Sys_Page_GetByKey";
        private readonly string _sysPageSave = "Sys_Page_Save";
        private readonly string _sysPageGetHomePage = "Sys_Page_GetHomePage";
        private readonly string _sysPageSavePanels = "Sys_Page_SavePanels";
        private readonly string _sysPageGetByUrlPath = "Sys_Page_GetByUrlPath";
        private readonly string _sysPageGetTree = "Sys_Page_GetTree";

        private List<SysPageModel> Get(out int total, BaseSearchModel search)
        {
            search = search ?? new BaseSearchModel
            {
                Search = null,
                Order = "1",
                OrderDir = "ASC",
                StartIndex = 0,
                PageSize = -1
            };

            var listPages = AppProcessor.ProcedureProvider.ExecuteTypedList<SysPageModel>(_sysPageGet,
                DATA_PROVIDER_NAME,
                search.Search,
                search.Order,
                search.OrderDir,
                search.StartIndex,
                search.PageSize);

            total = 0;
            if (listPages != null && listPages.Count > 0)
                total = int.Parse(listPages.First()?.TotalRow.ToString() ?? "0");
            return listPages;
        }

        private SysPageModel LoadDetail(string pageKey)
        {
            var dataPage = AppProcessor.ProcedureProvider.ExecuteScalarObject<SysPageModel>(_sysPageGetByKey, DATA_PROVIDER_NAME, pageKey);
            return dataPage;
        }

        private SysPageModel LoadDetail(Guid? pageId)
        {
            var dataPage = AppProcessor.ProcedureProvider.ExecuteScalarObject<SysPageModel>(_sysPageGetById, DATA_PROVIDER_NAME, pageId);
            return dataPage;
        }

        public SysPageModel GetHomePage()
        {
            var dataPage = AppProcessor.ProcedureProvider.ExecuteScalarObject<SysPageModel>(_sysPageGetHomePage, DATA_PROVIDER_NAME);
            return dataPage;
        }

        public bool Delete(SysPageModel model)
        {
            var result = AppProcessor.ProcedureProvider.Execute(_sysPageDelete, DATA_PROVIDER_NAME, model.PageId, model.UpdatedBy);
            return result == 1;
        }

        public List<SysPageModel> GetAll()
        {
            int total;
            var listPages = Get(out total, null);
            return listPages;
        }

        public SysPageModel GetByKey(string labelKey)
        {
            var page = LoadDetail(labelKey);
            return page;
        }

        public SysPageModel GetById(Guid? pageId)
        {
            var page = LoadDetail(pageId);
            return page;
        }

        public List<SysPageModel> GetList(out int total, BaseSearchModel search = null)
        {
            var listPages = Get(out total, search);
            return listPages;
        }

        public int Save(SysPageModel model)
        {
            var result = AppProcessor.ProcedureProvider.Execute(_sysPageSave, DATA_PROVIDER_NAME,
                model.PageId,
                model.PageKey,
                model.PageName,
                model.IsHomePage,
                model.UpdatedBy
            );

            return result.GetValueOrDefault(0);
        }

        public int SavePanels(SysPageModel model)
        {
            var result = AppProcessor.ProcedureProvider.Execute(_sysPageSavePanels, DATA_PROVIDER_NAME,
                model.PageId,
                model.Panels,
                model.DataControls,
                model.UpdatedBy
            );

            return result.GetValueOrDefault(0);
        }

        // [P1 CORE-04] Lay trang theo Url dong
        public SysPageModel GetByUrlPath(int portalId, string urlPath)
        {
            var page = AppProcessor.ProcedureProvider.ExecuteScalarObject<SysPageModel>(_sysPageGetByUrlPath, DATA_PROVIDER_NAME, portalId, urlPath);
            return page;
        }

        // [P1 CORE-04] Lay cay danh muc trang da cap cho Portal
        public List<SysPageModel> GetTree(int portalId)
        {
            var list = AppProcessor.ProcedureProvider.ExecuteTypedList<SysPageModel>(_sysPageGetTree, DATA_PROVIDER_NAME, portalId);
            return list ?? new List<SysPageModel>();
        }
    }
}