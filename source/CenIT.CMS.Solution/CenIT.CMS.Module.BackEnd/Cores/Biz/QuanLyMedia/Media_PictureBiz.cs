using CenIT.CMS.Module.BackEnd.Cores.Models;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanLyMedia;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using TSFramework.App.Models;
using TSFramework.App.Processors;

namespace CenIT.CMS.Module.BackEnd.Cores.Biz
{
    public class Media_PictureBiz
    {
        private const string DATA_PROVIDER_NAME = "CenITProvider";
        private const string Media_Picture_Get = "Media_Picture_Get";
        private const string Media_Picture_GetByID = "Media_Picture_GetByID";
        private const string Media_Picture_Delete = "Media_Picture_Delete";
        private const string Media_Picture_Save = "Media_Picture_Save";
        private const string Media_Picture_SaveList = "Media_Picture_SaveList";
        private const string Media_Picture_GetExport = "Media_Picture_GetExport";
        private const string Media_Picture_ExportData = "Media_Picture_ExportData";
        private const string Media_Picture_ImportData = "Media_Picture_ImportData";
        private const string pt_Picture_AddView = "pt_Picture_AddView";

        private List<Media_PictureModel> Get(int Album_ID, out int total, BaseSearchModel search)
        {
            search = search ?? new BaseSearchModel
            {
                Search = null,
                Order = "1",
                OrderDir = "ASC",
                StartIndex = 0,
                PageSize = -1
            };

            var list = AppProcessor.ProcedureProvider.ExecuteTypedList<Media_PictureModel>(Media_Picture_Get
                      , DATA_PROVIDER_NAME
                      , Album_ID
                      , search.Search
                      , search.Order
                      , search.OrderDir
                      , search.StartIndex
                      , search.PageSize);

            total = 0;
            if (list != null && list.Count > 0)
                total = int.Parse(list.First()?.TotalRow.ToString() ?? "0");
            return list;
        }

        public List<Media_PictureModel> GetList(int Album_ID, out int total, BaseSearchModel search = null)
        {
            var list = Get(Album_ID, out total, search);
            return list;
        }

        private Media_PictureModel LoadDetail(int Picture_ID)
        {
            var dataPicture =
                AppProcessor.ProcedureProvider.ExecuteScalarObject<Media_PictureModel>(Media_Picture_GetByID, DATA_PROVIDER_NAME,
                    Picture_ID);
            return dataPicture;
        }

        public Media_PictureModel GetById(int Picture_ID)
        {
            var result = LoadDetail(Picture_ID);
            return result;
        }

        public int Update(Media_PictureModel model)
        {
            var result = AppProcessor.ProcedureProvider.Execute(Media_Picture_Save, DATA_PROVIDER_NAME,
                            model.Picture_ID,
                            model.Album_ID,
                            model.PathURL,
                            model.TitlePicture,
                            model.FileName,
                            model.UpdatedBy
                            );
            return result.GetValueOrDefault(0);
        }

        // lưu nhiều pic cùng lúc kiểu Media_Picture_Type[Album_ID, PathURL, FileName]
        public int SaveList(DataTable Picture_tb, string TitlePicture, string User)
        {
            var result = AppProcessor.ProcedureProvider.Execute(Media_Picture_SaveList, DATA_PROVIDER_NAME,
                            Picture_tb,
                            TitlePicture,
                            User);
            return result.GetValueOrDefault(0);
        }

        public bool Delete(Media_PictureModel model)
        {
            var result = AppProcessor.ProcedureProvider.Execute(Media_Picture_Delete, DATA_PROVIDER_NAME,
                            model.Picture_ID);
            return result > 0;
        }

        /// <summary>
        /// Tăng lượt view hình ảnh
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public bool AddView(int id)
        {
            var result = AppProcessor.ProcedureProvider.Execute(pt_Picture_AddView, DATA_PROVIDER_NAME,
                id);
            return result > 0;
        }

        #region Export - Import

        public List<Media_PictureModel> GetExport(out int total, BaseSearchModel baseSearch, ExportPictureSearchModel searchModel)
        {
            baseSearch = baseSearch ?? new BaseSearchModel
            {
                Search = null,
                Order = "1",
                OrderDir = "ASC",
                StartIndex = 0,
                PageSize = -1
            };

            var list = AppProcessor.ProcedureProvider.ExecuteTypedList<Media_PictureModel>(Media_Picture_GetExport, DATA_PROVIDER_NAME,
                baseSearch.Search,
                baseSearch.Order,
                baseSearch.OrderDir,
                baseSearch.StartIndex,
                baseSearch.PageSize,
                searchModel.DateStart,
                searchModel.DateEnd
            );

            total = 0;
            if (list != null && list.Count > 0)
                total = int.Parse(list.First()?.TotalRow.ToString() ?? "0");
            return list;
        }

        public List<Media_PictureExportModel> ExportData(ExportPictureSearchModel searchModel)
        {
            var list = AppProcessor.ProcedureProvider.ExecuteTypedList<Media_PictureExportModel>(Media_Picture_ExportData, DATA_PROVIDER_NAME,
                searchModel.DateStart,
                searchModel.DateEnd
            );
            return (list ?? new List<Media_PictureExportModel>());
        }

        public int ImportData(DataTable tbAlbum, DataTable tbPicture, string username)
        {
            var result = AppProcessor.ProcedureProvider.Execute(Media_Picture_ImportData, DATA_PROVIDER_NAME
                , tbAlbum
                , tbPicture
                , username
                );
            return result.GetValueOrDefault(0);
        }

        #endregion

    }
}