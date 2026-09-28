using System.Collections.Generic;
using System.Linq;
using CenIT.CMS.Module.BackEnd.Cores.Models.Sys;
using TSFramework.App.Models;
using TSFramework.App.Processors;

namespace CenIT.CMS.Module.BackEnd.Cores.Biz.Sys
{
    public class SysModLogBiz
    {
        private const string DATA_PROVIDER_NAME = "CenITProvider";
        private readonly string sys_ModLog_Get = "sys_ModLog_Get";
        //private readonly string sys_ModLog_Save = "sys_ModLog_Save";
        private readonly string sys_ModLog_Clear = "sys_ModLog_Clear";
        //private readonly string sys_ModLog_Delete = "sys_ModLog_Delete";
        private readonly string sys_ModLog_GetAction = "sys_ModLog_GetAction";

        private List<SysModLogModel> LoadList(out int total, BaseSearchModel search, SysModLogModel model)
        {
            search = search ?? new BaseSearchModel
            {
                Search = null,
                Order = "1",
                OrderDir = "ASC",
                StartIndex = 0,
                PageSize = -1
            };

            var lst_Log = AppProcessor.ProcedureProvider.ExecuteTypedList<SysModLogModel>(sys_ModLog_Get,
                DATA_PROVIDER_NAME,
                model.NgayBatDau,
                model.NgayKetThuc,
                model.Action,
                search.Search,
                search.Order,
                search.OrderDir,
                search.StartIndex,
                search.PageSize);

            total = 0;
            if (lst_Log != null && lst_Log.Count > 0)
                total = int.Parse(lst_Log.First()?.TotalRow.ToString() ?? "0");
            return lst_Log;
        }

        /// <summary>
        /// Lấy toàn bộ log theo giá trị lọc
        /// </summary>
        /// <param name="total"></param>
        /// <param name="search"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public List<SysModLogModel> GetList(out int total, BaseSearchModel search = null, SysModLogModel model = null)
        {
            var lst = LoadList(out total, search, model);
            return lst;
        }

        //// sử dụng hàm TSFramework.App.Extends.Save()
        //public int Save(SysModLogModel model)
        //{
        //    var result = AppProcessor.ProcedureProvider.Execute(sys_ModLog_Save, DATA_PROVIDER_NAME,
        //                    model.Message,
        //                    model.ModuleId,
        //                    model.Caller,
        //                    model.Action,
        //                    model.Query,
        //                    model.LogText,
        //                    model.URL,
        //                    model.RawURL,
        //                    model.IP,
        //                    model.LogUser,
        //                    model.LogLevel,
        //                    model.Logger
        //                    );
        //    return result.GetValueOrDefault(0);
        //}

        // xóa tất cả nhật ký
        public bool Clear()
        {
            var result = AppProcessor.ProcedureProvider.Execute(sys_ModLog_Clear, DATA_PROVIDER_NAME);
            return result > 0;
        }

        //// xóa nhật ký theo loại và ngày
        //public bool Delete(SysModLogModel model)
        //{
        //    var result = AppProcessor.ProcedureProvider.Execute(sys_ModLog_Delete, DATA_PROVIDER_NAME,
        //        model.NgayBatDau,
        //        model.NgayKetThuc,
        //        model.Action
        //        );
        //    return result > 0;
        //}

        /// <summary>
        /// Lấy danh sách action của log
        /// </summary>
        /// <param name=""></param>
        public List<SysModLogActionModel> GetAllAction()
        {
            var lst = AppProcessor.ProcedureProvider.ExecuteTypedList<SysModLogActionModel>(sys_ModLog_GetAction,
                DATA_PROVIDER_NAME);
            return lst;
        }
    }
}