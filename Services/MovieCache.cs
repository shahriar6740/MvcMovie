
using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;

namespace MvcMovie.Services;

public class MovieCache(
    IDistributedCache cache,
    ILogger<MovieCache> logger,
    IConfiguration configuration)
{
    public const string AllMoviesKey = "movies:all";
    public const string GenresKey = "movies:genres";
    public static string MovieKey(int id) => $"movies:{id}";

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
            logger.LogWarning("Could not invalidate cache for movie {Id} ({Error})", id, ex.Message);
        }
    }
}