using Newtonsoft.Json;
using System.Collections.Generic;

namespace CenIT.CMS.WebApp.Models.SiteMap
{
    public class SiteMapNodeModel
    {
        public SiteMapNodeModel()
        {
            Childrens = new List<SiteMapNodeModel>();
        }

        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("icons")]
        public IconNodeModel Icon { get; set; }

        [JsonProperty("children")]
        public List<SiteMapNodeModel> Childrens { get; set; }
    }

    public class IconNodeModel
    {
        [JsonProperty("default")]
        public List<string> Default { get; set; }

        [JsonProperty("open")]
        public List<string> Open { get; set; }
    }
}