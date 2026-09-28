using System.Collections.Generic;
using System.Linq;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanLyMedia;
using TSFramework.App.Models;
using TSFramework.App.Processors;
using CenIT.CMS.Module.BackEnd.Cores.Models;
using System.Data;

namespace CenIT.CMS.Module.BackEnd.Cores.Biz.QuanLyMedia
{
    public class QlMVideoBiz
    {
        private const string DATA_PROVIDER_NAME = "CenITProvider";
        private const string MEDIA_VIDEO_GET = "Media_Video_Get";
        private const string MEDIA_VIDEO_SAVE = "Media_Video_Save";
        private const string MEDIA_VIDEO_GET_BY_ID = "Media_Video_GetByID";
        private const string MEDIA_VIDEO_DELETE = "Media_Video_Delete";
        private const string HA_ALBUM_GET_ALL = "ha_Album_GetAll";
        private const string MEDIA_VIDEO_GET_BY_ALBUM_ID = "Media_Video_GetByAlbumID";
        private const string HA_VIDEO_UPDATE_VIEW = "ha_Video_UpdateView";
        private const string MEDIA_VIDEO_GET_ALL_ALBUM = "Media_Video_GetAllAlbum";
        private const string MEDIA_VIDEO_GET_BY_ALBUM = "Media_Video_GetByAlbum";
        private const string Media_Video_GetExport = "Media_Video_GetExport";
        private const string Media_Video_ExportData = "Media_Video_ExportData";
        private const string Media_Video_ImportData = "Media_Video_ImportData";

        public List<QLMVideoModel> Get(out int total, BaseSearchModel search, int albumID)
        {
            search = search ?? new BaseSearchModel
            {
                Search = null,
                Order = "1",
                OrderDir = "ASC",
                StartIndex = 0,
                PageSize = -1
            };

            var listVideos = AppProcessor.ProcedureProvider.ExecuteTypedList<QLMVideoModel>(MEDIA_VIDEO_GET,
                DATA_PROVIDER_NAME,
                albumID,
                search.Search,
                search.Order,
                search.OrderDir,
                search.StartIndex,
                search.PageSize);

            total = 0;
            if (listVideos != null && listVideos.Count > 0)
                total = int.Parse(listVideos.First()?.TotalRow.ToString() ?? "0");
            return listVideos;
        }

        public int Save(QLMVideoModel model, string user)
        {
            var result = AppProcessor.ProcedureProvider.Execute(MEDIA_VIDEO_SAVE
                , DATA_PROVIDER_NAME,
                model.Video_ID,
                model.Album_ID,
                model.PathURL,
                model.FileName,
                user,
                model.TitleVideo,
                model.ThumbVideo,
                model.IsSaveLocal
                );

            return result.GetValueOrDefault(0);
        }

        public QLMVideoModel GetById(int videoId)
        {
            var dataVideo =
                AppProcessor.ProcedureProvider.ExecuteScalarObject<QLMVideoModel>(MEDIA_VIDEO_GET_BY_ID, DATA_PROVIDER_NAME,
                    videoId);
            return dataVideo;
        }

        public bool Delete(QLMVideoModel model)
        {
            var result = AppProcessor.ProcedureProvider.Execute(MEDIA_VIDEO_DELETE, DATA_PROVIDER_NAME, model.Video_ID);
            return result > 0;
        }

        public List<Media_AlbumModel> GetAllAlbum()
        {
            var dataVideo =
                AppProcessor.ProcedureProvider.ExecuteTypedList<Media_AlbumModel>(HA_ALBUM_GET_ALL, DATA_PROVIDER_NAME
                    );
            return dataVideo;
        }

        public List<QLMVideoModel> GetByAlbumID(int id)
        {
            var dataVideo =
                          AppProcessor.ProcedureProvider.ExecuteTypedList<QLMVideoModel>(MEDIA_VIDEO_GET_BY_ALBUM_ID, DATA_PROVIDER_NAME,
                          id);
            return dataVideo;
        }

        public int UpViewVideo(int id)
        {
            var result = AppProcessor.ProcedureProvider.Execute(HA_VIDEO_UPDATE_VIEW, DATA_PROVIDER_NAME, id);
            return 1;
        }

        /// <summary>
        /// Lấy tất cả danh sách album theo media video
        /// </summary>
        /// <returns></returns>
        public List<QLMVideoGetAllAlbumModel> GetAlbumByID()
        {
            var dataAlbum = AppProcessor.ProcedureProvider.ExecuteTypedList<QLMVideoGetAllAlbumModel>(MEDIA_VIDEO_GET_ALL_ALBUM,
                DATA_PROVIDER_NAME);
            return dataAlbum;
        }

        /// <summary>
        /// Lấy tất cả danh sách video dựa vào album_id
        /// </summary>
        /// <param name="albumID"></param>
        /// /// <param name="displayNumber">Số lượng video hiển thị</param>
        /// <returns></returns>
        private List<QLMVideoByAlbumModel> LoadVideoByAlbum(int albumID, int displayNumber)
        {
            var list = AppProcessor.ProcedureProvider.ExecuteTypedList<QLMVideoByAlbumModel>(MEDIA_VIDEO_GET_BY_ALBUM,
                DATA_PROVIDER_NAME,
                albumID,
                displayNumber);
            return list;
        }

        /// <summary>
        /// Lấy tất cả danh sách video dựa vào album_id
        /// </summary>
        /// <param name="albumID"></param>
        /// /// <param name="displayNumber">Số lượng video hiển thị</param>
        /// <returns></returns>
        public List<QLMVideoByAlbumModel> GetVideoByAlbum(int albumID, int displayNumber)
        {
            var list = LoadVideoByAlbum(albumID, displayNumber);
            return list;
        }

        #region Export - Import

        public List<QLMVideoByAlbumModel> GetExport(out int total, BaseSearchModel baseSearch, ExportVideoSearchModel searchModel)
        {
            baseSearch = baseSearch ?? new BaseSearchModel
            {
                Search = null,
                Order = "1",
                OrderDir = "ASC",
                StartIndex = 0,
                PageSize = -1
            };

            var list = AppProcessor.ProcedureProvider.ExecuteTypedList<QLMVideoByAlbumModel>(Media_Video_GetExport, DATA_PROVIDER_NAME,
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

        public List<Media_VideoExportModel> ExportData(ExportVideoSearchModel searchModel)
        {
            var list = AppProcessor.ProcedureProvider.ExecuteTypedList<Media_VideoExportModel>(Media_Video_ExportData, DATA_PROVIDER_NAME,
                searchModel.DateStart,
                searchModel.DateEnd
            );
            return (list ?? new List<Media_VideoExportModel>());
        }

        public int ImportData(DataTable tbAlbum, DataTable tbVideo, string username)
        {
            var result = AppProcessor.ProcedureProvider.Execute(Media_Video_ImportData, DATA_PROVIDER_NAME
                , tbAlbum
                , tbVideo
                , username
                );
            return result.GetValueOrDefault(0);
        }


        #endregion

    }
}