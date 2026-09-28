using System;

namespace CenIT.CMS.Plugins.Sitemap.Models.Routing
{
    internal interface IReflectionHelper
    {
        UrlPropertyModel GetPropertyModel(Type type);
    }
}