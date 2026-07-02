using Core.Application.Dtos;
using Core.Application.Interfaces.ServiceAbstractions;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

namespace Infrastructure.Services
{
    public class PermissionCacheService : IPermissionCacheService
    {
        private readonly IDistributedCache _cache;
        private static readonly TimeSpan Ttl = TimeSpan.FromMinutes(5);

        public PermissionCacheService(IDistributedCache cache) => _cache = cache;

        private static string Key(Guid userId, Guid tenantId) => $"auth:{tenantId}:{userId}";

      
        public async Task<UserAuthSnapShot> GetUserAuthAsync(Guid userId, Guid tenantId, Func<Task<UserAuthSnapShot>> factory)
        {
            var key = Key(userId, tenantId);
            var cached = await _cache.GetStringAsync(key);

            if(cached is not null)
            {
                return JsonSerializer.Deserialize<UserAuthSnapShot>(cached)!;
            }

            var snapshot = await factory();

            await _cache.SetStringAsync(key, JsonSerializer.Serialize(snapshot), new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = Ttl });
            return snapshot;
        }

        public Task InvalidateAsync(Guid userId, Guid tenantId) => _cache.RemoveAsync(Key(userId, tenantId));
    }
}
