using System.Collections.Generic;
using System.Linq;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;
using TSFramework.App.Models;
using TSFramework.App.Processors;

namespace CenIT.CMS.Module.BackEnd.Cores.Biz.QuanTriTinBai
{
    public class QTTBTacGiaBiz
    {
        private const string DATA_PROVIDER_NAME = "CenITProvider";
        private readonly string _qttbTacGiaGet = "TB_News_Author_Get";
        private readonly string _qttbTacGiaGetByID = "TB_News_Author_GetByID";
        private readonly string _qttbTacGiaSave = "TB_News_Author_Save";
        private readonly string _qttbTacGiaDelete = "TB_News_Author_Delete";
        private readonly string _qttbTacGiaGetMoney = "TB_News_Author_GetCalMoney";
        private readonly string _TB_News_Author_IsNotLock = "TB_News_Author_IsNotLock";
        //private readonly string _qttbTacGiaExportAll = "TB_News_Author_ExportAll";

        /// <summary>
        /// Lấy toàn bộ danh sách tác giả theo giá trị lọc
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        private List<QTTBTacGiaModel> LoadList(out int total, BaseSearchModel search)
        {
            search = search ?? new BaseSearchModel
            {
                Search = null,
                Order = "1",
                OrderDir = "ASC",
                StartIndex = 0,
                PageSize = -1
            };

            var dataTacgia = AppProcessor.ProcedureProvider.ExecuteTypedList<QTTBTacGiaModel>(_qttbTacGiaGet,
                DATA_PROVIDER_NAME,
                search.Search,
                search.Order,
                search.OrderDir,
                search.StartIndex,
                search.PageSize);

            total = 0;
            if (dataTacgia != null && dataTacgia.Count > 0)
                total = int.Parse(dataTacgia.First()?.TotalRow.ToString() ?? "0");
            return dataTacgia;
        }

        /// <summary>
        /// Lấy thông tin chi tiết tác giả theo id
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>

        private QTTBTacGiaModel LoadDetail(int TacGia_ID)
        {
            var dataTacGia =
                AppProcessor.ProcedureProvider.ExecuteScalarObject<QTTBTacGiaModel>(_qttbTacGiaGetByID, DATA_PROVIDER_NAME,
                    TacGia_ID);
            return dataTacGia;
        }

        // Lấy toàn bộ danh sách tác giả
        public List<QTTBTacGiaModel> GetList(out int total, BaseSearchModel search = null)
        {
            var listTacGia = LoadList(out total, search);
            return listTacGia;
        }

        // Lấy thông tin chi tiết tác giả theo id
        public QTTBTacGiaModel GetById(int TacGia_ID)
        {
            var tacGia = LoadDetail(TacGia_ID);
            return tacGia;
        }

        /// <summary>
        /// Lưu thông tin tác giả
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        public int Save(QTTBTacGiaModel model)
        {
            var idTacGia = AppProcessor.ProcedureProvider.Execute(_qttbTacGiaSave,
                DATA_PROVIDER_NAME,
                model.TacGia_ID,
                model.ButDanh,
                model.TenTacGia,
                model.Email,
                model.Phone,
                model.GhiChu,
                model.IsLock,
                model.IsCalMoney
            );

            return idTacGia.GetValueOrDefault(0);
        }

        /// <summary>
        /// Xóa tác giả
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        public bool Delete(QTTBTacGiaModel model)
        {
            var result = AppProcessor.ProcedureProvider.Execute(_qttbTacGiaDelete, DATA_PROVIDER_NAME, model.TacGia_ID);
            return result == 1;
        }

        /// <summary>
        /// Lấy toàn bộ danh sách tác giả được tính tiền nhuận bút
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        public List<QTTBTacGiaModel> TacGiaGetMoney()
        {
            var dataTacGia = AppProcessor.ProcedureProvider.ExecuteTypedList<QTTBTacGiaModel>(_qttbTacGiaGetMoney,
                DATA_PROVIDER_NAME);
            return dataTacGia;
        }

        /// <summary>
        /// Get DS Tac gia IS NOT LOCK
        /// </summary>
        /// <returns></returns>
        public List<QTTBTacGiaModel> TacGiaIsNotLock()
        {
            var dataTacGia = AppProcessor.ProcedureProvider.ExecuteTypedList<QTTBTacGiaModel>(_TB_News_Author_IsNotLock,
                DATA_PROVIDER_NAME);
            return dataTacGia;
        }

        //public List<News_AuthorExportModel> ExportAll()
        //{
        //    var lst = AppProcessor.ProcedureProvider.ExecuteTypedList<News_AuthorExportModel>(_qttbTacGiaExportAll, DATA_PROVIDER_NAME);
        //    return (lst ?? new List<News_AuthorExportModel>());
        //}

    }
}