using CenIT.CMS.Module.BackEnd.Cores.Models.QuanLyThongBao;
using OfficeOpenXml.FormulaParsing.Excel.Functions.DateTime;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Text;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using TSFramework.App.Models;
using TSFramework.App.Processors;

namespace CenIT.CMS.Module.BackEnd.Cores.Biz.QuanLyThongBao
{
    public class QLTBThongBaoFileBiz
    {
        private const string DATA_PROVIDER_NAME = "CenITProvider";
        private const string TB_ThongBao_File_Get = "TB_ThongBao_File_GetByThongBaoId";
        private const string TB_ThongBao_File_GetById = "TB_ThongBao_File_GetByFileId";
        private const string TB_ThongBao_File_Save = "TB_ThongBao_File_Save";
        private const string TB_ThongBao_File_Delete = "TB_ThongBao_File_Delete";
        private const string TB_ThongBao_File_GetByThongBaoIDView = "TB_ThongBao_File_GetByThongBaoIDView";
        /// <summary>
        /// Lấy toàn bộ danh sách file thông báo theo giá trị lọc
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        private List<QLTBThongBaoFileModel> LoadList(int thongBaoId, out int total, BaseSearchModel search)
        {
            search = search ?? new BaseSearchModel
            {
                Search = null,
                Order = "1",
                OrderDir = "ASC",
                StartIndex = 0,
                PageSize = -1
            };

            var data = AppProcessor.ProcedureProvider.ExecuteTypedList<QLTBThongBaoFileModel>(TB_ThongBao_File_Get,
                DATA_PROVIDER_NAME,
                thongBaoId,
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
        /// Lấy thông tin chi tiết file thông báo theo id
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        private QLTBThongBaoFileModel LoadDetail(int id)
        {
            var data =
                AppProcessor.ProcedureProvider.ExecuteScalarObject<QLTBThongBaoFileModel>(TB_ThongBao_File_GetById, DATA_PROVIDER_NAME,
                    id);
            return data;
        }

        // Lấy toàn bộ danh sách file thông báo
        public List<QLTBThongBaoFileModel> GetList(int tbId, out int total, BaseSearchModel search = null)
        {
            var listTacGia = LoadList(tbId, out total, search);
            return listTacGia;
        }

        // Lấy thông tin chi tiết file thông báo theo id
        public QLTBThongBaoFileModel GetById(int id)
        {
            var tacGia = LoadDetail(id);
            return tacGia;
        }
        // Lấy danh sách file dinh kèm theo thông báo ID 
        public List<QLTBThongBaoFileModel> GetByIDThongBao (int id)
        {
            var data = AppProcessor.ProcedureProvider.ExecuteTypedList<QLTBThongBaoFileModel>(TB_ThongBao_File_GetByThongBaoIDView,
            DATA_PROVIDER_NAME,
            id);
            return data;
        }
        ///// <summary>
        ///// Lưu thông tin file thông báo
        ///// </summary>
        ///// <param name=""></param>
        ///// <returns></returns>
        //public int Save(QLTBThongBaoFileModel model, string Username)
        //{
        //    var id = AppProcessor.ProcedureProvider.Execute(TB_ThongBao_File_Save,
        //        DATA_PROVIDER_NAME,
        //        model.TenFile,
        //        model.NoiDung,
        //        model.KieuFile,
        //        model.ThongBaoId,
        //        Username
        //    );
        //    return id.GetValueOrDefault(0);
        //}

        // lưu nhiều tập tin cùng lúc kiểu VB_FileUpload[Ten,NoiDung,KieuFile,VBID]

        public int SaveList(DataTable FileUpload_tb)
        {
            var result = AppProcessor.ProcedureProvider.Execute(TB_ThongBao_File_Save, DATA_PROVIDER_NAME,
                            FileUpload_tb);
            return result.GetValueOrDefault(0);
        }

        /// <summary>
        /// Xóa file thông báo
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        public bool Delete(QLTBThongBaoFileModel model)
        {
            var result = AppProcessor.ProcedureProvider.Execute(TB_ThongBao_File_Delete, DATA_PROVIDER_NAME, model.FileId);
            return (result > 0) ? true : false;
        }
    }
}