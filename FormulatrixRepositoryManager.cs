using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace Formulatrix.Repository
{
    // Public API required by the test remains unchanged:
    // void Register(string itemName, string itemContent, int itemType)
    // string Retrieve(string itemName)
    // int GetType(string itemName)
    // void Deregister(string itemName)
    // void Initialize()

    public sealed class FormulatrixRepositoryManager
    {
        private readonly IRepositoryStore _store;
        private readonly IReadOnlyDictionary<int, string> _typeMapping; // maps int types -> content type ids
        private readonly IReadOnlyDictionary<string, IContentSerializer> _serializers;
        private int _initialized = 0;

        // Default constructor provides in-memory store and JSON/XML serializers for quick use.
        public FormulatrixRepositoryManager()
            : this(new InMemoryRepositoryStore(), new IContentSerializer[] { new JsonContentSerializer(), new XmlContentSerializer() })
        { }

        // Constructor for DI / extensibility
        public FormulatrixRepositoryManager(IRepositoryStore store, IEnumerable<IContentSerializer> serializers)
        {
            _store = store ?? throw new ArgumentNullException(nameof(store));
            if (serializers is null) throw new ArgumentNullException(nameof(serializers));
            _serializers = serializers.ToDictionary(s => s.ContentTypeId, StringComparer.OrdinalIgnoreCase);

            // default numeric mapping (assignment requirement compatibility)
            _typeMapping = new Dictionary<int, string>
            {
                [1] = "application/json",
                [2] = "application/xml"
            };
        }

        public void Initialize()
        {
            Interlocked.Exchange(ref _initialized, 1);
        }

        private void EnsureInitialized()
        {
            if (Interlocked.CompareExchange(ref _initialized, 1, 1) != 1)
                throw new RepositoryNotInitializedException();
        }

        // Register an item. itemType: 1 = JSON, 2 = XML (per brief).
        // Registered items cannot be overwritten.
        public void Register(string itemName, string itemContent, int itemType)
        {
            if (string.IsNullOrWhiteSpace(itemName)) throw new ArgumentException("itemName is required.", nameof(itemName));
            if (itemContent is null) throw new ArgumentNullException(nameof(itemContent));
            EnsureInitialized();

            if (!_typeMapping.TryGetValue(itemType, out var contentTypeId))
                throw new ArgumentOutOfRangeException(nameof(itemType), "Unsupported itemType.");

            if (!_serializers.TryGetValue(contentTypeId, out var serializer))
                throw new InvalidOperationException($"No serializer registered for content type '{contentTypeId}'.");

            // Validate payload using serializer (spec asked to include validation hook).
            if (!serializer.Validate(itemContent))
                throw new ArgumentException("itemContent does not appear to be valid for declared type.", nameof(itemContent));

            // Store as serialized string, protecting against overwrite
            var added = _store.TryAdd(itemName, itemContent, contentTypeId);
            if (!added)
                throw new InvalidOperationException($"An item with the name '{itemName}' is already registered.");
        }

        // Retrieve stored payload string
        public string Retrieve(string itemName)
        {
            if (string.IsNullOrWhiteSpace(itemName)) throw new ArgumentException("itemName is required.", nameof(itemName));
            EnsureInitialized();

            if (_store.TryGet(itemName, out var result)) return result.serializedPayload;
            throw new KeyNotFoundException($"Item '{itemName}' not found.");
        }

        // Return numeric type (1 or 2) consistent with assignment
        public int GetType(string itemName)
        {
            if (string.IsNullOrWhiteSpace(itemName)) throw new ArgumentException("itemName is required.", nameof(itemName));
            EnsureInitialized();

            if (_store.TryGet(itemName, out var result))
            {
                // map back from contentTypeId to numeric type
                var kv = _typeMapping.FirstOrDefault(k => string.Equals(k.Value, result.contentTypeId, StringComparison.OrdinalIgnoreCase));
                if (!kv.Equals(default(KeyValuePair<int, string>))) return kv.Key;
                return 0; // unknown mapping
            }
            throw new KeyNotFoundException($"Item '{itemName}' not found.");
        }

        // Remove item (no-op if not present)
        public void Deregister(string itemName)
        {
            if (string.IsNullOrWhiteSpace(itemName)) throw new ArgumentException("itemName is required.", nameof(itemName));
            EnsureInitialized();
            _store.TryRemove(itemName);
        }

        // Expose helpers for extensibility (not required by the brief)
        public void RegisterSerializer(IContentSerializer serializer)
        {
            if (serializer is null) throw new ArgumentNullException(nameof(serializer));
            // This is a simple runtime-extension helper; for thread-safety you'd use a concurrent dictionary or lock.
            var dict = new Dictionary<string, IContentSerializer>(_serializers, StringComparer.OrdinalIgnoreCase)
            {
                [serializer.ContentTypeId] = serializer
            };
            // replace reference (atomic switch)
            // Note: this simple approach is fine for one-time registration during startup.
            typeof(FormulatrixRepositoryManager)
                .GetField("_serializers", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!
                .SetValue(this, dict);
        }
    }
}
