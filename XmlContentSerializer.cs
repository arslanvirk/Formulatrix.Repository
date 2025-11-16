using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace Formulatrix.Repository
{
    public sealed class XmlContentSerializer : IContentSerializer
    {
        public string ContentTypeId => "application/xml";

        public bool Validate(string payload)
        {
            if (string.IsNullOrWhiteSpace(payload)) return false;
            for (int i = 0; i < payload.Length; i++)
            {
                if (!char.IsWhiteSpace(payload[i])) return payload[i] == '<';
            }
            return false;
        }

        public string Serialize<T>(T item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));
            var xs = new XmlSerializer(typeof(T));
            using var sw = new StringWriter();
            xs.Serialize(sw, item);
            return sw.ToString();
        }

        public T? Deserialize<T>(string payload)
        {
            if (string.IsNullOrWhiteSpace(payload)) return default;
            var xs = new XmlSerializer(typeof(T));
            using var sr = new StringReader(payload);
            return (T?)xs.Deserialize(sr);
        }
    }
}
