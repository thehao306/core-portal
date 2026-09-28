using CenIT.CMS.Module.BackEnd.Cores.Models;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using TSFramework.App.Models;
using TSFramework.App.Processors;

namespace CenIT.CMS.Module.BackEnd.Cores.Biz
{
    public class LCT_LichBiz
    {
        private const string DATA_PROVIDER_NAME = "CenITProvider";

        public List<LCT_Lich> GetSearch(out int total, BaseSearchModel search)
        {
            search = search ?? new BaseSearchModel
            {
                Search = null,
                Order = "1",
                OrderDir = "ASC",
                StartIndex = 0,
                PageSize = -1
            };
            var list = AppProcessor.ProcedureProvider.ExecuteTypedList<LCT_Lich>("LCT_Lich_GetSearch", DATA_PROVIDER_NAME,
                        search.Search,
                        search.Order,
                        search.OrderDir,
                        search.StartIndex,
                        search.PageSize
            );
            total = 0;
            if (list != null && list.Count > 0) total = list.FirstOrDefault().TotalRow.Value;
            return list;
        }

        public List<LCT_Lich> GetList(int Nam, bool ChinhThuc = true)
        {
            var list = AppProcessor.ProcedureProvider.ExecuteTypedList<LCT_Lich>("LCT_Lich_GetList", DATA_PROVIDER_NAME,
                        Nam,
                        ChinhThuc
            );
            return list;
        }

        public LCT_Lich GetById(int Id)
        {
            var obj = AppProcessor.ProcedureProvider.ExecuteScalarObject<LCT_Lich>("LCT_Lich_GetById", DATA_PROVIDER_NAME,
                        Id);
            return obj;
        }

        public LCT_Lich GetByTuan(int Tuan, int Nam, bool? ChinhThuc = true)
        {
            var obj = AppProcessor.ProcedureProvider.ExecuteScalarObject<LCT_Lich>("LCT_Lich_GetByTuan", DATA_PROVIDER_NAME,
                        Tuan,
                        Nam,
                        ChinhThuc);
            return obj;
        }

        public int Save(LCT_Lich model)
        {
            var result = AppProcessor.ProcedureProvider.Execute("LCT_Lich_Save", DATA_PROVIDER_NAME,
                            model.LichId,
                            model.LanhDaoId,
                            model.Nam,
                            model.Tuan,
                            model.ChinhThuc,
                            model.PathFile,
                            model.TenFile,
                            model.KieuFile,
                            model.NgayCapNhat,
                            model.UpdatedBy
                            );
            return result.GetValueOrDefault(0);
        }

        public int Delete(LCT_Lich model)
        {
            var result = AppProcessor.ProcedureProvider.Execute("LCT_Lich_Delete", DATA_PROVIDER_NAME,
                            model.LichId
                            );
            return result.GetValueOrDefault(0);
        }

    }
}