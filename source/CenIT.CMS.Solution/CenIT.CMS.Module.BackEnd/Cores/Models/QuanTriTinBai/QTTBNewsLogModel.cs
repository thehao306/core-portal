using System;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai
{
    public class QTTBNewsLogModel
    {
        public int? News_ID { get; set; }
        public int Log_ID { get; set; }
        public int ActionID { get; set; }
        public string ActionName { get; set; }
        public int KetQuaID { get; set; }
        public string KetQuaThaoTac { get; set; }
        public string IPThucHien { get; set; }
        public string Username { get; set; }
        public DateTime? ThoiGianThucHien { get; set; }
        public int TotalRow { get; set; } = 0;
    }
}