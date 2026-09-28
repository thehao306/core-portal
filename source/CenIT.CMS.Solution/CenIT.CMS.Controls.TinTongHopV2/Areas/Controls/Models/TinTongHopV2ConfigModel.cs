using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using CenIT.CMS.Core.Models;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;
using Newtonsoft.Json;
using TSFramework.App.Attributes;

namespace CenIT.CMS.Controls.Controllers.Areas.Controls.Models
{
    public class TinTongHopV2ConfigModel : ConfigControlModel
    {
        public TinTongHopV2ConfigModel()
        {
            ListTinNoiBat = new List<QTTBNewsModel>();
            ListTinMoi = new List<QTTBNewsModel>();
        }

        /// <summary>
        /// Số tin hiển thị ở tab "Tin nổi bật".
        /// Stored procedure không nhận tham số số lượng nên việc cắt danh sách
        /// được làm ở controller.
        /// </summary>
        [CustomDisplayName("TinTongHopV2_SoTinNoiBat")]
        [JsonProperty("SoTinNoiBat")]
        [Range(1, 50, ErrorMessage = "Số tin nổi bật phải từ 1 đến 50")]
        public int SoTinNoiBat { get; set; } = 10;

        /// <summary>
        /// Số tin hiển thị ở tab "Tin mới nhất".
        /// </summary>
        [CustomDisplayName("TinTongHopV2_SoTinMoi")]
        [JsonProperty("SoTinMoi")]
        [Range(1, 50, ErrorMessage = "Số tin mới nhất phải từ 1 đến 50")]
        public int SoTinMoi { get; set; } = 10;

        /// <summary>
        /// Chiều cao (px) của cột danh sách bên phải. Danh sách dài hơn mức này
        /// sẽ cuộn trong khung thay vì đẩy control dài ra.
        /// </summary>
        [CustomDisplayName("TinTongHopV2_ChieuCao")]
        [JsonProperty("ChieuCao")]
        [Range(200, 1000, ErrorMessage = "Chiều cao phải từ 200 đến 1000 px")]
        public int ChieuCao { get; set; } = 400;

        /// <summary>
        /// Số giây giữa hai lần tự chuyển tin. Đặt 0 để tắt hẳn.
        /// </summary>
        [CustomDisplayName("TinTongHopV2_TuChuyen")]
        [JsonProperty("TuChuyenGiay")]
        [Range(0, 120, ErrorMessage = "Thời gian tự chuyển phải từ 0 đến 120 giây (0 = tắt)")]
        public int TuChuyenGiay { get; set; } = 10;

        [JsonIgnore]
        public List<QTTBNewsModel> ListTinNoiBat { get; set; }

        [JsonIgnore]
        public List<QTTBNewsModel> ListTinMoi { get; set; }

        [JsonProperty("PanelId")]
        [JsonIgnore]
        public new Guid? PanelId { get; set; }

        [JsonProperty("ControlId")]
        public new Guid? ControlId { get; set; }
    }
}
