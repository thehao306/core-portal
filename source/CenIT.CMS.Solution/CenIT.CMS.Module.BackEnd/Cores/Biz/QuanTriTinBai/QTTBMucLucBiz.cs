using System.Collections.Generic;
using System.Linq;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;
using TSFramework.App.Models;
using TSFramework.App.Processors;

namespace CenIT.CMS.Module.BackEnd.Cores.Biz.QuanTriTinBai
{
    public class QTTBMucLucBiz
    {
        private const string DATA_PROVIDER_NAME = "CenITProvider";
        private readonly string _qttbMucLucGet = "News_News_MucLuc_Get";
        private readonly string _qttbMucLucGetByID = "News_News_MucLuc_GetDetail";
        private readonly string _qttbMucLucSave = "News_News_MucLuc_Save";
        private readonly string _qttbMucLucDelete = "News_News_MucLuc_Delete";
        private readonly string _qttbMucLucGetView = "News_News_MucLuc_GetView";
        private readonly string _qttbMucLucExportByNewsID = "News_News_MucLuc_ExportByNewsID";
        private readonly string _qttbMucLucExportByUniqueKey = "News_News_MucLuc_ExportByUniqueKey";

        /// <summary>
        /// Lấy toàn bộ danh sách mục lục theo UniqueKey và giá trị lọc
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        private List<QTTBMucLucModel> LoadList(out int total, BaseSearchModel search, string UniqueKey)
        {
            search = search ?? new BaseSearchModel
            {
                Search = null,
                Order = "1",
                OrderDir = "ASC",
                StartIndex = 0,
                PageSize = -1
            };

            var dataMucluc = AppProcessor.ProcedureProvider.ExecuteTypedList<QTTBMucLucModel>(_qttbMucLucGet,
                DATA_PROVIDER_NAME,
                search.Search,
                search.Order,
                search.OrderDir,
                search.StartIndex,
                search.PageSize,
                UniqueKey);

            total = 0;
            if (dataMucluc != null && dataMucluc.Count > 0)
                total = int.Parse(dataMucluc.First()?.TotalRow.ToString() ?? "0");
            return dataMucluc;
        }

        /// <summary>
        /// Lấy thông tin chi tiết mục lục theo id
        /// </summary>
        /// <param name="MucLuc_ID">Mục lục ID</param>
        /// <returns></returns>

        private QTTBMucLucModel LoadDetail(long muclucId)
        {
            var dataMucluc =
                AppProcessor.ProcedureProvider.ExecuteScalarObject<QTTBMucLucModel>(_qttbMucLucGetByID, DATA_PROVIDER_NAME,
                    muclucId);
            return dataMucluc;
        }

        // Lấy toàn bộ danh sách mục lục
        public List<QTTBMucLucModel> GetList(out int total, string UniqueKey, BaseSearchModel search = null)
        {
            var listMucluc = LoadList(out total, search, UniqueKey);
            return listMucluc;
        }

        // Lấy thông tin chi tiết mục lục theo id
        public QTTBMucLucModel GetById(long muclucId)
        {
            var mucluc = LoadDetail(muclucId);
            return mucluc;
        }

        /// <summary>
        /// Lấy toàn bộ danh sách mục lục để làm mục lục cha
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        public List<QTTBMucLucChaModel> GetAllMucLuc(string UniqueKey)
        {
            var dataMucluc = AppProcessor.ProcedureProvider.ExecuteTypedList<QTTBMucLucChaModel>(_qttbMucLucGetView,
                DATA_PROVIDER_NAME,
                UniqueKey);
            return dataMucluc;
        }

        /// <summary>
        /// Lưu thông tin mục lục
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        public int Save(QTTBMucLucModel model)
        {
            var idMucluc = AppProcessor.ProcedureProvider.Execute(_qttbMucLucSave,
                DATA_PROVIDER_NAME,
                model.UniqueKey,
                model.MaMucLuc,
                model.TenMucLuc,
                model.MucLuc_Cha_ID
            );
            return idMucluc.GetValueOrDefault(0);
        }

        /// <summary>
        /// Xóa mục lục
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        public bool Delete(QTTBMucLucModel model)
        {
            var result = AppProcessor.ProcedureProvider.Execute(_qttbMucLucDelete, DATA_PROVIDER_NAME, model.UniqueKey);
            return result > 0;
        }

        #region Editor muc luc
        /// <summary>
        /// Lay menu muc luc
        /// </summary>
        /// <param name="uniqueKey"></param>
        /// <returns></returns>
        public List<QTTBMucLucModel> GetMenuMucLucByUniqueKey(string uniqueKey)
        {
            var dataMucluc = AppProcessor.ProcedureProvider.ExecuteTypedList<QTTBMucLucModel>(_qttbMucLucGetView,
                DATA_PROVIDER_NAME,
                uniqueKey);
            return dataMucluc;
        }
        #endregion

        public List<News_MucLucExportModel> ExportByNewsID(string ListNewsID) // ListNewsID = "8,10,12678"
        {
            var lst = AppProcessor.ProcedureProvider.ExecuteTypedList<News_MucLucExportModel>(_qttbMucLucExportByNewsID, DATA_PROVIDER_NAME,
                    ListNewsID);
            return (lst ?? new List<News_MucLucExportModel>());
        }

        public List<News_MucLucExportModel> ExportByNewsUniqueKey(string ListKey)
        {
            var lst = AppProcessor.ProcedureProvider.ExecuteTypedList<News_MucLucExportModel>(
                    _qttbMucLucExportByUniqueKey,
                    DATA_PROVIDER_NAME,
                    ListKey);
            return (lst ?? new List<News_MucLucExportModel>());
        }
    }
}