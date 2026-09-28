using CenIT.CMS.Module.BackEnd.Cores.Models.QuanLyThongKeNhuanBut;
using System.Collections.Generic;
using System.Linq;
using TSFramework.App.Processors;

namespace CenIT.CMS.Module.BackEnd.Cores.Biz.QuanLyThongKeNhuanBut
{
    public class TK_NhuanButBiz
    {
        private const string DATA_PROVIDER_NAME = "CenITProvider";
        private const string TB_New_Author_CalMoney = "TB_New_Author_CalMoney";

        public List<TK_NhuanButModel> Get(out int total, TK_NhuanButSearchModel searchModel)
        {

            var list = AppProcessor.ProcedureProvider.ExecuteTypedList<TK_NhuanButModel>(TB_New_Author_CalMoney,
                DATA_PROVIDER_NAME,
                searchModel.DateStart,
                searchModel.DateEnd,
                searchModel.Writer);
            total = 0;
            if (list != null && list.Count > 0)
                total = int.Parse(list.First()?.TotalRow.ToString() ?? "0");
            return list;
        }
        public List<TK_NhuanButModel> GetList(out int total, TK_NhuanButSearchModel search = null)
        {
            var listNhuanButs = Get(out total, search);
            return listNhuanButs    ;
        }

    }
}