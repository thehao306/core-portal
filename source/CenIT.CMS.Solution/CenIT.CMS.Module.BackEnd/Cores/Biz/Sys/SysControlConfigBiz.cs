using System;
using CenIT.CMS.Module.BackEnd.Cores.Models.Sys;
using TSFramework.App.Processors;

namespace CenIT.CMS.Module.BackEnd.Cores.Biz.Sys
{
    public class SysControlConfigBiz
    {
        private const string DATA_PROVIDER_NAME = "CenITProvider";
        private readonly string _sysControlConfigGetByControl = "Sys_ControlConfig_GetByControl";
        private readonly string _sysControlConfigSave = "Sys_ControlConfig_Save";

        public SysControlConfigModel GetByControl(Guid? controllId)
        {
            var dataControlConfig = AppProcessor.ProcedureProvider.ExecuteScalarObject<SysControlConfigModel>(_sysControlConfigGetByControl, DATA_PROVIDER_NAME, controllId);
            return dataControlConfig;
        }

        public int Save(SysControlConfigModel model)
        {
            var result = AppProcessor.ProcedureProvider.Execute(_sysControlConfigSave, DATA_PROVIDER_NAME,
                model.ControlId,
                model.FormData,
                model.UpdatedBy
            );

            return result.GetValueOrDefault(0);
        }

    }
}