using System;
using System.Collections.Generic;
using System.Text;

namespace App.Domain.Core.Cache.Service
{
    public interface ICacheService
    {
        T? Get<T>(string key);
        void Set<T>(string key, T value, TimeSpan? expiration = null);
        void Remove(string key);
    }
}
