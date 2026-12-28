using System;

namespace SPTushonka.SeasonBackport.Bots;

internal static class CoverLists
{
    private const int PRE_CACHE_AHEAD_COUNT = 4;

    private static int _nextPreCacheId;
    private static int _preCacheUpToId = -1;

    public static bool ArePending
    {
        get { return _nextPreCacheId <= _preCacheUpToId; }
    }

    public static void Request(AICoversDataCache cache, int botId)
    {
        _nextPreCacheId = Math.Max(_nextPreCacheId, botId + 1);
        _preCacheUpToId = Math.Max(_preCacheUpToId, botId + PRE_CACHE_AHEAD_COUNT);
        if (!cache._cache.ContainsKey(botId))
        {
            cache._cache.Add(botId, cache.CreateNewList(botId));
        }
    }

    public static void PrepareNext(AICoversDataCache cache)
    {
        while (_nextPreCacheId <= _preCacheUpToId)
        {
            var botId = _nextPreCacheId++;
            if (!cache._cache.ContainsKey(botId))
            {
                cache._cache.Add(botId, cache.CreateNewList(botId));
                return;
            }
        }
    }

    public static void Clear()
    {
        _nextPreCacheId = 0;
        _preCacheUpToId = -1;
    }
}
