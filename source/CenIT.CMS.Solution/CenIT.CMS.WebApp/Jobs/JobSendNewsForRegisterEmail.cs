using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Hosting;
using CenIT.TinhUy.Module.BackEnd.Cores.Biz.QuanTriTinBai;
using CenIT.TinhUy.Module.BackEnd.Cores.Caches.Sys;
using CenIT.TinhUy.Module.BackEnd.Cores.Models.QuanTriTinBai;
using Quartz;
using TSFramework.App.Processors;
using TSFramework.Core.Members.Mail;
using TSFramework.Core.Providers;
using TSFramework.Core.Utils;
using CenIT.TinhUy.Module.BackEnd.Cores.Apps;

namespace CenIT.TinhUy.WebApp.Jobs
{
    public class JobSendNewsForRegisterEmail : IJob
    {

        private readonly QTTBDangKyNhanTinBiz _qttbDangKyNhanTinBiz;
        private readonly SysConfigCache _configsCache;
        public JobSendNewsForRegisterEmail()
        {
            _qttbDangKyNhanTinBiz = new QTTBDangKyNhanTinBiz();
            _configsCache = new SysConfigCache();
        }

        public void Execute(IJobExecutionContext context)
        {
            //Thực hiện cv

            try
            {
                var listNews = _qttbDangKyNhanTinBiz.GetNews_SendEmailRegister();
                var host = _configsCache.GetViaKey("hostname").ConfigValue;
                if (listNews.Count != 0)
                {
                    var listEmail = _qttbDangKyNhanTinBiz.EmailRegister_GetAll();
                    DangKyNhanTinJobLogModel log = new DangKyNhanTinJobLogModel();
                    //var list = new List<string>();
                    List<NewsLinkModel> list = new List<NewsLinkModel>();
                    string link = null;
                    //string hostName = System.Net.Dns.GetHostName();
                    foreach (var item in listEmail)
                    {
                        List<QTTBDangKyNhanTinModel> News = new List<QTTBDangKyNhanTinModel>();
                        // lấy danh sách tin bài có tồn tại email
                        var listids = "";
                        foreach (var e in listNews)
                        {
                            if (e.EmailList.Contains(item.Email))
                            {
                                NewsLinkModel news = new NewsLinkModel();
                                e.Link = host + "/tin-bai/" + e.CatID + "/" +
                                               EString.ConvertToUnSign(e.Headline.Replace(" ", "-")) + "-" + e.ID;
                                news.Headline = e.Headline;
                                news.linkNew = e.Link;
                                list.Add(news);
                                listids += "," + e.ID;
                            }
                           
                        }
                        // gửi mail
                        if (list.Count != 0)
                        {
                            // tạo model email
                            var model = new NewsSendforRegisterModel
                            {
                                HostUrl = host,
                                SupportEmail = _configsCache.GetViaKey("Email_Support")?.ConfigValue,
                                EmailRegister = item.Email,
                                ListNews = list
                            };

                            //// Truyền model vào template
                            var mailBodyHtml = RenderTemplateHtmlProvider.RenderPartialToHtml(
                                HostingEnvironment.MapPath(
                                    @"~/Contents/Modules/BackEnd/EmailTemplates/_TemplateSendEmailRegister.cshtml"), model);

                            // gửi mail đến người đăng ký nhận tin
                            AppProcessor.Mailer.PushEmail(new List<MailModel>
                            {
                            new MailModel
                            {
                                Subject = $"[{AppProcessor.Messagor.GetMessage("App_Title")}] {AppProcessor.Messagor.GetMessage("MailSubject_NewsForRegister_Message")}"
                                    ,
                                To = new List<string> { item.Email },
                                Body = mailBodyHtml,
                                IsBodyHtml = true,
                                DisplayNameFrom = AppProcessor.Messagor.GetMessage("App_Owner_DisplayName"),
                                DicImgs = new Dictionary<string, byte[]>
                                {
                                    {
                                        "LogoApp",
                                        System.IO.File.ReadAllBytes(
                                            $"{System.Web.Hosting.HostingEnvironment.MapPath(ConfigurationManager.AppSettings["Logo_App_Path"])}")
                                        //new WebClient().DownloadData(ConfigurationManager.AppSettings["Logo_App_Path"])
                                    }
                                }
                            }
                            });

                            // lưu lại log
                            log.count = list.Count;
                            log.Email = item.Email;
                            log.Time = DateTime.Now;
                            log.ListIDNews = listids.Remove(0,1);
                            _qttbDangKyNhanTinBiz.Save(log);
                        }
                       
                    }
                }

            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }

        }

    }
}