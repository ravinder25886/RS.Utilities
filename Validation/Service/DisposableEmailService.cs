using System.Text.Json;

using Microsoft.Extensions.Caching.Memory;

namespace RS.Utilities.Validation.Service;

 public class DisposableEmailService : IDisposableEmailService
    {
        private readonly IMemoryCache _cache;
        private readonly string _jsonFilePath;
        private const string _cacheKey = "BlockedDomains";

        public DisposableEmailService(IMemoryCache cache)
        {
            _cache = cache;
            _jsonFilePath = Path.Combine(AppContext.BaseDirectory, "", "Data", "domains.json");
            LoadDomains();
        }

        private void LoadDomains()
        {
            _cache.Set(_cacheKey, LoadFromJson(), new MemoryCacheEntryOptions
            {
                SlidingExpiration = TimeSpan.FromDays(1)
            });
        }

        private HashSet<string> LoadFromJson()
        {
        if (!File.Exists(_jsonFilePath))
        {
            return new HashSet<string>();
        }

            string json = File.ReadAllText(_jsonFilePath);
            var domains = JsonSerializer.Deserialize<List<string>>(json) ?? new List<string>();
            return new HashSet<string>(domains.Select(d => d.ToLowerInvariant()));
        }

        public bool IsDisposable(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
        {
            return false;
        }

        string[] parts = email.Split('@');
            if (parts.Length != 2)
        {
            return false;
        }

        string domain = parts[1].ToLowerInvariant();

            var blockedDomains = _cache.Get<HashSet<string>>(_cacheKey) ?? new HashSet<string>();
            return blockedDomains.Contains(domain);
        }

        public void ReloadDomains()
        {
            LoadDomains();
        }
    }
