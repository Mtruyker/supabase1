using System;
using System.Configuration;

namespace ServiceCenter.Services
{
    internal static class SupabaseOptions
    {
        public static string Url => GetRequired("SUPABASE_URL");
        public static string Key => GetRequired("SUPABASE_ANON_KEY");

        private static string GetRequired(string key)
        {
            var value = ConfigurationManager.AppSettings[key];
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new InvalidOperationException($"Не найден обязательный параметр конфигурации: {key}");
            }

            return value.Trim();
        }
    }
}
