using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using CenIT.CMS.Module.BackEnd.Cores.Models.DiSanVanHoa;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;
using TSFramework.App.Models;
using TSFramework.App.Processors;

namespace CenIT.CMS.Module.BackEnd.Cores.Biz.DiSanVanHoa
{
    public class Cate_TinTaiChinhBiz
    {
        private const string DATA_PROVIDER_NAME = "CenITProvider";
        private readonly string _Cate_TinTaiChinh_Save = "Cate_TinTaiChinh_Save";
        private readonly string _Cate_TinTaiChinh_Get = "Cate_TinTaiChinh_Get";
        private readonly string _Cate_TinTaiChinh_Delete = "Cate_TinTaiChinh_Delete";
        private readonly string _Cate_TinTaiChinh_GetByID = "Cate_TinTaiChinh_GetByID";
        private readonly string _Cate_TinTaiChinh_GetArticleById = "Cate_TinTaiChinh_GetArticleById";
        
        /// <summary>
        /// Lấy toàn bộ danh sách theo giá trị lọc
        /// </summary>
        /// <returns>Danh sách Cate_TinTaiChinh</returns>
        public List<Cate_TinTaiChinhModel> LoadList(out int total, BaseSearchModel search, string culture, string LanguageKey = null)
        {
            search = search ?? new BaseSearchModel 
            { 
                Search = null, 
                Order = "0", 
                OrderDir = "ASC", 
                StartIndex = 0, 
                PageSize = -1
            };
            var data = AppProcessor.ProcedureProvider.ExecuteTypedList<Cate_TinTaiChinhModel>(_Cate_TinTaiChinh_Get,
                DATA_PROVIDER_NAME, search.Search, search.Order, search.OrderDir, search.StartIndex, search.PageSize, culture, LanguageKey);
            total = 0;
            if (data != null && data.Count > 0)
                total = data.First()?.TotalRow ?? 0;
            return data ?? new List<Cate_TinTaiChinhModel>();
        }

        /// <summary>
        /// Lấy toàn bộ danh sách Cate_TinTaiChinh
        /// </summary>
        /// <returns>Danh sách Cate_TinTaiChinh</returns>
        public List<Cate_TinTaiChinhModel> GetAll(string culture)
        {
            int total;
            var list = LoadList(out total, null, culture);
            return list;
        }

        /// <summary>
        /// Lấy danh sách Cate_TinTaiChinh theo ID
        /// </summary>
        /// <returns>Danh sách Cate_TinTaiChinh</returns>
        public Cate_TinTaiChinhModel LoadDetail(int ID)
        {
            var data = AppProcessor.ProcedureProvider.ExecuteScalarObject<Cate_TinTaiChinhModel>(_Cate_TinTaiChinh_GetByID, DATA_PROVIDER_NAME, ID);
            return data;
        }

        /// <summary>
        /// Lấy Tin tai chinh theo ID ra model Article
        /// </summary>
        /// <returns>Danh sách Cate_TinTaiChinh</returns>
        public ArticleModel GetViewById(int ID, string culture = "vi-VN")
        {
            var data = AppProcessor.ProcedureProvider.ExecuteScalarObject<ArticleModel>(_Cate_TinTaiChinh_GetArticleById, DATA_PROVIDER_NAME, ID, culture);
            return data;
        }

        /// <summary>
        /// Xóa danh sách Cate_TinTaiChinh theo ID
        /// </summary>
        /// <returns> Kết quả thực hiện</returns>
        public int Delete(Cate_TinTaiChinhModel model, string username)
        {
            var result = AppProcessor.ProcedureProvider.Execute(_Cate_TinTaiChinh_Delete, DATA_PROVIDER_NAME, model.TinTaiChinh_ID, username);
            return result.GetValueOrDefault(0);
        }

        /// <summary>
        /// Cập nhật danh sách Cate_TinTaiChinh theo dữ liệu đầu vào
        /// </summary>
        /// <returns> Kết quả thực hiện</returns>
        public int Save(Cate_TinTaiChinhModel model, string username)
        {
            var result = AppProcessor.ProcedureProvider.Execute(_Cate_TinTaiChinh_Save, DATA_PROVIDER_NAME
               , model.TinTaiChinh_ID
               , model.TieuDe
               , model.TrichDan
               , model.Content
               , model.TuKhoa
               , model.LoaiTaiChinh_ID
               , model.LanguageKey
               , model.FileOrLink
               , model.UrlFileOrLink
               , model.HideFileOrLink
               , model.NgayCongKhai
               , username);
            return result.GetValueOrDefault(0);
        }
    }
}
