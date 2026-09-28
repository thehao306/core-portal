namespace CenIT.CMS.WebApp.Models
{
    public class CatNewsModel
    {
        //public CatNewsModel() { }
        public CatNewsModel(string htmlText) { this.CatNewsHtmlText = htmlText; }

        public string CatNewsHtmlText { get; set; }
    }
}