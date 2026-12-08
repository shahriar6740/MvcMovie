using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace MvcMovie.Services;

/// <summary>
/// Cache-aside helper on top of Redis (via IDistributedCache).
///
/// Read: look in Redis first -> on a miss, load from the database and store the result.
/// Write: after a movie is created/edited/deleted, delete the affected keys so the
/// next read reloads fresh data from the database.
///
/// Redis is optional: if it is down, every call falls back to the database.
/// </summary>
public class MovieCache(
    IDistributedCache cache,
    ILogger<MovieCache> logger,
    IConfiguration configuration)
{
    // Keys are stored in Redis with the "MvcMovie:" prefix set in Program.cs,
    // e.g. "MvcMovie:movies:all".
    public const string AllMoviesKey = "movies:all";
    public const string GenresKey = "movies:genres";
    public static string MovieKey(int id) => $"movies:{id}";

    // Cache expiry is read from configuration. Default is 5 minutes.
    private readonly DistributedCacheEntryOptions EntryOptions = new()
    {
        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(
            configuration.GetValue<int>("Cache:ExpirationMinutes", 5))
    };

    public async Task<T> GetOrCreateAsync<T>(string key, Func<Task<T>> loadFromDb)
    {
        try
        {
            var cached = await cache.GetStringAsync(key);
            if (cached is not null)
            {
                logger.LogInformation("Cache HIT  {Key}", key);
                return JsonSerializer.Deserialize<T>(cached)!;
            }
        }
        catch (Exception ex)
        {
            logger.LogWarning("Redis unavailable ({Error}); reading {Key} from the database", ex.Message, key);
            return await loadFromDb();
        }

        logger.LogInformation("Cache MISS {Key}", key);
        var value = await loadFromDb();

        // Don't cache "not found" results.
        if (value is not null)
        {
            try
            {
                await cache.SetStringAsync(key, JsonSerializer.Serialize(value), EntryOptions);
            }
            catch (Exception ex)
            {
                logger.LogWarning("Could not write {Key} to Redis ({Error})", key, ex.Message);
            }
        }

        return value;
    }

    /// <summary>Remove every key a change to movie {id} can affect.</summary>
    public async Task InvalidateAsync(int id)
    {
        try
        {
            await Task.WhenAll(
                cache.RemoveAsync(AllMoviesKey),
                cache.RemoveAsync(GenresKey),
                cache.RemoveAsync(MovieKey(id)));

            logger.LogInformation("Cache INVALIDATED {AllKey}, {GenresKey}, {MovieKey}",
                AllMoviesKey, GenresKey, MovieKey(id));
        }
        catch (Exception ex)
        {
            // Entries expire automatically based on the configured cache duration.
            logger.LogWarning("Could not invalidate cache for movie {Id} ({Error})", id, ex.Message);
        }
    }
}
