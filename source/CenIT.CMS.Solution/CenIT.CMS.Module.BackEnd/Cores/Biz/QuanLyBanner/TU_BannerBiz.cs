using CenIT.CMS.Module.BackEnd.Cores.Models.QuanLyBanner;
using System.Collections.Generic;
using System.Linq;
using TSFramework.App.Models;
using TSFramework.App.Processors;

namespace CenIT.CMS.Module.BackEnd.Cores.Biz.QuanLyBanner
{
    public class TU_BannerBiz
    {
        private const string DATA_PROVIDER_NAME = "CenITProvider";
        private const string tu_Banner_Get = "tu_Banner_Get";
        private const string tu_Banner_GetByID = "tu_Banner_GetByID"; 
        private const string tu_Banner_Delete = "tu_Banner_Delete";
        private const string tu_Banner_Save = "tu_Banner_Save";
        private const string tu_Banner_GetByTagName = "tu_Banner_GetByTagName";
        private const string tu_Banner_GetAllTagName = "tu_Banner_GetAllTagName";

        private List<TU_BannerModel> Get(out int total, TU_BannerModel model, BaseSearchModel search)
        {
            search = search ?? new BaseSearchModel
            {
                Search = null,
                Order = "1",
                OrderDir = "ASC",
                StartIndex = 0,
                PageSize = -1
            };
            model = model ?? new TU_BannerModel();
            var list = AppProcessor.ProcedureProvider.ExecuteTypedList<TU_BannerModel>(tu_Banner_Get,
                DATA_PROVIDER_NAME,
                model.LanguageKey,
                search.Search,
                search.Order,
                search.OrderDir,
                search.StartIndex,
                search.PageSize
                );

            total = 0;
            if (list != null && list.Count > 0)
                total = int.Parse(list.First()?.TotalRow.ToString() ?? "0");
            return list;
        }

        public List<TU_BannerModel> GetList(out int total, TU_BannerModel model, BaseSearchModel search = null)
        {
            var list = Get(out total, model, search);
            return list;
        }

        public int Save(TU_BannerModel model)
        {
            var result = AppProcessor.ProcedureProvider.Execute(tu_Banner_Save
                , DATA_PROVIDER_NAME,
                model.Banner_ID,
                model.LanguageKey,
                model.URL_Image,
                model.Link_Banner,
                model.DescriptionBanner,
                model.Type_Banner,
                model.TagName,
                model.NumberOrder,
                model.NumberShow,
                model.Is_Show,
                model.UserName
                );

            return result.GetValueOrDefault(0);
        }
        private TU_BannerModel LoadDetail(int ID)
        {
            var data =
                AppProcessor.ProcedureProvider.ExecuteScalarObject<TU_BannerModel>(tu_Banner_GetByID, DATA_PROVIDER_NAME,
                    ID);
            return data;
        }

        public TU_BannerModel GetById(int ID)
        {
            var result = LoadDetail(ID);
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public bool Delete(TU_BannerModel model)
        {
            var result = AppProcessor.ProcedureProvider.Execute(tu_Banner_Delete, DATA_PROVIDER_NAME, model.Banner_ID);
            return result > 0;
        }

        /// <summary>
        /// Lấy toàn bộ nhóm banner
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        public List<TU_BannerGetAllTagModel> GetAllTag()
        {
            var dataTag = AppProcessor.ProcedureProvider.ExecuteTypedList<TU_BannerGetAllTagModel>(tu_Banner_GetAllTagName,
                DATA_PROVIDER_NAME);
            return dataTag;
        }

        /// <summary>
        /// Lấy toàn bộ danh sách banner theo nhóm banner
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        private List<TU_BannerModel> LoadByTagName(string TagName, string language)
        {
            var list = AppProcessor.ProcedureProvider.ExecuteTypedList<TU_BannerModel>(tu_Banner_GetByTagName,
                DATA_PROVIDER_NAME,
                TagName, language);
            return list;
        }

        /// <summary>
        /// Lấy toàn bộ danh sách banner theo nhóm banner
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        public List<TU_BannerModel> GetByTagName(string TagName, string language)
        {
            var list = LoadByTagName(TagName, language);
            return list;
        }
    }
}