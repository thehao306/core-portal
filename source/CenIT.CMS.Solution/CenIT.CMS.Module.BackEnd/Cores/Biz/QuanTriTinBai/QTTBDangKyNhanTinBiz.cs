/*
using System.Collections.Generic;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;
using TSFramework.App.Processors;

namespace CenIT.CMS.Module.BackEnd.Cores.Biz.QuanTriTinBai
{
    public class QTTBDangKyNhanTinBiz
    {
        private const string DATA_PROVIDER_NAME = "CenITProvider";
        private readonly string _news_Register_Save = "News_Register_Save";
        private readonly string _news_Register_Delete = "News_Register_Delete";
        private readonly string _news_Register_GetAllByEmail = "News_Register_GetAllByEmail";
        private readonly string _news_Register_GetEmail = "News_Register_GetEmail";
        private readonly string _jobs_News_SendRegisterEmail_Save = "Jobs_News_SendRegisterEmail_Save";

        /// <summary>
        /// Đăng ký nhận tin bài
        /// </summary>
        /// <param name="email"></param>
        /// <returns></returns>
        public int? Save(string email)
        {
            var result = AppProcessor.ProcedureProvider.Execute(_news_Register_Save
                , DATA_PROVIDER_NAME
                , email);
            return result;
        }

        /// <summary>
        /// Hủy đăng ký nhận tin bài
        /// </summary>
        /// <param name="email"></param>
        /// <returns></returns>
        public int? Delete(string email)
        {
            var result = AppProcessor.ProcedureProvider.Execute(_news_Register_Delete
                , DATA_PROVIDER_NAME
                , email);
            return result;
        }

        /// lấy ds email đã đăng ký nhận tin
        public List<EmailRegisterModel> EmailRegister_GetAll()
        {
            var lst = AppProcessor.ProcedureProvider.ExecuteTypedList<EmailRegisterModel>(_news_Register_GetEmail
                , DATA_PROVIDER_NAME);
            return lst;
        }

        /// lấy ds tin bài sẽ gửi đi (trong job tự động)
        public List<QTTBDangKyNhanTinModel> GetNews_SendEmailRegister()
        {
            var lst = AppProcessor.ProcedureProvider.ExecuteTypedList<QTTBDangKyNhanTinModel>(_news_Register_GetAllByEmail
                , DATA_PROVIDER_NAME);
            return lst;
        }

        public int Save(DangKyNhanTinJobLogModel model)
        {
            var result = AppProcessor.ProcedureProvider.Execute(_jobs_News_SendRegisterEmail_Save
                , DATA_PROVIDER_NAME
                , model.Email
                , model.Time
                , model.count
                , model.ListIDNews
            );
            return result.GetValueOrDefault(0);
        }
    }
}
*/