using System.Linq;
using System.Collections.Generic;
using TSFramework.App.Processors;
using CenIT.CMS.Module.BackEnd.Cores.Models.Home;
using CenIT.CMS.Module.BackEnd.Areas.BackEnd.Models;

namespace CenIT.CMS.Module.BackEnd.Cores.Biz.Home
{
    public class DashboardBiz
    {
        private const string DATA_PROVIDER_NAME = "CenITProvider";
        private const string TK_Author_CalMoney = "TK_Author_CalMoney";
        private const string TK_Category_CalNews = "TK_Category_CalNews";
        private const string TK_LoaiVanBan_CalVanBans = "TK_LoaiVanBan_CalVanBans";        

        public List<TK_Author_CalMoneyModel> GetTK_Author_CalMoney(DashboardModel searchModel)
        {
            var lst = AppProcessor.ProcedureProvider.ExecuteTypedList<TK_Author_CalMoneyModel>(TK_Author_CalMoney,
                DATA_PROVIDER_NAME,
                searchModel.DateStart,
                searchModel.DateEnd,
                searchModel.Writer);
            return lst;
        }

        public List<TK_Category_CalNewsModel> GetTK_Category_CalNews(DashboardModel searchModel)
        {
            var lst = AppProcessor.ProcedureProvider.ExecuteTypedList<TK_Category_CalNewsModel>(TK_Category_CalNews,
                DATA_PROVIDER_NAME,
                searchModel.DateStart,
                searchModel.DateEnd,
                searchModel.Writer);
            return lst;
        }

        public List<TK_LoaiVanBan_CalVanBansModel> GetTK_LoaiVanBan_CalVanBans(DashboardModel searchModel)
        {
            var lst = AppProcessor.ProcedureProvider.ExecuteTypedList<TK_LoaiVanBan_CalVanBansModel>(TK_LoaiVanBan_CalVanBans,
                DATA_PROVIDER_NAME,
                searchModel.Thang);
            return lst;
        }

    }
}