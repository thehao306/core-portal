using System;
using System.Collections.Generic;
using CenIT.CMS.Module.BackEnd.Cores.Models.Sys;
using TSFramework.App.Processors;

namespace CenIT.CMS.Module.BackEnd.Cores.Biz.Sys
{
    public class SysContentRevisionBiz
    {
        private const string DATA_PROVIDER_NAME = "CenITProvider";
        private readonly string _sysContentRevisionSave = "Sys_ContentRevision_Save";
        private readonly string _sysContentRevisionGetHistory = "Sys_ContentRevision_GetHistory";
        private readonly string _sysContentRevisionGetSnapshot = "Sys_ContentRevision_GetSnapshot";

        public long Save(SysContentRevisionModel model)
        {
            if (model == null) return 0;

            var result = AppProcessor.ProcedureProvider.Execute(_sysContentRevisionSave, DATA_PROVIDER_NAME,
                model.ContentType,
                model.ContentId,
                model.Title,
                model.SnapshotJson,
                model.ChangeSummary,
                model.CreatedBy
            );

            return result.GetValueOrDefault(0);
        }

        public List<SysContentRevisionModel> GetHistory(string contentType, string contentId)
        {
            var list = AppProcessor.ProcedureProvider.ExecuteTypedList<SysContentRevisionModel>(_sysContentRevisionGetHistory,
                DATA_PROVIDER_NAME,
                contentType,
                contentId
            );

            return list ?? new List<SysContentRevisionModel>();
        }

        public SysContentRevisionModel GetSnapshot(long revisionId)
        {
            var snapshot = AppProcessor.ProcedureProvider.ExecuteScalarObject<SysContentRevisionModel>(_sysContentRevisionGetSnapshot,
                DATA_PROVIDER_NAME,
                revisionId
            );

            return snapshot;
        }
    }
}
