using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Web;
using System.Xml.Linq;

public static class Lang
{
    private static XDocument _xml =
        XDocument.Load(
            HttpContext.Current.Server.MapPath("~/Lang/language.xml")
        );

    public static string T(string key)
    {
        var culture = Thread.CurrentThread.CurrentUICulture
                          .TwoLetterISOLanguageName;

        return _xml.Descendants("text")
            .FirstOrDefault(x => x.Attribute("key")?.Value == key)?
            .Element(culture)?
            .Value ?? key;
    }
}

