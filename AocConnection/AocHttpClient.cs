using System.Net;

namespace AocConnection;

public class AocHttpClient : IAocClient, IDisposable
{
    private readonly HttpClient httpClient;
    private readonly string? sessionCookie;
    private readonly Dictionary<int, ClientResponse> inputCache;
    private readonly Dictionary<int, DateTime> requestTimestamps;
    private readonly TimeSpan throttleDuration;

    public AocHttpClient(string baseUri, int year, string? sessionCookie, string userAgent)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(baseUri);
        ArgumentException.ThrowIfNullOrWhiteSpace(userAgent);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(year);

        if (!Uri.TryCreate(baseUri, UriKind.Absolute, out var serverUri))
        {
            throw new ArgumentException("The base URI must be an absolute URI.", nameof(baseUri));
        }

        this.inputCache = [];
        this.requestTimestamps = [];
        this.throttleDuration = TimeSpan.FromSeconds(15);
        this.sessionCookie = sessionCookie;

        CookieContainer cookieContainer = new();
        if (!string.IsNullOrWhiteSpace(this.sessionCookie))
        {
            cookieContainer.Add(serverUri, new Cookie("session", this.sessionCookie));
        }

        HttpClientHandler httpClientHandler = new()
        {
            CookieContainer = cookieContainer,
        };

        this.httpClient = new HttpClient(httpClientHandler)
        {
            BaseAddress = new Uri($"{baseUri.TrimEnd('/')}/{year}/", UriKind.Absolute)
        };

        this.httpClient.DefaultRequestHeaders.UserAgent.ParseAdd(userAgent);
    }

    public async Task<ClientResponse> GetPuzzleInput(int dayNumber)
    {
        if (this.inputCache.TryGetValue(dayNumber, out ClientResponse? cachedResponse))
        {
            return cachedResponse;
        }

        if (this.requestTimestamps.TryGetValue(dayNumber, out DateTime lastRequestTime))
        {
            TimeSpan timeSinceLastRequest = DateTime.UtcNow - lastRequestTime;
            if (timeSinceLastRequest < this.throttleDuration)
            {
                await Task.Delay(this.throttleDuration - timeSinceLastRequest);
            }
        }

        if (string.IsNullOrEmpty(this.sessionCookie))
        {
            return new ClientResponse
            {
                ResponseType = ClientResponseType.Failure,
                Content = "Session cookie not found."
            };
        }

        using HttpResponseMessage response = await this.httpClient.GetAsync($"day/{dayNumber}/input");
        string content = await response.Content.ReadAsStringAsync();

        ClientResponse clientResponse = new()
        {
            ResponseType = response.IsSuccessStatusCode ? ClientResponseType.Success : ClientResponseType.Failure,
            Content = content
        };

        if (response.IsSuccessStatusCode)
        {
            this.inputCache[dayNumber] = clientResponse;
        }

        this.requestTimestamps[dayNumber] = DateTime.UtcNow;
        return clientResponse;
    }

    public void Dispose()
    {
        this.httpClient.Dispose();
    }
}
