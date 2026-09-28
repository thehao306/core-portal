using CenIT.CMS.Module.BackEnd.Cores.Models;
using System.Collections.Generic;
using System.Linq;
using CenIT.CMS.Module.BackEnd.Cores.Models.Gallery;
using TSFramework.App.Models;
using TSFramework.App.Processors;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanLyMedia;

namespace CenIT.CMS.Module.BackEnd.Cores.Biz
{
    public class Media_AlbumBiz
    {
        private const string DATA_PROVIDER_NAME = "CenITProvider";
        private const string Media_Album_Get = "Media_Album_Get";
        private const string Media_Album_GetByID = "Media_Album_GetByID";
        private const string Media_Album_Delete = "Media_Album_Delete";
        private const string Media_Album_Save = "Media_Album_Save";
        private const string Media_Album_ExportAll = "Media_Album_ExportAll";
        private const string pt_Album_GetAll = "pt_Album_GetAll";
        private const string pt_Album_AddView = "pt_Album_AddView";
        private const string pt_Album_GetByID = "pt_Album_GetByID";
        private const string ha_Album_UpdateView = "ha_Album_UpdateView";
        private const string ha_Album_GetAll = "ha_Album_GetAll";

        private List<Media_AlbumModel> Get(out int total, BaseSearchModel search)
        {
            search = search ?? new BaseSearchModel
            {
                Search = null,
                Order = "1",
                OrderDir = "ASC",
                StartIndex = 0,
                PageSize = -1
            };

            var list = AppProcessor.ProcedureProvider.ExecuteTypedList<Media_AlbumModel>(Media_Album_Get
                      , DATA_PROVIDER_NAME,
                search.Search,
                search.Order,
                search.OrderDir,
                search.StartIndex,
                search.PageSize);

            total = 0;
            if (list != null && list.Count > 0)
                total = int.Parse(list.First()?.TotalRow.ToString() ?? "0");
            return list;
        }

        public List<Media_AlbumModel> GetList(out int total, BaseSearchModel search = null)
        {
            var list = Get(out total, search);
            return list;
        }

        public int Save(Media_AlbumModel model)
        {

            var result = AppProcessor.ProcedureProvider.Execute(Media_Album_Save
                , DATA_PROVIDER_NAME,
                model.Album_ID,
                model.Album_Code,
                model.URL_Thumb,
                model.Album_Name,
                model.CreatedBy
                );

            return result.GetValueOrDefault(0);
        }

        private Media_AlbumModel LoadDetail(int Album_ID)
        {
            var dataAlbum =
                AppProcessor.ProcedureProvider.ExecuteScalarObject<Media_AlbumModel>(Media_Album_GetByID, DATA_PROVIDER_NAME,
                    Album_ID);
            return dataAlbum;
        }

        public Media_AlbumModel GetById(int Album_ID)
        {
            var result = LoadDetail(Album_ID);
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public int Delete(Media_AlbumModel model)
        {
            var result = AppProcessor.ProcedureProvider.Execute(Media_Album_Delete, DATA_PROVIDER_NAME, model.Album_ID);
            return result.GetValueOrDefault(0);
        }

        public List<Photo_AlbumModel> AlbumPhoto_GetAll()
        {
            var dataVideo =
                AppProcessor.ProcedureProvider.ExecuteTypedList<Photo_AlbumModel>(pt_Album_GetAll, DATA_PROVIDER_NAME
                );
            return dataVideo;
        }

        /// <summary>
        /// Tăng lượt view album photo
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public bool AddView(int id)
        {
            var result = AppProcessor.ProcedureProvider.Execute(pt_Album_AddView, DATA_PROVIDER_NAME,
                id);
            return result > 0;
        }

        public Photo_AlbumModel AlbumDetailGetById(int Album_ID)
        {
            var dataAlbum =
                AppProcessor.ProcedureProvider.ExecuteScalarObject<Photo_AlbumModel>(pt_Album_GetByID, DATA_PROVIDER_NAME,
                    Album_ID);
            return dataAlbum;
        }

        public int UpView(int id)
        {
            var dataAlbum =
                AppProcessor.ProcedureProvider.ExecuteScalarObject<Photo_AlbumModel>(ha_Album_UpdateView, DATA_PROVIDER_NAME,
                    id);
            return 1;
        }

        public List<QLMVideoGetAllAlbumModel> AlbumVideo_GetAll()
        {
            var dataVideo =
                AppProcessor.ProcedureProvider.ExecuteTypedList<QLMVideoGetAllAlbumModel>(ha_Album_GetAll, DATA_PROVIDER_NAME
                );
            return dataVideo;
        }

        public List<Media_AlbumExportModel> ExportAll()
        {
            var lst = AppProcessor.ProcedureProvider.ExecuteTypedList<Media_AlbumExportModel>(Media_Album_ExportAll, DATA_PROVIDER_NAME);
            return (lst ?? new List<Media_AlbumExportModel>());
        }

    }
}