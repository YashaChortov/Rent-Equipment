using System.Text.Json;

namespace RentEquipment.UI.Extensions
{
    public static class SessionExtensions
    {
        private static readonly JsonSerializerOptions Options =
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

        public static void Set<T>(
            this ISession session,
            string key,
            T value)
        {
            var json = JsonSerializer.Serialize(value, Options);
            session.SetString(key, json);
        }

        public static T? Get<T>(
            this ISession session,
            string key)
        {
            var json = session.GetString(key);

            if (string.IsNullOrEmpty(json))
                return default;

            return JsonSerializer.Deserialize<T>(json, Options);
        }
    }
}