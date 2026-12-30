using System;
using System.Collections.Generic;
using System.Text;

namespace Adv_C__1.ClassesofGenerics
{
    public class Cache<TKey, TValue> where TKey : notnull

    {
        private sealed class CacheItem
        {
            public TValue Value { get; }
            public DateTime? ExpiresAtUtc { get; }

            public CacheItem(TValue value, DateTime? expiresAtUtc)
            {
                Value = value;
                ExpiresAtUtc = expiresAtUtc;
            }

            public bool IsExpired => ExpiresAtUtc.HasValue && DateTime.UtcNow >= ExpiresAtUtc.Value;
        }
        private  Dictionary<TKey, CacheItem> _items = new Dictionary<TKey, CacheItem>();
        private  TimeSpan? _defaultExpiration;


    }
}
