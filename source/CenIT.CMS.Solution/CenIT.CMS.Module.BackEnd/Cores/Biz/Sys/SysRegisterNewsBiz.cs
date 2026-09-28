using CenIT.CMS.Module.BackEnd.Cores.Models.Sys;
using System.Collections.Generic;
using System.Linq;
using TSFramework.App.Models;
using TSFramework.App.Processors;

namespace CenIT.CMS.Module.BackEnd.Cores.Biz.Sys
{
    public class SysRegisterNewsBiz
    {
        private const string DATA_PROVIDER_NAME = "CenITProvider";

        public List<SysRegisterNewsModel> GetAll()
        {
            int total;
            var lst = Get(out total, null);
            return lst;
        }

        public List<SysRegisterNewsModel> Get(out int total, BaseSearchModel search)
        {
            search = search ?? new BaseSearchModel
            {
                Search = null,
                Order = "1",
                OrderDir = "ASC",
                StartIndex = 0,
                PageSize = -1
            };

            var lst = AppProcessor.ProcedureProvider.ExecuteTypedList<SysRegisterNewsModel>("News_Register_Get", DATA_PROVIDER_NAME
                , search.Search
                , search.Order
                , search.OrderDir
                , search.StartIndex
                , search.PageSize);

            total = 0;
            if (lst != null && lst.Count > 0) total = int.Parse(lst.First()?.TotalRow.ToString() ?? "0");
            return lst;
        }

        public SysRegisterNewsModel GetById(int Id)
        {
            var obj = AppProcessor.ProcedureProvider.ExecuteScalarObject<SysRegisterNewsModel>("News_Register_GetById", DATA_PROVIDER_NAME
                , Id);
            return obj;
        }

        /// <summary>
        /// Đăng ký nhận tin bài
        /// </summary>
        /// <returns></returns>
        public int Save(SysRegisterNewsModel model)
        {
            var result = AppProcessor.ProcedureProvider.Execute("News_Register_Save", DATA_PROVIDER_NAME
                , model.ID
                , model.Email);
            return result.GetValueOrDefault();
        }

        /// <summary>
        /// Hủy đăng ký nhận tin bài
        /// </summary>
        /// <returns></returns>
        public int Delete(SysRegisterNewsModel model)
        {
            var result = AppProcessor.ProcedureProvider.Execute("News_Register_Delete", DATA_PROVIDER_NAME
                , model.ID);
            return result.GetValueOrDefault();
        }

        /// <summary>
        /// Xóa mail đăng ký nhận tin bài
        /// </summary>
        /// <param name="email"></param>
        /// <returns></returns>
        public int DeleteByEmail(string email)
        {
            var result = AppProcessor.ProcedureProvider.Execute("News_Register_DeleteByEmail", DATA_PROVIDER_NAME
                , email);
            return result.GetValueOrDefault();
        }

    }
}