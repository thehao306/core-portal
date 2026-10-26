using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using TSFramework.Core.Consts;
using TSFramework.Core.Members.Message;
using TSFramework.Plugable.Interfaces;

namespace TSFramework.Core.Providers
{
    public class MessageProvider
    {
        private static readonly Dictionary<string, string> DefaultFallbacks =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "App_Title", "Cổng Thông Tin Điện Tử" },
                { "Button_Login", "Đăng nhập" },
                { "Authorize_UserName", "Tên đăng nhập" },
                { "Authorize_Password", "Mật khẩu" },
                { "Message_ForgotPassword", "Quên mật khẩu?" },
                { "Authorize_RecoverPassword", "Khôi phục mật khẩu" },
                { "Common_RequiredMessage", "Vui lòng nhập {0}." }
            };

        private MessageProvider(IStoreProcedure storeProceduror, string langCode = "vi-VN")
        {
            var tableName = ConfigurationManager.AppSettings[AppSettingConst.AppMessageTableNameKey] ?? "Sys_Messages";
            LangCode = string.IsNullOrWhiteSpace(langCode) ? "vi-VN" : langCode;
            TableName = tableName;
            StoreProceduror = storeProceduror;
            Messages = LoadDataMessages(LangCode);
        }

        private string TableName { get; }
        private string LangCode { get; }
        private IStoreProcedure StoreProceduror { get; }

        private List<AppMessage> Messages { get; set; }

        public static MessageProvider Instance(Dictionary<string, IStoreProcedure> dicStoreProceduror,
            string langCode = "vi-VN")
        {
            var sTypeDataProvider =
                ConfigurationManager.AppSettings[AppSettingConst.AppMessageTypeDataProviderKey] ?? "";
            var storeProceduror = dicStoreProceduror[sTypeDataProvider];

            return new MessageProvider(storeProceduror, langCode);
        }

        private List<AppMessage> LoadDataMessages(string langCode = "vi-VN")
        {
            try
            {
                var safeLang = (langCode ?? "vi-VN").Replace("'", "''");
                var queryString = $@"SELECT
	                                    am.LangCode,
	                                    am.LabelKey,
	                                    am.[Message]
                                    FROM
	                                    {TableName} AS am
                                    WHERE LOWER(am.LangCode) = LOWER('{safeLang}')
                                    ORDER BY am.LabelKey";

                var msgs = StoreProceduror?.ExecuteQueryTypedList<AppMessage>(queryString);
                return msgs ?? new List<AppMessage>();
            }
            catch
            {
                return new List<AppMessage>();
            }
        }

        private void EnsureMessagesLoaded()
        {
            if (Messages == null || Messages.Count == 0)
            {
                Messages = LoadDataMessages(LangCode);
            }
        }

        public string GetMessage(string langCode, string labelKey)
        {
            if (string.IsNullOrWhiteSpace(labelKey)) return string.Empty;
            EnsureMessagesLoaded();
            if (Messages != null && Messages.Count > 0)
            {
                var message = Messages.FirstOrDefault(m =>
                    string.Equals(m.LabelKey, labelKey, StringComparison.OrdinalIgnoreCase) &&
                    (string.IsNullOrWhiteSpace(langCode) || string.Equals(m.LangCode, langCode, StringComparison.OrdinalIgnoreCase)));
                if (message != null && !string.IsNullOrEmpty(message.Message))
                    return message.Message;
            }
            string fallback;
            return DefaultFallbacks.TryGetValue(labelKey, out fallback) ? fallback : string.Empty;
        }

        public string GetMessage(string labelKey)
        {
            return GetMessage(LangCode, labelKey);
        }

        public void Refresh(string langCode = "vi-VN")
        {
            Messages = LoadDataMessages(langCode);
        }
    }
}
