using System;
using System.Collections.Concurrent;

namespace Formulatrix.Repository
{
    public sealed class InMemoryRepositoryStore : IRepositoryStore
    {
        private readonly ConcurrentDictionary<string, (string payload, string contentType)> _store =
            new(StringComparer.OrdinalIgnoreCase);

        public bool TryAdd(string key, string serializedPayload, string contentTypeId) =>
            _store.TryAdd(key, (serializedPayload, contentTypeId));

        public bool TryRemove(string key) => _store.TryRemove(key, out _);

        public bool TryGet(string key, out (string serializedPayload, string contentTypeId) result) =>
            _store.TryGetValue(key, out result);
    }
}
