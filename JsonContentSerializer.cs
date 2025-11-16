using System;
using System.Text.Json;

namespace Formulatrix.Repository
{
    public sealed class JsonContentSerializer : IContentSerializer
    {
        public string ContentTypeId => "application/json";

        public bool Validate(string payload)
        {
            if (string.IsNullOrWhiteSpace(payload)) return false;
            // lightweight heuristic
            for (int i = 0; i < payload.Length; i++)
            {
                if (!char.IsWhiteSpace(payload[i])) return payload[i] == '{' || payload[i] == '[';
            }
            return false;
        }

        public string Serialize<T>(T item) => JsonSerializer.Serialize(item);

        public T? Deserialize<T>(string payload) => JsonSerializer.Deserialize<T>(payload);
    }
}
