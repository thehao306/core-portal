using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using CenIT.CMS.Module.BackEnd.Cores.Models.InNo;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Text;
using TSFramework.App.Models;
using TSFramework.App.Processors;

namespace CenIT.CMS.Module.BackEnd.Cores.Biz.InNo
{
    public class INNO_DangKyDuAnBiz
    {
        private const string DATA_PROVIDER_NAME = "CenITProvider";
        private readonly string _INNO_DangKyDuAn_Save = "INNO_DangKyDuAn_Save";
        private readonly string _INNO_DangKyDuAn_Get = "INNO_DangKyDuAn_Get";     
        
        /// <summary>
        /// Lấy toàn bộ danh sách theo giá trị lọc
        /// </summary>
        /// <returns>Danh sách INNO_DangKyDuAn</returns>
        public List<INNO_DangKyDuAnModel> LoadList(out int total, BaseSearchModel search, bool? status)
        {
            search = search ?? new BaseSearchModel 
            { 
                Search = null, 
                Order = "0", 
                OrderDir = "ASC", 
                StartIndex = 0, 
                PageSize = -1
            };
            var data = AppProcessor.ProcedureProvider.ExecuteTypedList<INNO_DangKyDuAnModel>(_INNO_DangKyDuAn_Get,
                DATA_PROVIDER_NAME, search.Search, search.Order, search.OrderDir, search.StartIndex, search.PageSize, status);
            total = 0;
            if (data != null && data.Count > 0)
                total = int.Parse(data.First()?.TotalRow.ToString() ?? "0");
            return data;
        }

      


       

        /// <summary>
        /// Cập nhật danh sách INNO_DangKyDuAn theo dữ liệu đầu vào
        /// </summary>
        /// <returns> Kết quả thực hiện</returns>
        public int Save(INNO_DangKyDuAnModel model, string username)
        {
            var result = AppProcessor.ProcedureProvider.Execute(_INNO_DangKyDuAn_Save, DATA_PROVIDER_NAME
               , model.DangKyDuAn_ID
               , model.TenDuAn
               , model.TenNguoiDangKy
               , model.SdtNguoiDangKy
               , model.Email
               , model.NgayHen
               , model.NoiDungDinhHuong             
               , username);
            return result.GetValueOrDefault(0);
        }

       
    }
}
