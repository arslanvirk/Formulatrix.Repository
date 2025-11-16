using System;

namespace Formulatrix.Repository
{
    // Strategy for serialization / deserialization and content-type identification.
    public interface IContentSerializer
    {
        /// <summary>Content type identifier, e.g. "application/json" or "application/xml"</summary>
        string ContentTypeId { get; }

        /// <summary>Validate raw payload (lightweight or strict). Return true if payload matches expected format.</summary>
        bool Validate(string payload);

        /// <summary>Serialize an object instance to string (not required for current API but useful for extensions).</summary>
        string Serialize<T>(T item);

        /// <summary>Deserialize string payload into T if possible.</summary>
        T? Deserialize<T>(string payload);
    }
}
