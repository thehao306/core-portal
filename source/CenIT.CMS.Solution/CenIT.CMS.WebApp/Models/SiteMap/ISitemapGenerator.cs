using System.Collections.Generic;
using System.Xml.Linq;

namespace CenIT.CMS.WebApp.Models.SiteMap
{
    public interface ISitemapGenerator
    {
        XDocument GenerateSiteMap(IEnumerable<ISitemapItem> items);
    }
}
