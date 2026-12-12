using System;
using System.Collections.Generic;
using Microsoft.Extensions.Configuration;

namespace HealthyPlatform.Infrastructure.Settings
{
    // إعدادات تسجيل الدخول بجوجل.
    //
    // قبل كده كان فيه Client ID واحد بس، وأي توكن من عميل تاني كان بيترفض.
    // دلوقتي بنقبل قائمة: العميل القديم (Angular) والجديد يشتغلوا على نفس الـ API.
    //
    // المفاتيح اللي بتتقري (من appsettings.json أو من Azure App Settings):
    //   GoogleAuth:ClientId   - الاسم القديم، Client ID واحد، لسه شغال زي الأول
    //   GoogleAuth:ClientIds  - القائمة، مصفوفة في appsettings.json أو
    //                           GoogleAuth__ClientIds__0 و __1 في Azure،
    //                           أو نص واحد مفصول بفاصلة
    //
    // القائمة النهائية = ClientId + ClientIds، من غير تكرار ومن غير مسافات.
    public static class GoogleAuthSettings
    {
        public const string ClientIdKey = "GoogleAuth:ClientId";
        public const string ClientIdsKey = "GoogleAuth:ClientIds";

        // بترجع كل الـ Client IDs اللي الـ API بيثق فيها.
        // لو رجعت قائمة فاضية يبقى مفيش ولا عميل متضبط، والـ AuthService بيرفض الطلب
        // (لازم كده: Google.Apis.Auth بيتخطى التحقق من الـ aud خالص لو القائمة فاضية).
        public static string[] ResolveClientIds(IConfiguration configuration)
        {
            var ids = new List<string>();

            // الاسم القديم: Client ID واحد
            AddRange(ids, configuration[ClientIdKey]);

            // القائمة: مصفوفة في appsettings.json، أو GoogleAuth__ClientIds__0 و __1 في Azure
            var section = configuration.GetSection(ClientIdsKey);
            foreach (var child in section.GetChildren())
            {
                AddRange(ids, child.Value);
            }

            // ونفس المفتاح لو اتحط كنص واحد مفصول بفاصلة أو فاصلة منقوطة
            AddRange(ids, section.Value);

            return ids.ToArray();
        }

        // بتضيف قيمة (أو أكتر مفصولين بفاصلة) للقائمة، بعد trim ومن غير تكرار.
        // الترتيب محفوظ: الأقدم الأول، والمكرر بيتشال.
        private static void AddRange(List<string> ids, string? value)
        {
            if (string.IsNullOrWhiteSpace(value)) return;

            foreach (var part in value.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries))
            {
                var id = part.Trim();
                if (id.Length == 0) continue;

                if (!ids.Exists(existing => string.Equals(existing, id, StringComparison.OrdinalIgnoreCase)))
                {
                    ids.Add(id);
                }
            }
        }
    }
}
