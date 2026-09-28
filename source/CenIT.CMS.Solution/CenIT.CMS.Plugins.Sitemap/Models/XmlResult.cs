using System.Web.Mvc;
using CenIT.CMS.Plugins.Sitemap.Models.Routing;
using CenIT.CMS.Plugins.Sitemap.Models.Serialization;

namespace CenIT.CMS.Plugins.Sitemap.Models
{
    public class XmlResult<T> : ActionResult
    {
        private readonly IBaseUrlProvider _baseUrlProvider;
        private readonly T _data;
        private readonly IUrlValidator _urlValidator;

        internal XmlResult(T data, IUrlValidator urlValidator)
        {
            _data = data;
            _urlValidator = urlValidator;
        }

        internal XmlResult(T data, IBaseUrlProvider baseUrlProvider) : this(data, new UrlValidator(new ReflectionHelper()))
        {
            _baseUrlProvider = baseUrlProvider;
        }

        public override void ExecuteResult(ControllerContext context)
        {
            _urlValidator.ValidateUrls(_data, _baseUrlProvider ?? new BaseUrlProvider(context.HttpContext.Request));

            var response = context.HttpContext.Response;
            response.ContentType = "application/xml";
            response.Write(new XmlSerializer().Serialize(_data));
        }

        //public override async Task ExecuteResult(ActionContext context)
        //{
        //    _urlValidator.ValidateUrls(_data, _baseUrlProvider ?? new BaseUrlProvider(context.HttpContext.Request));

        //    var response = context.HttpContext.Response;
        //    response.ContentType = "application/xml";
        //    await response.WriteAsync(new XmlSerializer().Serialize(_data), Encoding.UTF8);

        //    await base.ExecuteResultAsync(context);
        //}

    }
}