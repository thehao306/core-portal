using CenIT.CMS.Module.BackEnd.Cores.Models.QuanLyThongBao;
using OfficeOpenXml.FormulaParsing.Excel.Functions.DateTime;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Text;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using TSFramework.App.Models;
using TSFramework.App.Processors;

namespace CenIT.CMS.Module.BackEnd.Cores.Biz.QuanLyThongBao
{
    public class QLTBThongBaoBiz
    {
        private const string DATA_PROVIDER_NAME = "CenITProvider";
        private const string TB_ThongBao_Get = "TB_ThongBao_Get";
        private const string TB_ThongBao_GetById = "TB_ThongBao_GetById";
        private const string TB_ThongBao_Save = "TB_ThongBao_Save";
        private const string TB_ThongBao_Delete = "TB_ThongBao_Delete";
        private const string TB_ThongBao_GetAll = "TB_ThongBao_GetAll";
        private const string TB_ThongBao_GetByIDView = "TB_ThongBao_GetByIDView";
        
        /// <summary>
        /// Lấy toàn bộ danh sách thông báo theo giá trị lọc
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        private List<QLTBThongBaoModel> LoadList(out int total, BaseSearchModel search)
        {
            search = search ?? new BaseSearchModel
            {
                Search = null,
                Order = "1",
                OrderDir = "ASC",
                StartIndex = 0,
                PageSize = -1
            };

            var data = AppProcessor.ProcedureProvider.ExecuteTypedList<QLTBThongBaoModel>(TB_ThongBao_Get,
                DATA_PROVIDER_NAME,
                search.Search,
                search.Order,
                search.OrderDir,
                search.StartIndex,
                search.PageSize);

            total = 0;
            if (data != null && data.Count > 0)
                total = int.Parse(data.First()?.TotalRow.ToString() ?? "0");
            return data;
        }

        /// <summary>
        /// Lấy thông tin chi tiết thông báo theo id
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        private QLTBThongBaoModel LoadDetail(int id)
        {
            var data =
                AppProcessor.ProcedureProvider.ExecuteScalarObject<QLTBThongBaoModel>(TB_ThongBao_GetById, DATA_PROVIDER_NAME,
                    id);
            return data;
        }

        // Lấy toàn bộ danh sách thông báo
        public List<QLTBThongBaoModel> GetList(out int total, BaseSearchModel search = null)
        {
            var listTacGia = LoadList(out total, search);
            return listTacGia;
        }

        // Lấy thông tin chi tiết thông báo theo id
        public QLTBThongBaoModel GetById(int id)
        {
            var tacGia = LoadDetail(id);
            return tacGia;
        }
        // lấy tất cả thông báo 
        public List<QLTBThongBaoModel> GetAll()
        {
            var data = AppProcessor.ProcedureProvider.ExecuteTypedList<QLTBThongBaoModel>(TB_ThongBao_GetAll, DATA_PROVIDER_NAME);
            return data;
        }
        // Lấy thông báo theo ID và các tin liên quan 
        public List<QLTBThongBaoModel> GetByIDView(int id)
        {
            var data = AppProcessor.ProcedureProvider.ExecuteTypedList<QLTBThongBaoModel>(TB_ThongBao_GetByIDView, DATA_PROVIDER_NAME,id);
            return data;
        }
        /// <summary>
        /// Lưu thông tin thông báo
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        public int Save(QLTBThongBaoModel model, string Username)
        {
            var id = AppProcessor.ProcedureProvider.Execute(TB_ThongBao_Save,
                DATA_PROVIDER_NAME,
                model.ThongBaoId,
                model.TieuDe,
                model.TrichDan,
                model.NoiDung,
                model.KichHoat,
                Username
            );
            return id.GetValueOrDefault(0);
        }

        /// <summary>
        /// Xóa thông báo
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        public bool Delete(QLTBThongBaoModel model)
        {
            var result = AppProcessor.ProcedureProvider.Execute(TB_ThongBao_Delete, DATA_PROVIDER_NAME, model.ThongBaoId);
            return result == 1;
        }
    }
}