using System;
using System.Web;

namespace CenIT.CMS.Plugins.Sitemap.Models.Routing
{
    public class BaseUrlProvider : IBaseUrlProvider
    {
        private readonly HttpRequestBase _request;

        public BaseUrlProvider(HttpRequestBase request)
        {
            _request = request;
        }

        public Uri BaseUrl => new Uri($"{_request?.Url?.Scheme}://{_request?.Url?.Host}{_request?.Url?.PathAndQuery}");
    }
}
