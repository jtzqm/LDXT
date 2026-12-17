using System.Collections.Concurrent;

namespace WorkspaceManagement.Api.Tools
{
    /// <summary>
    /// 进程内登录失败节流：同一来源 + 账号在 15 分钟内失败 5 次，锁定 15 分钟。
    /// 单实例部署足够；若后续做多实例负载均衡，需要替换为分布式缓存（Redis）。
    /// </summary>
    internal static class LoginThrottle
    {
        private const int MaxFailures = 5;
        private static readonly TimeSpan Window = TimeSpan.FromMinutes(15);
        private static readonly ConcurrentDictionary<string, Entry> Entries = new ConcurrentDictionary<string, Entry>();

        private sealed class Entry
        {
            public int Failures;
            public DateTime FirstFailureUtc;
            public DateTime LockedUntilUtc;
        }

        public static bool IsBlocked(string key)
        {
            if (string.IsNullOrEmpty(key) || !Entries.TryGetValue(key, out Entry? entry))
            {
                return false;
            }

            lock (entry)
            {
                if (entry.LockedUntilUtc > DateTime.UtcNow)
                {
                    return true;
                }

                if (DateTime.UtcNow - entry.FirstFailureUtc > Window)
                {
                    Entries.TryRemove(key, out _);
                }

                return false;
            }
        }

        public static void RecordFailure(string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                return;
            }

            Entry entry = Entries.GetOrAdd(key, _ => new Entry { FirstFailureUtc = DateTime.UtcNow });
            lock (entry)
            {
                if (entry.FirstFailureUtc == default || DateTime.UtcNow - entry.FirstFailureUtc > Window)
                {
                    entry.Failures = 0;
                    entry.FirstFailureUtc = DateTime.UtcNow;
                    entry.LockedUntilUtc = default;
                }

                entry.Failures++;
                if (entry.Failures >= MaxFailures)
                {
                    entry.LockedUntilUtc = DateTime.UtcNow.Add(Window);
                }
            }
        }

        public static void Reset(string key)
        {
            if (!string.IsNullOrEmpty(key))
            {
                Entries.TryRemove(key, out _);
            }
        }
    }
}
