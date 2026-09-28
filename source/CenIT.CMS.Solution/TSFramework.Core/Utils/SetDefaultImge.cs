using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web.Hosting;

namespace TSFramework.Core.Utils
{
    public class SetDefaultImge
    {
        private static bool IsValidURL(string URL)
        {
            string Pattern = @"^(?:http(s)?:\/\/)?[\w.-]+(?:\.[\w\.-]+)+[\w\-\._~:/?#[\]@!\$&'\(\)\*\+,;=.]+$";
            Regex Rgx = new Regex(Pattern, RegexOptions.Compiled | RegexOptions.IgnoreCase);
            return Rgx.IsMatch(URL);
        }

        public static string SetImage(string ImageCheck ,string defaultImg)
        {
            if (string.IsNullOrEmpty(ImageCheck) 
                //|| (!string.IsNullOrEmpty(ImageCheck) && (!IsValidURL(ImageCheck)) && !File.Exists(HostingEnvironment.MapPath(ImageCheck)))
                )
            {
                return defaultImg;
            } else if (!System.IO.File.Exists(HostingEnvironment.MapPath(ImageCheck)))
            {
                return defaultImg;

            } else
            {
                return ImageCheck;
            }

        }
    }
}
