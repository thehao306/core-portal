using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriVanBan;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using TSFramework.App.Models;
using TSFramework.App.Processors;

namespace CenIT.CMS.Module.BackEnd.Cores.Biz.QuanTriVanBan
{
    public class VbFileUploadBiz
    {
        private const string DATA_PROVIDER_NAME = "CenITProvider";
        private const string vb_FileUpload_Delete = "vb_FileUpload_Delete";
        private const string vb_FileUpload_DeleteByVBID = "vb_FileUpload_DeleteByVBID";
        private const string vb_FileUpload_GetByID = "vb_FileUpload_GetByID";
        private const string vb_FileUpload_GetByVBID = "vb_FileUpload_GetByVBID";
        private const string vb_FileUpload_Save = "vb_FileUpload_Save";
        private const string vb_FileUpload_SaveList = "vb_FileUpload_SaveList";
        private const string vb_FileUpload_ExportByVBID = "vb_FileUpload_ExportByVBID";

        private VbFileUploadModel LoadDetail(int id)
        {
            var obj = AppProcessor.ProcedureProvider.ExecuteScalarObject<VbFileUploadModel>(vb_FileUpload_GetByID, DATA_PROVIDER_NAME,
                            id);
            return obj;
        }

        public VbFileUploadModel GetById(int id)
        {
            var result = LoadDetail(id);
            return result;
        }

        public List<VbFileUploadModel> GetListByVBID(int VBID, out int total, BaseSearchModel search = null)
        {
            search = search ?? new BaseSearchModel
            {
                Search = null,
                Order = "1",
                OrderDir = "ASC",
                StartIndex = 0,
                PageSize = -1
            };
            var list = AppProcessor.ProcedureProvider.ExecuteTypedList<VbFileUploadModel>(vb_FileUpload_GetByVBID, DATA_PROVIDER_NAME,
                VBID,
                search.Search,
                search.Order,
                search.OrderDir,
                search.StartIndex,
                search.PageSize);
            total = 0;
            if (list != null && list.Count > 0)
                total = int.Parse(list.First()?.TotalRow.ToString() ?? "0");
            return list ?? new List<VbFileUploadModel>();
        }

        public List<VbFileUploadModel> GetByVBID(int VBID)
        {
            var search = new BaseSearchModel
            {
                Search = null,
                Order = "1",
                OrderDir = "ASC",
                StartIndex = 0,
                PageSize = -1
            };
            var list = AppProcessor.ProcedureProvider.ExecuteTypedList<VbFileUploadModel>(vb_FileUpload_GetByVBID, DATA_PROVIDER_NAME,
                VBID,
                search.Search,
                search.Order,
                search.OrderDir,
                search.StartIndex,
                search.PageSize);
            return list ?? new List<VbFileUploadModel>();
        }

        public int Save(VbFileUploadModel model)
        {
            var result = AppProcessor.ProcedureProvider.Execute(vb_FileUpload_Save, DATA_PROVIDER_NAME,
                            model.Ten,
                            model.NoiDung,
                            model.KieuFile,
                            model.VBID
                            );
            return result.GetValueOrDefault(0);
        }

        // lưu nhiều tập tin cùng lúc kiểu VB_FileUpload[Ten,NoiDung,KieuFile,VBID]
        public int SaveList(DataTable FileUpload_tb)
        {
            var result = AppProcessor.ProcedureProvider.Execute(vb_FileUpload_SaveList, DATA_PROVIDER_NAME,
                            FileUpload_tb);
            return result.GetValueOrDefault(0);
        }

        public bool Delete(VbFileUploadModel model)
        {
            var result = AppProcessor.ProcedureProvider.Execute(vb_FileUpload_Delete, DATA_PROVIDER_NAME,
                            model.FileID);
            return result > 0;
        }

        public bool DeleteByVBID(int VBID)
        {
            var result = AppProcessor.ProcedureProvider.Execute(vb_FileUpload_DeleteByVBID, DATA_PROVIDER_NAME,
                            VBID);
            return result > 0;
        }

        public List<VB_FileUploadsExportModel> ExportByVBID(string ListVBID) // ListVBID = "3,24,88"
        {
            var lst = AppProcessor.ProcedureProvider.ExecuteTypedList<VB_FileUploadsExportModel>(vb_FileUpload_ExportByVBID, DATA_PROVIDER_NAME,
                ListVBID);
            return (lst ?? new List<VB_FileUploadsExportModel>());
        }

    }
}