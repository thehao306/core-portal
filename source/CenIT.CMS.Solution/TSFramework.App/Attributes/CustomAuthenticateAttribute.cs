using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using TSFramework.App.Principals;
using TSFramework.App.Processors;
using TSFramework.Core.Enums;
using TSFramework.Core.Helpers;

namespace TSFramework.App.Attributes
{
    public class CustomAuthenticateAttribute : AuthorizeAttribute
    {
        protected virtual AppPrincipal User => HttpContext.Current.User as AppPrincipal;

        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            if (filterContext.IsChildAction) return;
            RedirectToRouteResult routeData;
            if (AllowAnonymous(filterContext)) return;
            if (!filterContext.HttpContext.User.Identity.IsAuthenticated)
            {
                routeData = new RedirectToRouteResult
                (new RouteValueDictionary
                (
                    new
                    {
                        area = "",
                        controller = "Account",
                        action = "Login"
                    }
                ));
                filterContext.Result = routeData;
            }
            else
            {
                var actionAllowAnyPermission =
                    filterContext.ActionDescriptor.GetCustomAttributes(typeof(AllowAnyPermissionAttribute), false);
                var controllerAllowAnyPermission =
                    filterContext.ActionDescriptor.ControllerDescriptor.GetCustomAttributes(
                        typeof(AllowAnyPermissionAttribute), false);

                if (!actionAllowAnyPermission.Any() && !controllerAllowAnyPermission.Any())
                {
                    var areaName = filterContext.Controller.ControllerContext.RouteData.DataTokens["area"] as string;
                    var controllerName = filterContext.ActionDescriptor.ControllerDescriptor.ControllerName;
                    var actionTypes = filterContext.ActionDescriptor
                        .GetCustomAttributes(typeof(ActionTypeAttribute), false);
                    var currentActionType = actionTypes.Length > 0 ? actionTypes[0] as ActionTypeAttribute : null;

                    if (string.Equals(areaName, "Controls", System.StringComparison.OrdinalIgnoreCase))
                    {
                        if (currentActionType == null || (User != null && User.IsEditor))
                        {
                            base.OnAuthorization(filterContext);
                            return;
                        }
                    }

                    // [ATTT SEC-ACL-01] Fail-closed: action không khai báo [ActionType] thì
                    // KHÔNG được mặc nhiên cho qua. Trước đây khối này bị bỏ qua hoàn toàn
                    // khiến mọi user đã đăng nhập truy cập được, bất kể vai trò.
                    if (currentActionType == null)
                    {
                        filterContext.Result = new RedirectToRouteResult
                        (new RouteValueDictionary(new { area = "", controller = "Error", action = "AccessDenied" }));

                        ModLogHelper.SaveAuthen(filterContext, "thiếu khai báo ActionType", "WARN",
                            "actionType: (không khai báo)", "Unknown");
                    }
                    else
                    {
                        var actionTypeName = EnumHelper.GetDescription(currentActionType.Type);

                        if (!AppProcessor.Author.IsAllow(User.UserName, areaName, controllerName, actionTypeName))
                        {
                            routeData = new RedirectToRouteResult
                            (new RouteValueDictionary
                            (
                                new
                                {
                                    area = "",
                                    controller = "Error",
                                    action = "AccessDenied"
                                }
                            ));
                            filterContext.Result = routeData;

                            ModLogHelper.SaveAuthen(filterContext, "không có quyền", "WARN", "actionType: " + actionTypeName, actionTypeName);
                        }
                        else if (
                            actionTypeName == EnumHelper.GetDescription(EnumActionType.Add) ||
                            actionTypeName == EnumHelper.GetDescription(EnumActionType.Edit) ||
                            actionTypeName == EnumHelper.GetDescription(EnumActionType.Delete))
                        {
                            ModLogHelper.SaveAuthen(filterContext, "thao tác", "INFO", "actionType: " + actionTypeName, actionTypeName);
                        }

                    }
                }
            }

            base.OnAuthorization(filterContext);
        }

        private static bool AllowAnonymous(AuthorizationContext filterContext)
        {
            if (filterContext.ActionDescriptor.GetCustomAttributes(typeof(AllowAnonymousAttribute), true).Any()
                || filterContext.ActionDescriptor.ControllerDescriptor
                    .GetCustomAttributes(typeof(AllowAnonymousAttribute), true).Any())
            {
                return true;
            }

            var areaName = filterContext.Controller?.ControllerContext?.RouteData?.DataTokens["area"] as string;
            if (string.Equals(areaName, "Controls", System.StringComparison.OrdinalIgnoreCase)
                && !filterContext.ActionDescriptor.GetCustomAttributes(typeof(ActionTypeAttribute), false).Any())
            {
                return true;
            }

            return false;
        }

    }
}
