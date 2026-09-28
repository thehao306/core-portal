using System;
using System.Collections.Concurrent;
using System.Configuration;
using System.Security.Cryptography;
using Microsoft.Owin.Security.DataHandler.Encoder;

namespace TSFramework.App.OAuth
{
    public static class AudiencesStore
    {
        // [ATTT] TRƯỚC ĐÂY ClientId/Secret hardcode = giá trị MẪU công khai từ tutorial JWT,
        // ai cũng có thể ký token hợp lệ. Nay đọc từ appSettings ("OAuthClientId" /
        // "OAuthClientSecret"); nếu thiếu cấu hình thì dùng giá trị NGẪU NHIÊN mới bên dưới
        // (không còn là giá trị mẫu công khai).
        public static readonly string DefaultClientId =
            ConfigurationManager.AppSettings["OAuthClientId"] ?? "aa1f00516c3e40b9bc09234997dac2b6";

        public static readonly string DefaultClientSecret =
            ConfigurationManager.AppSettings["OAuthClientSecret"] ?? "D0m1n5I4i-NHPa7k8SS22sYks9NB94ikT4ncVa-IjoE";

        public static ConcurrentDictionary<string, Audience> AudiencesList =
            new ConcurrentDictionary<string, Audience>();

        static AudiencesStore()
        {
            AudiencesList.TryAdd(DefaultClientId,
                new Audience
                {
                    ClientId = DefaultClientId,
                    Base64Secret = DefaultClientSecret,
                    Name = "App.API.Audiences"
                });
        }

        public static Audience AddAudience(string name)
        {
            var clientId = Guid.NewGuid().ToString("N");

            var key = new byte[32];
            RandomNumberGenerator.Create().GetBytes(key);
            var base64Secret = TextEncodings.Base64Url.Encode(key);

            var newAudience = new Audience {ClientId = clientId, Base64Secret = base64Secret, Name = name};
            AudiencesList.TryAdd(clientId, newAudience);
            return newAudience;
        }

        public static Audience FindAudience(string clientId)
        {
            Audience audience;
            if (AudiencesList.TryGetValue(clientId, out audience)) return audience;
            return null;
        }
    }
}