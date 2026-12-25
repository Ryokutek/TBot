using System.Collections.Concurrent;
using Microsoft.Extensions.Caching.Memory;
using TBot.Core.TBot.Interfaces;

namespace TBot.Client.Services.Stores;

public sealed class MemoryStore : ITBotStore, IDisposable
{
    private readonly MemoryCache _values = new(new MemoryCacheOptions());
    private readonly ConcurrentDictionary<string, byte> _locks = new();

    public Task<bool> LockTakeAsync(string key)
    {
        return Task.FromResult(_locks.TryAdd(key, 0));
    }

    public Task<bool> LockReleaseAsync(string key)
    {
        return Task.FromResult(_locks.TryRemove(key, out _));
    }

    public Task<T?> GetAsync<T>(string key)
    {
        return Task.FromResult(_values.Get<T>(key));
    }

    public Task SetAsync<T>(string key, T value, TimeSpan? timeToLive = null)
    {
        _values.Set(key, value, new MemoryCacheEntryOptions { AbsoluteExpirationRelativeToNow = timeToLive });
        return Task.CompletedTask;
    }

    public Task<bool> ContainsAsync(string key)
    {
        return Task.FromResult(_values.TryGetValue(key, out _));
    }

    public Task RemoveAsync(string key)
    {
        _values.Remove(key);
        return Task.CompletedTask;
    }

    public void Dispose()
    {
        _values.Dispose();
    }
}
