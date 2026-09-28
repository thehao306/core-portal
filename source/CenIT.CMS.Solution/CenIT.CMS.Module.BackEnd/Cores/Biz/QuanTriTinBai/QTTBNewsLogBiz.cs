using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;
using System.Collections.Generic;
using System.Linq;
using TSFramework.App.Models;
using TSFramework.App.Processors;

namespace CenIT.CMS.Module.BackEnd.Cores.Biz.QuanTriTinBai
{
    public class QTTBNewsLogBiz
    {
        private const string DATA_PROVIDER_NAME = "CenITProvider";
        private readonly string _News_News_Log_Save = "News_News_Log_Save";
        private readonly string _News_News_Log_Get = "News_News_Log_Get";

        /// <summary>
        /// Luu lich su
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public int Save(QTTBNewsLogModel model)
        {
            var logId = AppProcessor.ProcedureProvider.Execute(_News_News_Log_Save,
                DATA_PROVIDER_NAME,
                model.News_ID,
                model.ActionID,
                model.KetQuaID,
                model.IPThucHien,
                model.Username
            );
            return logId.GetValueOrDefault(0);
        }

        /// <summary>
        /// Lay ds bai viet theo newsId
        /// </summary>
        /// <param name="total"></param>
        /// <param name="search"></param>
        /// <param name="newsID"></param>
        /// <returns></returns>
        private List<QTTBNewsLogModel> Get(out int total, int newsID, BaseSearchModel search)
        {
            search = search ?? new BaseSearchModel
            {
                Search = null,
                Order = "1",
                OrderDir = "ASC",
                StartIndex = 0,
                PageSize = -1
            };

            var logs = AppProcessor.ProcedureProvider.ExecuteTypedList<QTTBNewsLogModel>(_News_News_Log_Get,
                DATA_PROVIDER_NAME,
                newsID,
                search.Search,
                search.Order,
                search.OrderDir,
                search.StartIndex,
                search.PageSize);

            total = 0;
            if (logs != null && logs.Count > 0)
                total = int.Parse(logs.First()?.TotalRow.ToString() ?? "0");
            return logs;
        }
        public List<QTTBNewsLogModel> GetList(out int total, int newsId, BaseSearchModel search = null)
        {
            var logs = Get(out total, newsId, search);
            return logs;
        }
    }
}