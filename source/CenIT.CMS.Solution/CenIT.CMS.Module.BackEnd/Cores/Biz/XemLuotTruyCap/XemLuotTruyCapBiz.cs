using System;
using TSFramework.App.Processors;
using CenIT.CMS.Module.BackEnd.Cores.Models.XemLuotTruyCap;

namespace CenIT.CMS.Module.BackEnd.Cores.Biz.XemLuotTruyCap
{
    public class XemLuotTruyCapBiz
    {
        private const string DATA_PROVIDER_NAME = "CenITProvider";
        private const string LuotTruyCap_Get = "LuotTruyCap_Get";
        private const string LuotTruyCap_Update = "LuotTruyCap_Update";

        public LuotTruyCapModel Get()
        {
            var data =
                AppProcessor.ProcedureProvider.ExecuteScalarObject<LuotTruyCapModel>(LuotTruyCap_Get, DATA_PROVIDER_NAME);
            return data;
        }

        /// <summary>
        /// Luu thong tin truy cap trong ngay
        /// </summary>
        /// <returns></returns>
        public int Save()
        {
            //Code save luot truy cap
            var data = AppProcessor.ProcedureProvider.Execute(LuotTruyCap_Update
                , DATA_PROVIDER_NAME,
                DateTime.Now.ToString("dd/MM/yyyy")
            );

            return data.GetValueOrDefault(0);
        }
    }


}