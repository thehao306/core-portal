using System;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Biz.Sys;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Sys;
using CenIT.CMS.Module.BackEnd.Cores.Models.Sys;
using Newtonsoft.Json;
using TSFramework.App.Attributes;
using TSFramework.Core.Enums;

namespace CenIT.CMS.Module.BackEnd.Cores.Apps
{
    public abstract class BaseControlController<TConfigModel> : AppController 
        where TConfigModel : class, new()
    {
        protected readonly SysControlConfigCache ConfigCache;
        protected readonly SysControlConfigBiz ConfigBiz;

        protected BaseControlController()
        {
            ConfigCache = new SysControlConfigCache();
            ConfigBiz = new SysControlConfigBiz();
        }

        /// <summary>
        /// [P1 CORE-02] Tải cấu hình Control trực tiếp từ Database/Cache (không dùng Session)
        /// </summary>
        protected virtual TConfigModel LoadConfig(Guid? controlId)
        {
            if (!controlId.HasValue || controlId.Value == Guid.Empty)
            {
                return new TConfigModel();
            }

            var configRecord = ConfigCache.GetByControl(controlId.Value);
            if (configRecord != null && !string.IsNullOrWhiteSpace(configRecord.ConfigControl))
            {
                try
                {
                    var settings = new JsonSerializerSettings
                    {
                        TypeNameHandling = TypeNameHandling.None
                    };
                    return JsonConvert.DeserializeObject<TConfigModel>(configRecord.ConfigControl, settings) ?? new TConfigModel();
                }
                catch
                {
                    return new TConfigModel();
                }
            }

            return new TConfigModel();
        }

        /// <summary>
        /// [P1 CORE-03] Lưu cấu hình Control trực tiếp xuống Database và lưu Snapshot Revision (bỏ Session)
        /// </summary>
        protected virtual bool SaveControlConfig(Guid controlId, TConfigModel model, string updatedBy, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (controlId == Guid.Empty)
            {
                errorMessage = "Control ID không hợp lệ.";
                return false;
            }

            try
            {
                var settings = new JsonSerializerSettings
                {
                    TypeNameHandling = TypeNameHandling.None,
                    Formatting = Formatting.None
                };
                string jsonConfig = JsonConvert.SerializeObject(model, settings);

                var saveModel = new SysControlConfigModel
                {
                    ControlId = controlId,
                    FormData = jsonConfig,
                    ConfigControl = jsonConfig,
                    UpdatedBy = updatedBy ?? "System"
                };

                int result = ConfigBiz.Save(saveModel);
                if (result >= 1)
                {
                    // Xóa cache RAM của Control để nhận cấu hình mới
                    ConfigCache.InvalidateCache("SysControlConfigsCache");
                    return true;
                }

                errorMessage = "Không thể ghi dữ liệu cấu hình xuống Database.";
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }
    }
}
