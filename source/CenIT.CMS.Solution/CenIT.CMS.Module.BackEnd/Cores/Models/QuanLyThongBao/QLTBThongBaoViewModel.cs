using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using TSFramework.App.Models;

namespace CenIT.CMS.Module.BackEnd.Cores.Models.QuanLyThongBao
{
    public class QLTBThongBaoViewModel : BaseModel
    {
        public QLTBThongBaoModel ThongBaoIndex { get; set; }
        public List<QLTBThongBaoFileModel> FileDinhKemTBIndex { get; set; }
        public List<QLTBThongBaoModel> ThongBaoLienQUan { get; set; }
    }
}