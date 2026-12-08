using System.Text.Json;
using Microsoft.Extensions.Caching.Memory;

namespace FashionHub.Services;

public class CurrencyService
{
    private readonly HttpClient _httpClient;
    private readonly IMemoryCache _cache;

    public CurrencyService(HttpClient httpClient, IMemoryCache cache)
    {
        _httpClient = httpClient;
        _cache = cache;
    }

    public async Task<decimal?> GetSekToEurRateAsync()
    {
        const string cacheKey = "SEK_TO_EUR_RATE";

        if (_cache.TryGetValue(cacheKey, out decimal cachedRate))
            return cachedRate;

        try
        {
            using var response = await _httpClient.GetAsync(
                "https://api.frankfurter.app/latest?from=SEK&to=EUR");

            response.EnsureSuccessStatusCode();

            await using var stream =
                await response.Content.ReadAsStreamAsync();

            using var json = await JsonDocument.ParseAsync(stream);

            if (!json.RootElement.TryGetProperty("rates", out var rates) ||
                !rates.TryGetProperty("EUR", out var eur))
                return null;

            decimal rate = eur.GetDecimal();

            if (rate <= 0)
                return null;

            _cache.Set(cacheKey, rate, TimeSpan.FromHours(1));
            return rate;
        }
        catch (HttpRequestException)
        {
            return null;
        }
        catch (TaskCanceledException)
        {
            return null;
        }
        catch (JsonException)
        {
            return null;
        }
    }
}