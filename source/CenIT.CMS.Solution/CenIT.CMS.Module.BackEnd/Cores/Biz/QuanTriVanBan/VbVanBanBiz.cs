using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriVanBan;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriVanBan.ModelView;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using TSFramework.App.Models;
using TSFramework.App.Processors;

namespace CenIT.CMS.Module.BackEnd.Cores.Biz.QuanTriVanBan
{
    public class VbVanBanBiz
    {
        private const string DATA_PROVIDER_NAME = "CenITProvider";
        private const string vb_VanBan_Get = "vb_VanBan_Get";
        private const string vb_VanBan_GetAllNamPhatHanh = "vb_VanBan_GetAllNamPhatHanh";
        private const string vb_VanBan_GetByID = "vb_VanBan_GetByID";
        private const string vb_VanBan_Delete = "vb_VanBan_Delete";
        private const string vb_VanBan_Save = "vb_VanBan_Save";
        private const string vb_VanBanMoi_GetAll = "vb_VanBanMoi_GetAll";
        private const string vb_VanBans_AddDownload = "vb_VanBans_AddDownload";
        private const string vb_VanBans_AddView = "vb_VanBans_AddView";
        private const string vb_VanBan_GetExport = "vb_VanBan_GetExport";
        private const string vb_VanBan_ExportData = "vb_VanBan_ExportData";
        private const string vb_VanBan_ImportData = "vb_VanBan_ImportData";

        private List<VbVanBanModel> Get(out int total, BaseSearchModel search, VanBanSearchModel vanBanSearchModel, string culture = "vi-VN")
        {
            search = search ?? new BaseSearchModel
            {
                Search = null,
                Order = "1",
                OrderDir = "ASC",
                StartIndex = 0,
                PageSize = -1
            };

            var list = AppProcessor.ProcedureProvider.ExecuteTypedList<VbVanBanModel>(vb_VanBan_Get
                , DATA_PROVIDER_NAME,
                search.Search,
                search.Order,
                search.OrderDir,
                search.StartIndex,
                search.PageSize,
                vanBanSearchModel.Nam,
                vanBanSearchModel.LoaiVanBanID,
                vanBanSearchModel.NoiBanHanhID,
                vanBanSearchModel.LinhVucID,
                vanBanSearchModel.LanguageKey,
                culture,
                vanBanSearchModel.ChuyenMucID
            );

            total = 0;
            if (list != null && list.Count > 0)
                total = int.Parse(list.First()?.TotalRow.ToString() ?? "0");
            return list;
        }

        public List<VbVanBanModel> GetList(out int total, BaseSearchModel search = null, VanBanSearchModel vanBanSearchModel = null, string culture = "vi-VN")
        {
            var list = Get(out total, search, vanBanSearchModel,culture);
            return list;
        }

        public VbVanBanModel GetById(int VBID)
        {
            var result = LoadDetail(VBID);
            return result;
        }

        private VbVanBanModel LoadDetail(int VBID)
        {
            var obj = AppProcessor.ProcedureProvider.ExecuteScalarObject<VbVanBanModel>(vb_VanBan_GetByID, DATA_PROVIDER_NAME,
                            VBID);
            return obj;
        }

        public int Save(VbVanBanModel model, DataTable vbLinhvucs)
        {
            var result = AppProcessor.ProcedureProvider.Execute(vb_VanBan_Save, DATA_PROVIDER_NAME,
                            model.VBID,
                            model.TieuDe,
                            model.TuKhoa,
                            model.TomTat,
                            model.NoiDung,
                            model.SoKyHieu,
                            model.LoaiVanBanID,
                            model.NoiBanHanh,
                            model.NgayPhatHanh,
                            model.NgayHetHieuLuc,
                            model.NguoiCapNhat,
                            vbLinhvucs,
                            model.LanguageKey,
                            model.ChuyenMucID
                            );
            return result.GetValueOrDefault(0);
        }

        public bool Delete(VbVanBanModel model)
        {
            var result = AppProcessor.ProcedureProvider.Execute(vb_VanBan_Delete, DATA_PROVIDER_NAME,
                            model.VBID);
            return result > 0;
        }

        // ds năm phát hành
        public List<VbNamPhatHanhModel> GetAllNamPhatHanh()
        {
            var list = AppProcessor.ProcedureProvider.ExecuteTypedList<VbNamPhatHanhModel>(vb_VanBan_GetAllNamPhatHanh
                , DATA_PROVIDER_NAME
            );
            return list;
        }

        /// <summary>
        /// Lấy 5 văn bản mới nhất
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        private List<VbVanBanMoiModel> Load5News(string culture = "vi-vn")
        {
            var list = AppProcessor.ProcedureProvider.ExecuteTypedList<VbVanBanMoiModel>(vb_VanBanMoi_GetAll, 
                DATA_PROVIDER_NAME, culture);
            return list;
        }

        /// <summary>
        /// Lấy 5 văn bản mới nhất
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        public List<VbVanBanMoiModel> Get5News(string culture = "vi-vn")
        {
            var list = Load5News(culture);
            return list;
        }

        /// <summary>
        /// Tăng lượt download
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public bool AddDownload(int id)
        {
            var result = AppProcessor.ProcedureProvider.Execute(vb_VanBans_AddDownload, DATA_PROVIDER_NAME,
                id);
            return result > 0;
        }

        /// <summary>
        /// Tăng lượt view
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public bool AddView(int id)
        {
            var result = AppProcessor.ProcedureProvider.Execute(vb_VanBans_AddView, DATA_PROVIDER_NAME,
                id);
            return result > 0;
        }


        #region Export - Import

        public List<VbVanBanModel> GetExport(out int total, BaseSearchModel search, VanBanSearchModel vanBanSearchModel)
        {
            search = search ?? new BaseSearchModel
            {
                Search = null,
                Order = "1",
                OrderDir = "ASC",
                StartIndex = 0,
                PageSize = -1
            };

            var list = AppProcessor.ProcedureProvider.ExecuteTypedList<VbVanBanModel>(vb_VanBan_GetExport
                , DATA_PROVIDER_NAME,
                search.Search,
                search.Order,
                search.OrderDir,
                search.StartIndex,
                search.PageSize,
                vanBanSearchModel.DateStart,
                vanBanSearchModel.DateEnd
            );

            total = 0;
            if (list != null && list.Count > 0)
                total = int.Parse(list.First()?.TotalRow.ToString() ?? "0");
            return list;
        }

        public List<VB_VanBansExportModel> ExportData(VanBanSearchModel vanBanSearchModel)
        {
            var lst = AppProcessor.ProcedureProvider.ExecuteTypedList<VB_VanBansExportModel>(vb_VanBan_ExportData, DATA_PROVIDER_NAME,
                vanBanSearchModel.DateStart,
                vanBanSearchModel.DateEnd
            );
            return (lst ?? new List<VB_VanBansExportModel>());
        }

        public int ImportData(DataTable tbLoaiVanBan, DataTable tbNoiBanHanh, DataTable tbLinhVuc, DataTable tbVanBan, DataTable tbVanBan_LinhVuc, DataTable tbVanBan_FileUpload, string username)
        {
            var result = AppProcessor.ProcedureProvider.Execute(vb_VanBan_ImportData, DATA_PROVIDER_NAME,
                            tbLoaiVanBan, 
                            tbNoiBanHanh, 
                            tbLinhVuc, 
                            tbVanBan, 
                            tbVanBan_LinhVuc, 
                            tbVanBan_FileUpload,
                            username
                            );
            return result.GetValueOrDefault(0);
        }


        #endregion

    }
}