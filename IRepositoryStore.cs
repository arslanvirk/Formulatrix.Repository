using System;

namespace Formulatrix.Repository
{
    // Simple storage adapter abstraction. Implementations persist serialized string payloads.
    public interface IRepositoryStore
    {
        bool TryAdd(string key, string serializedPayload, string contentTypeId);
        bool TryRemove(string key);
        bool TryGet(string key, out (string serializedPayload, string contentTypeId) result);
    }
}
