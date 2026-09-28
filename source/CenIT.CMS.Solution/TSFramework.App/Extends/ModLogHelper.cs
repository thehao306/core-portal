using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using TSFramework.App.Attributes;
using TSFramework.App.BaseApps;
using TSFramework.App.Models;
using TSFramework.App.Processors;
using TSFramework.Core.Helpers;

namespace TSFramework.App
{
    public static class ModLogHelper
    {
        private const string DATA_PROVIDER_NAME = "CenITProvider";
        private const string sys_ModLog_Save = "sys_ModLog_Save";

        // [ATTT SEC-LOG-01] Che (redact) cac tham so nhay cam khoi Query/URL truoc khi ghi log,
        // tranh lo token reset mat khau, mat khau, OTP, key... vao bang Sys_ModLog.
        private static readonly System.Text.RegularExpressions.Regex SensitiveParam =
            new System.Text.RegularExpressions.Regex(
                @"(?<key>token|password|pass|pwd|otp|key|secret|access_token|refresh_token)=([^&#\s]*)",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase | System.Text.RegularExpressions.RegexOptions.Compiled);

        private static string RedactSensitive(string value)
        {
            if (string.IsNullOrEmpty(value)) return value;
            return SensitiveParam.Replace(value, "${key}=***REDACTED***");
        }

        public static int Save(ModLogModel model)
        {
            var result = AppProcessor.ProcedureProvider.Execute(sys_ModLog_Save, DATA_PROVIDER_NAME,
                            model.Message,
                            model.ModuleId,
                            model.Caller,
                            model.Action,
                            model.Query,
                            model.LogText,
                            model.URL,
                            model.RawURL,
                            model.IP,
                            model.LogUser,
                            model.LogLevel,
                            model.Logger
                            );
            return result.GetValueOrDefault(0);
        }

        public static int SaveAuthen(AuthorizationContext context, string message, string loglevel = "INFO", string logtext = "", string actionTypeName = "")
        {
            var areaName = "";
            if (context.Controller.ControllerContext.RouteData.DataTokens["area"] != null)
            {
                areaName = context.Controller.ControllerContext.RouteData.DataTokens["area"].ToString();
            }

            var strLogger = areaName + "/" + context.ActionDescriptor.ActionName + "?query=" + RedactSensitive(context.HttpContext.Request.Url.Query.ToLower());

            ModLogModel model = new ModLogModel();
            model.Message = message;
            model.LogLevel = loglevel;
            model.LogText = logtext + " nd: " + strLogger;
            model.Logger = strLogger;
            model.Caller = context.ActionDescriptor.ControllerDescriptor.ControllerName;
            model.Action = getActionTypeName(actionTypeName);
            model.Query = RedactSensitive(context.HttpContext.Request.Url.Query.ToLower());
            model.URL = RedactSensitive(context.HttpContext.Request.Url.AbsoluteUri.ToLower());
            model.RawURL = RedactSensitive(context.HttpContext.Request.RawUrl.ToLower());
            model.IP = context.HttpContext.Request.UserHostAddress;
            model.LogUser = context.HttpContext.User.Identity.Name;
            return Save(model);
        }

        public static int SaveError(HttpContext context, string message, string loglevel = "ERROR", string logtext = "")
        {
            //if (message == "") message = context.Error.Message;
            if (logtext == "") logtext = "exc: " + context.Error.StackTrace;

            var handler = context.CurrentHandler as MvcHandler;
            var areaName = "";
            if (handler.RequestContext.RouteData.DataTokens["area"] != null)
            {
                areaName = handler.RequestContext.RouteData.DataTokens["area"].ToString();
            }

            ModLogModel model = new ModLogModel();
            model.Message = message;
            model.LogLevel = loglevel;
            model.LogText = logtext;
            model.Logger = areaName;
            model.Caller = handler.RequestContext.RouteData.Values["controller"].ToString();
            model.Action = "Failure";
            model.Query = RedactSensitive(context.Request.Url.Query.ToLower());
            model.URL = RedactSensitive(context.Request.Url.AbsoluteUri.ToLower());
            model.RawURL = RedactSensitive(context.Request.RawUrl.ToLower());
            model.IP = context.Request.UserHostAddress;
            model.LogUser = context.User.Identity.Name;
            return Save(model);
        }

        private static string getActionTypeName(string actionTypeName)
        {
            switch (actionTypeName)
            {
                case "Add":
                    return "Created";
                case "Edit":
                    return "Updated";
                case "Delete":
                    return "Deleted";
                default:
                    return "Success";
            }

        }

    }
}