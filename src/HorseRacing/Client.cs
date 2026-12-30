using System.Globalization;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace HorseRacing;

/// <summary>Settings of a <see cref="HorseRacingClient"/>. Leave out what is not needed.</summary>
public sealed class HorseRacingClientOptions
{
    /// <summary>How long one call may take. 30 seconds when left out.</summary>
    public TimeSpan Timeout { get; init; } = TimeSpan.FromSeconds(30);

    /// <summary>How often a call is tried again after the minute's limit, a server error or a lost connection. 2 when left out.</summary>
    public int MaxRetries { get; init; } = 2;

    /// <summary>The longest wait before another try. A longer one is an exception instead. A minute when left out.</summary>
    public TimeSpan MaxRetryDelay { get; init; } = TimeSpan.FromMinutes(1);

    /// <summary>A handler of your own to send the calls through, such as one with a proxy. It stays yours to dispose of.</summary>
    public HttpMessageHandler? Handler { get; init; }

    /// <summary>Another address, such as a test server.</summary>
    public string BaseUrl { get; init; } = HorseRacingClient.DefaultBaseUrl;
}

/// <summary>
/// Asks the Horse Racing API. Make one and share it: many tasks can use it at once.
/// Every endpoint hangs off one of the groups below, and <see cref="GetAsync"/> reaches any path directly.
/// </summary>
public sealed partial class HorseRacingClient : IDisposable
{
    /// <summary>Where the Horse Racing API answers.</summary>
    public const string DefaultBaseUrl = "https://api.apihorseracing.com";

    /// <summary>The version of this package.</summary>
    public const string Version = "1.0.0";

    private readonly string _key;
    private readonly string _baseUrl;
    private readonly HorseRacingClientOptions _options;
    private readonly HttpClient _http;
    private volatile Limits _limits = new(null);

    // The tests put a clock of their own here.
    internal Func<TimeSpan, CancellationToken, Task> Sleep = Task.Delay;

    /// <summary>Makes a client.</summary>
    /// <param name="apiKey">Your key. Read from the environment variable HORSE_RACING_API_KEY when left out. Get a free one at https://apihorseracing.com</param>
    /// <param name="options">Settings, for those who need others.</param>
    /// <exception cref="HorseRacingException">There is no key.</exception>
    public HorseRacingClient(string? apiKey = null, HorseRacingClientOptions? options = null)
    {
        _key = (apiKey ?? Environment.GetEnvironmentVariable("HORSE_RACING_API_KEY") ?? "").Trim();
        if (_key.Length == 0)
        {
            throw new HorseRacingException("No API key: pass it to new HorseRacingClient(\"...\"), or set HORSE_RACING_API_KEY. Get a free key at https://apihorseracing.com");
        }
        _options = options ?? new HorseRacingClientOptions();
        _baseUrl = _options.BaseUrl.TrimEnd('/');
        // A redirect is never followed, so the key only ever goes to the API.
        _http = new HttpClient(_options.Handler ?? new SocketsHttpHandler { AllowAutoRedirect = false, PooledConnectionLifetime = TimeSpan.FromMinutes(5) }, _options.Handler is null)
        {
            Timeout = System.Threading.Timeout.InfiniteTimeSpan,
        };
        Results = new ResultsCalls(this);
        Races = new RacesCalls(this);
        Racecards = new RacecardsCalls(this);
        Meetings = new MeetingsCalls(this);
        Horses = new HorsesCalls(this);
        Trainers = new TrainersCalls(this);
        Jockeys = new JockeysCalls(this);
        Owners = new OwnersCalls(this);
        Courses = new CoursesCalls(this);
        Analysis = new AnalysisCalls(this);
        Upsets = new UpsetsCalls(this);
        Reports = new ReportsCalls(this);
        Market = new MarketCalls(this);
        Reference = new ReferenceCalls(this);
        Account = new AccountCalls(this);
    }

    /// <summary>The races of a day that has been run.</summary>
    public ResultsCalls Results { get; }

    /// <summary>Races, their runners, and what is known about them.</summary>
    public RacesCalls Races { get; }

    /// <summary>Races to come, and what changed on them.</summary>
    public RacecardsCalls Racecards { get; }

    /// <summary>Who races where, and when.</summary>
    public MeetingsCalls Meetings { get; }

    /// <summary>Horses: career, form and pedigree.</summary>
    public HorsesCalls Horses { get; }

    /// <summary>Trainers: their record, their runners, and whom they win with.</summary>
    public TrainersCalls Trainers { get; }

    /// <summary>Jockeys: their record and rides.</summary>
    public JockeysCalls Jockeys { get; }

    /// <summary>Owners, under every name they have raced.</summary>
    public OwnersCalls Owners { get; }

    /// <summary>Courses, and what a course does to a race.</summary>
    public CoursesCalls Courses { get; }

    /// <summary>Questions of your own, over every race held.</summary>
    public AnalysisCalls Analysis { get; }

    /// <summary>The biggest shocks, and why they were one.</summary>
    public UpsetsCalls Upsets { get; }

    /// <summary>Written race reports.</summary>
    public ReportsCalls Reports { get; }

    /// <summary>Starting prices over many races.</summary>
    public MarketCalls Market { get; }

    /// <summary>Search, countries, and what is held.</summary>
    public ReferenceCalls Reference { get; }

    /// <summary>Your calls and errors.</summary>
    public AccountCalls Account { get; }

    /// <summary>The limits as the last answer reported them. Every figure is null before the first call.</summary>
    public Limits Limits => _limits;

    /// <summary>Says where the client asks, and never shows the key.</summary>
    public override string ToString() => $"HorseRacingClient({_baseUrl})";

    /// <summary>Closes the connections.</summary>
    public void Dispose() => _http.Dispose();

    /// <summary>Asks for any path of the API. Names in braces are filled from the parameters, and null is never sent.</summary>
    /// <param name="path">Such as <c>/v1/races/{race_id}</c>.</param>
    /// <param name="parameters">The parameters, under the API's own names.</param>
    /// <param name="cancel">Stops the call, and any wait before another try.</param>
    /// <exception cref="ApiException">The API sent an error. The kinds of it say which.</exception>
    /// <exception cref="NoAnswerException">No answer came back.</exception>
    public async Task<Answer> GetAsync(string path, IReadOnlyDictionary<string, object?>? parameters = null, CancellationToken cancel = default)
    {
        parameters ??= new Dictionary<string, object?>();
        var address = Address(path, parameters);
        for (var attempt = 0; ; attempt++)
        {
            try
            {
                return await AskAsync(address, path, parameters, cancel).ConfigureAwait(false);
            }
            catch (HorseRacingException e) when (WaitAfter(e, attempt) is { } wait)
            {
                await Sleep(wait, cancel).ConfigureAwait(false);
            }
        }
    }

    internal string Address(string path, IReadOnlyDictionary<string, object?> parameters)
    {
        var used = new HashSet<string>();
        var filled = Braces().Replace(path, m =>
        {
            var name = m.Groups[1].Value;
            used.Add(name);
            var value = Text(parameters.GetValueOrDefault(name));
            return value.Length > 0 ? Uri.EscapeDataString(value) : throw new ArgumentException($"{name} is required for this call.");
        });
        var query = string.Join('&', parameters.Where(p => p.Value is not null && !used.Contains(p.Key)).Select(p => $"{Uri.EscapeDataString(p.Key)}={Uri.EscapeDataString(Text(p.Value))}"));
        return _baseUrl + "/" + filled.TrimStart('/') + (query.Length > 0 ? "?" + query : "");
    }

    private static string Text(object? value) => value switch
    {
        null => "",
        string s => s,
        bool b => b ? "true" : "false",
        DateTime d => new Day(d).ToString(),
        DateOnly d => new Day(d).ToString(),
        DateTimeOffset d => new Moment(d).ToString(),
        OneOrMore some => some.ToString(),
        IFormattable f => f.ToString(null, CultureInfo.InvariantCulture),
        IEnumerable<string> many => string.Join(',', many),
        _ => value.ToString() ?? "",
    };

    private async Task<Answer> AskAsync(string address, string path, IReadOnlyDictionary<string, object?> parameters, CancellationToken cancel)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, address);
        request.Headers.TryAddWithoutValidation("X-API-Key", _key);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        request.Headers.TryAddWithoutValidation("User-Agent", $"apihorseracing-csharp/{Version} dotnet/{Environment.Version}");
        using var stop = CancellationTokenSource.CreateLinkedTokenSource(cancel);
        stop.CancelAfter(_options.Timeout);
        HttpResponseMessage got;
        byte[] body;
        try
        {
            got = await _http.SendAsync(request, HttpCompletionOption.ResponseContentRead, stop.Token).ConfigureAwait(false);
            body = await got.Content.ReadAsByteArrayAsync(stop.Token).ConfigureAwait(false);
        }
        catch (OperationCanceledException e) when (!cancel.IsCancellationRequested)
        {
            throw new NoAnswerException($"No answer from the Horse Racing API within {_options.Timeout.TotalSeconds.ToString(CultureInfo.InvariantCulture)} seconds.", e);
        }
        catch (Exception e) when (e is HttpRequestException or IOException)
        {
            throw new NoAnswerException($"Could not reach the Horse Racing API: {e.Message}", e);
        }
        using (got)
        {
            _limits = new Limits(got.Headers);
            JsonElement? whole = null;
            try
            {
                using var read = JsonDocument.Parse(body);
                whole = read.RootElement.Clone();
            }
            catch (JsonException)
            {
                // Dealt with below: an answer that is not JSON is an error whatever its status.
            }
            if (!got.IsSuccessStatusCode)
            {
                throw ApiException.From(got, whole);
            }
            if (whole is not { ValueKind: JsonValueKind.Object } answer || !answer.TryGetProperty("data", out var data))
            {
                throw new ApiException($"The API sent an answer this client could not read (HTTP {(int)got.StatusCode}).", (int)got.StatusCode, "bad_answer");
            }
            return new Answer(this, path, parameters, data, new Row(answer).Part("meta"), got.Headers);
        }
    }

    /// <summary>How long to wait before another try, or null. There is none for spent calls, a bad request or a missing plan.</summary>
    private TimeSpan? WaitAfter(HorseRacingException e, int attempt)
    {
        if (attempt >= _options.MaxRetries || e is QuotaExceededException || e is not (RateLimitException or ServerException or NoAnswerException))
        {
            return null;
        }
        if (e is ApiException { RetryAfter: { } asked })
        {
            return asked <= _options.MaxRetryDelay ? asked : null;
        }
        var wait = TimeSpan.FromMilliseconds(500 * Math.Pow(2, attempt) * (1 + Random.Shared.NextDouble() / 4));
        return wait <= _options.MaxRetryDelay ? wait : _options.MaxRetryDelay;
    }

    [GeneratedRegex(@"\{(\w+)\}")]
    private static partial Regex Braces();
}

/// <summary>A day in a parameter. Text such as <c>2026-01-31</c>, a <see cref="DateOnly"/> and a <see cref="DateTime"/> all turn into one by themselves.</summary>
public readonly struct Day
{
    private readonly string? _text;

    /// <summary>A day as the API writes it, such as 2026-01-31.</summary>
    public Day(string text) => _text = text;

    /// <summary>A day of the calendar.</summary>
    public Day(DateOnly day) => _text = day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    /// <summary>The day of a moment, in the time zone it is given in.</summary>
    public Day(DateTime moment) : this(DateOnly.FromDateTime(moment)) { }

    /// <summary>From text such as 2026-01-31.</summary>
    public static implicit operator Day(string text) => new(text);

    /// <summary>From a day of the calendar.</summary>
    public static implicit operator Day(DateOnly day) => new(day);

    /// <summary>From a moment.</summary>
    public static implicit operator Day(DateTime moment) => new(moment);

    /// <summary>As the API reads it.</summary>
    public override string ToString() => _text ?? "";
}

/// <summary>A moment in a parameter. Text such as <c>2026-01-31T19:00:00Z</c>, a <see cref="DateTimeOffset"/>, a <see cref="DateTime"/> and a <see cref="DateOnly"/>, which is its midnight in UTC, all turn into one by themselves.</summary>
public readonly struct Moment
{
    private readonly string? _text;

    /// <summary>A moment as the API writes it, such as 2026-01-31T19:00:00Z.</summary>
    public Moment(string text) => _text = text;

    /// <summary>A moment in any time zone. It is sent in UTC.</summary>
    public Moment(DateTimeOffset moment) => _text = moment.UtcDateTime.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture);

    /// <summary>From text such as 2026-01-31T19:00:00Z.</summary>
    public static implicit operator Moment(string text) => new(text);

    /// <summary>From a moment in any time zone.</summary>
    public static implicit operator Moment(DateTimeOffset moment) => new(moment);

    /// <summary>From a moment. One that does not say its zone counts as this computer's own time.</summary>
    public static implicit operator Moment(DateTime moment) => new(new DateTimeOffset(moment));

    /// <summary>From midnight in UTC.</summary>
    public static implicit operator Moment(DateOnly day) => new(new Day(day).ToString());

    /// <summary>As the API reads it.</summary>
    public override string ToString() => _text ?? "";
}

/// <summary>One word or several, for a parameter that takes both: <c>"SE"</c> or <c>["SE", "NO"]</c>.</summary>
[System.Runtime.CompilerServices.CollectionBuilder(typeof(OneOrMore), nameof(From))]
public readonly struct OneOrMore : IEnumerable<string>
{
    private readonly string[]? _all;

    private OneOrMore(string[] all) => _all = all;

    /// <summary>From several words.</summary>
    public static OneOrMore From(ReadOnlySpan<string> all) => new(all.ToArray());

    /// <summary>From one word, or several with commas between them.</summary>
    public static implicit operator OneOrMore(string one) => new([one]);

    /// <summary>From several words.</summary>
    public static implicit operator OneOrMore(string[] all) => new(all);

    /// <summary>From several words.</summary>
    public static implicit operator OneOrMore(List<string> all) => new([.. all]);

    /// <summary>The words one by one.</summary>
    public IEnumerator<string> GetEnumerator() => (_all ?? []).AsEnumerable().GetEnumerator();

    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();

    /// <summary>As the API reads it, with commas between.</summary>
    public override string ToString() => string.Join(',', _all ?? []);
}

/// <summary>What an answer said about your limits. A figure the API did not give is null.</summary>
public sealed class Limits
{
    internal Limits(HttpResponseHeaders? headers)
    {
        int? Read(string name) => headers is not null && headers.TryGetValues(name, out var v) && int.TryParse(v.FirstOrDefault(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var n) ? n : null;
        PerMinute = Read("x-ratelimit-limit");
        Remaining = Read("x-ratelimit-remaining");
        Reset = Read("x-ratelimit-reset");
        QuotaRemaining = Read("x-quota-remaining");
    }

    /// <summary>Calls a minute on your plan.</summary>
    public int? PerMinute { get; }

    /// <summary>Calls left this minute.</summary>
    public int? Remaining { get; }

    /// <summary>When the minute starts again, as the API sent it.</summary>
    public int? Reset { get; }

    /// <summary>Calls left of those the plan includes.</summary>
    public int? QuotaRemaining { get; }

    /// <summary>All of them in one line.</summary>
    public override string ToString() => $"PerMinute {PerMinute?.ToString() ?? "unknown"}, Remaining {Remaining?.ToString() ?? "unknown"}, Reset {Reset?.ToString() ?? "unknown"}, QuotaRemaining {QuotaRemaining?.ToString() ?? "unknown"}";
}
