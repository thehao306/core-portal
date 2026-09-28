namespace CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai
{
    // hình tin bài
    public class QTTBNewsImageModel
    {
        public int NewsImageID { get; set; } // không tồn tại, chỉ dùng để binding
        public int NewsID   { get; set; }
        public string ImageUrl { get; set; }
        public string ImageName { get; set; }
    }

}