namespace HorseRacing;

/// <summary>The races of a day that has been run.</summary>
public sealed class ResultsCalls
{
    private readonly HorseRacingClient _client;

    internal ResultsCalls(HorseRacingClient client) => _client = client;

    /// <summary><c>GET /v1/results/yesterday</c>: every race run yesterday, at each course's own day, grouped into meetings. Plan: Free.</summary>
    /// <param name="region">One or more countries, such as "GB" or ["GB", "IRE"]. Reference.CountriesAsync() lists the codes.</param>
    /// <param name="courseId">A course id, such as cr_D1XAJ2.</param>
    /// <param name="runType">Only this kind of race, such as Flat, Hurdle, Chase or NH Flat, or several. The values are those of /v1/reference.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> YesterdayAsync(OneOrMore? region = null, string? courseId = null, string? runType = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/results/yesterday", new Dictionary<string, object?> { ["region"] = region, ["course_id"] = courseId, ["run_type"] = runType }, cancel);

    /// <summary><c>GET /v1/results/latest</c>: the races settled most recently, newest first. Plan: Free.</summary>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> LatestAsync(int? limit = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/results/latest", new Dictionary<string, object?> { ["limit"] = limit }, cancel);

    /// <summary><c>GET /v1/results/{date}</c>: the races run on a day, grouped into meetings. Plan: Free.</summary>
    /// <param name="date">A day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="region">One or more countries, such as "GB" or ["GB", "IRE"]. Reference.CountriesAsync() lists the codes.</param>
    /// <param name="courseId">A course id, such as cr_D1XAJ2.</param>
    /// <param name="runType">Only this kind of race, such as Flat, Hurdle, Chase or NH Flat, or several. The values are those of /v1/reference.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> DayAsync(Day date, OneOrMore? region = null, string? courseId = null, string? runType = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/results/{date}", new Dictionary<string, object?> { ["date"] = date, ["region"] = region, ["course_id"] = courseId, ["run_type"] = runType }, cancel);
}

/// <summary>Races, their runners, and what is known about them.</summary>
public sealed class RacesCalls
{
    private readonly HorseRacingClient _client;

    internal RacesCalls(HorseRacingClient client) => _client = client;

    /// <summary><c>GET /v1/races/search</c>: races by date, country, course, type, going, class, distance or field size. Plan: Paid.</summary>
    /// <param name="dateFrom">The first day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="dateTo">The last day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="region">One or more countries, such as "GB" or ["GB", "IRE"]. Reference.CountriesAsync() lists the codes.</param>
    /// <param name="courseId">A course id, such as cr_D1XAJ2.</param>
    /// <param name="runType">Flat, Hurdle, Chase or NH Flat. Reference.ValuesAsync() lists the values.</param>
    /// <param name="class">Race class. Published in Britain and largely absent elsewhere.</param>
    /// <param name="going">Exact match on the going as published. Reference.ValuesAsync() lists the values.</param>
    /// <param name="surface">Turf, Dirt, Polytrack and so on.</param>
    /// <param name="distance">Races at this distance, such as 5f, 2m4f, 2m4f110y or 2400m. Courses publish the measured length, so it finds races within 55 yards either side: 2m4f finds 2m 4f 8y. Three figures or more before the m are metres, and 200m counts as one furlong.</param>
    /// <param name="minDistance">This distance or further, in the same form, such as 3m.</param>
    /// <param name="maxDistance">This distance or shorter, in the same form, such as 6f.</param>
    /// <param name="distanceBand">Sprint (under 7f), mile (7f to under 1m 1f), middle (1m 1f to under 1m 6f) or staying (1m 6f and over). The same bands as a horse's form.</param>
    /// <param name="handicap">True for handicaps only, false for other races.</param>
    /// <param name="minRunners">Smallest field to include.</param>
    /// <param name="maxRunners">Largest field to include.</param>
    /// <param name="resultAvailable">True for races already run, false for those still to come.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="cursor">Meta.Text("next_cursor") of the last answer.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> SearchAsync(Day? dateFrom = null, Day? dateTo = null, OneOrMore? region = null, string? courseId = null, string? runType = null, string? @class = null, string? going = null, string? surface = null, string? distance = null, string? minDistance = null, string? maxDistance = null, string? distanceBand = null, bool? handicap = null, int? minRunners = null, int? maxRunners = null, bool? resultAvailable = null, int? limit = null, string? cursor = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/races/search", new Dictionary<string, object?> { ["date_from"] = dateFrom, ["date_to"] = dateTo, ["region"] = region, ["course_id"] = courseId, ["run_type"] = runType, ["class"] = @class, ["going"] = going, ["surface"] = surface, ["distance"] = distance, ["min_distance"] = minDistance, ["max_distance"] = maxDistance, ["distance_band"] = distanceBand, ["handicap"] = handicap, ["min_runners"] = minRunners, ["max_runners"] = maxRunners, ["result_available"] = resultAvailable, ["limit"] = limit, ["cursor"] = cursor }, cancel);

    /// <summary><c>GET /v1/races/{race_id}</c>: one race in full: the conditions and every runner with its position, jockey, trainer and weight. Plan: Free.</summary>
    /// <param name="raceId">A race id, such as rc_3158DA0.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> GetAsync(string raceId, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/races/{race_id}", new Dictionary<string, object?> { ["race_id"] = raceId }, cancel);

    /// <summary><c>GET /v1/races/{race_id}/runners</c>: only the runners of one race. Plan: Free.</summary>
    /// <param name="raceId">A race id, such as rc_3158DA0.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> RunnersAsync(string raceId, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/races/{race_id}/runners", new Dictionary<string, object?> { ["race_id"] = raceId }, cancel);

    /// <summary><c>GET /v1/races/{race_id}/result</c>: the finishing order of one race, with those that did not finish, times, weather and prize money. Plan: Free.</summary>
    /// <param name="raceId">A race id, such as rc_3158DA0.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> ResultAsync(string raceId, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/races/{race_id}/result", new Dictionary<string, object?> { ["race_id"] = raceId }, cancel);

    /// <summary><c>GET /v1/races/{race_id}/analysis</c>: one race in context: what its course and distance usually produce. Plan: Paid.</summary>
    /// <param name="raceId">A race id, such as rc_3158DA0.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> AnalysisAsync(string raceId, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/races/{race_id}/analysis", new Dictionary<string, object?> { ["race_id"] = raceId }, cancel);

    /// <summary><c>GET /v1/races/{race_id}/runner-stats</c>: for every runner of a race: how its trainer does overall, lately, at the course and with the jockey, and how its draw does. Only racing before that day counts. Plan: Analyst.</summary>
    /// <param name="raceId">A race id, such as rc_3158DA0.</param>
    /// <param name="months">How many months of racing to read, 1 to 240, counted back from asOf. 12 when left out.</param>
    /// <param name="recentDays">How many days count as recent, 1 to 90, up to and including as_of. Defaults to 14.</param>
    /// <param name="asOf">The last day to count, YYYY-MM-DD. Defaults to the day before the race and cannot be later than that.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> RunnerStatsAsync(string raceId, int? months = null, int? recentDays = null, Day? asOf = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/races/{race_id}/runner-stats", new Dictionary<string, object?> { ["race_id"] = raceId, ["months"] = months, ["recent_days"] = recentDays, ["as_of"] = asOf }, cancel);

    /// <summary><c>GET /v1/races/{race_id}/market</c>: the starting price of every runner in a race, and how it moved before the start. Plan: Paid.</summary>
    /// <param name="raceId">A race id, such as rc_3158DA0.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> MarketAsync(string raceId, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/races/{race_id}/market", new Dictionary<string, object?> { ["race_id"] = raceId }, cancel);

    /// <summary><c>GET /v1/races/{race_id}/dividends</c>: the dividends and prize money of a race, where they were published. Plan: Paid.</summary>
    /// <param name="raceId">A race id, such as rc_3158DA0.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> DividendsAsync(string raceId, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/races/{race_id}/dividends", new Dictionary<string, object?> { ["race_id"] = raceId }, cancel);
}

/// <summary>Races to come, and what changed on them.</summary>
public sealed class RacecardsCalls
{
    private readonly HorseRacingClient _client;

    internal RacecardsCalls(HorseRacingClient client) => _client = client;

    /// <summary><c>GET /v1/racecards/today</c>: every meeting and race of today, grouped by course. Plan: Live.</summary>
    /// <param name="region">One or more countries, such as "GB" or ["GB", "IRE"]. Reference.CountriesAsync() lists the codes.</param>
    /// <param name="courseId">A course id, such as cr_D1XAJ2.</param>
    /// <param name="runType">Only this kind of race, such as Flat, Hurdle, Chase or NH Flat, or several. The values are those of /v1/reference.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> TodayAsync(OneOrMore? region = null, string? courseId = null, string? runType = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/racecards/today", new Dictionary<string, object?> { ["region"] = region, ["course_id"] = courseId, ["run_type"] = runType }, cancel);

    /// <summary><c>GET /v1/racecards/upcoming</c>: races of the next few days. Name horses, trainers, jockeys or owners to get only their runners. Plan: Live.</summary>
    /// <param name="days">How many days to read, 1 to 7, today included. Defaults to 3, or to 7 for a list of runners.</param>
    /// <param name="horseId">One or more horse ids, up to 50, for their runners only.</param>
    /// <param name="trainerId">One or more trainer ids, up to 50, for their runners only.</param>
    /// <param name="jockeyId">One or more jockey ids, up to 50, for their runners only.</param>
    /// <param name="ownerId">One or more owner ids, up to 50, for their runners only, under every name recorded for them.</param>
    /// <param name="courseId">A course id, such as cr_D1XAJ2.</param>
    /// <param name="region">One or more countries, such as "GB" or ["GB", "IRE"]. Reference.CountriesAsync() lists the codes.</param>
    /// <param name="runType">Only this kind of race, such as Flat or Chase, or several. It narrows the list of races, not a list of runners.</param>
    /// <param name="cursor">For a list of runners: Meta.Text("next_cursor") of the last answer.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> UpcomingAsync(int? days = null, OneOrMore? horseId = null, OneOrMore? trainerId = null, OneOrMore? jockeyId = null, OneOrMore? ownerId = null, OneOrMore? courseId = null, OneOrMore? region = null, string? runType = null, string? cursor = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/racecards/upcoming", new Dictionary<string, object?> { ["days"] = days, ["horse_id"] = horseId, ["trainer_id"] = trainerId, ["jockey_id"] = jockeyId, ["owner_id"] = ownerId, ["course_id"] = courseId, ["region"] = region, ["run_type"] = runType, ["cursor"] = cursor }, cancel);

    /// <summary><c>GET /v1/racecards/{date}</c>: the full card of a day, grouped into meetings. Plan: Free.</summary>
    /// <param name="date">A day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="region">One or more countries, such as "GB" or ["GB", "IRE"]. Reference.CountriesAsync() lists the codes.</param>
    /// <param name="courseId">A course id, such as cr_D1XAJ2.</param>
    /// <param name="runType">Only this kind of race, such as Flat, Hurdle, Chase or NH Flat, or several. The values are those of /v1/reference.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> DayAsync(Day date, OneOrMore? region = null, string? courseId = null, string? runType = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/racecards/{date}", new Dictionary<string, object?> { ["date"] = date, ["region"] = region, ["course_id"] = courseId, ["run_type"] = runType }, cancel);

    /// <summary><c>GET /v1/racecards/changes</c>: every non-runner and change to a card before the start, with the time it was seen. Plan: Paid.</summary>
    /// <param name="since">Changes seen after this UTC time, as text such as 2026-01-31T19:00:00Z, a DateTimeOffset or a DateTime, up to 31 days back. The last 24 hours when left out.</param>
    /// <param name="date">A day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="raceId">A race id, such as rc_3158DA0.</param>
    /// <param name="region">One or more countries, such as "GB" or ["GB", "IRE"]. Reference.CountriesAsync() lists the codes.</param>
    /// <param name="changeType">One or more of non_runner, reinstated, runner_added, runner_removed, abandoned and changed.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="cursor">Meta.Text("next_cursor") of the last answer.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> ChangesAsync(Moment? since = null, Day? date = null, string? raceId = null, OneOrMore? region = null, OneOrMore? changeType = null, int? limit = null, string? cursor = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/racecards/changes", new Dictionary<string, object?> { ["since"] = since, ["date"] = date, ["race_id"] = raceId, ["region"] = region, ["change_type"] = changeType, ["limit"] = limit, ["cursor"] = cursor }, cancel);
}

/// <summary>Who races where, and when.</summary>
public sealed class MeetingsCalls
{
    private readonly HorseRacingClient _client;

    internal MeetingsCalls(HorseRacingClient client) => _client = client;

    /// <summary><c>GET /v1/meetings/{date}</c>: one row for each course racing on a day, with its going and number of races. Plan: Free.</summary>
    /// <param name="date">A day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> DayAsync(Day date, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/meetings/{date}", new Dictionary<string, object?> { ["date"] = date }, cancel);

    /// <summary><c>GET /v1/meetings/{meeting_id}</c>: one meeting and every race on it. Plan: Free.</summary>
    /// <param name="meetingId">A meeting id, such as mt_2Q6KN84.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> GetAsync(string meetingId, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/meetings/{meeting_id}", new Dictionary<string, object?> { ["meeting_id"] = meetingId }, cancel);

    /// <summary><c>GET /v1/meetings/calendar</c>: the fixture list: 30 days back and the week ahead, one row for each course and day. Plan: Paid.</summary>
    /// <param name="dateFrom">The first day, up to 60 days back. 30 days ago when left out.</param>
    /// <param name="dateTo">The last day. The last day with cards, about a week ahead, when left out.</param>
    /// <param name="country">One country code or several, such as GB,IRE. Reference.CountriesAsync() lists the codes.</param>
    /// <param name="courseId">A course id, such as cr_D1XAJ2.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> CalendarAsync(Day? dateFrom = null, Day? dateTo = null, string? country = null, string? courseId = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/meetings/calendar", new Dictionary<string, object?> { ["date_from"] = dateFrom, ["date_to"] = dateTo, ["country"] = country, ["course_id"] = courseId }, cancel);
}

/// <summary>Horses: career, form and pedigree.</summary>
public sealed class HorsesCalls
{
    private readonly HorseRacingClient _client;

    internal HorsesCalls(HorseRacingClient client) => _client = client;

    /// <summary><c>GET /v1/horses/search</c>: horses by name, with their career totals. Plan: Paid.</summary>
    /// <param name="q">At least two characters, matched against the name. A prefix match sorts above a match in the middle.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="cursor">Meta.Text("next_cursor") of the last answer.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> SearchAsync(string q, int? limit = null, string? cursor = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/horses/search", new Dictionary<string, object?> { ["q"] = q, ["limit"] = limit, ["cursor"] = cursor }, cancel);

    /// <summary><c>GET /v1/horses/{horse_id}</c>: a horse's career record and pedigree. Plan: Paid.</summary>
    /// <param name="horseId">A horse id, such as hs_14RMTTR.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> GetAsync(string horseId, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/horses/{horse_id}", new Dictionary<string, object?> { ["horse_id"] = horseId }, cancel);

    /// <summary><c>GET /v1/horses/{horse_id}/form</c>: a horse's runs, newest first. Plan: Paid.</summary>
    /// <param name="horseId">A horse id, such as hs_14RMTTR.</param>
    /// <param name="lastN">Only the most recent runs that match, 1 to 50: last_n=6 for the last six. It takes the place of limit.</param>
    /// <param name="from">First day, YYYY-MM-DD. date_from means the same.</param>
    /// <param name="to">Last day, YYYY-MM-DD. date_to means the same.</param>
    /// <param name="going">The going, such as Soft, or several, such as Soft,Heavy. A plain word also finds the same going with a number or a note after it: Soft finds Soft 5 and Soft (Heavy in places), but not Good to Soft.</param>
    /// <param name="distanceBand">Sprint (under 7f), mile (7f to under 1m 1f), middle (1m 1f to under 1m 6f) or staying (1m 6f and over). 200m counts as one furlong.</param>
    /// <param name="courseId">A course id, such as cr_D1XAJ2.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="cursor">Meta.Text("next_cursor") of the last answer.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> FormAsync(string horseId, int? lastN = null, Day? from = null, Day? to = null, string? going = null, string? distanceBand = null, string? courseId = null, int? limit = null, string? cursor = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/horses/{horse_id}/form", new Dictionary<string, object?> { ["horse_id"] = horseId, ["last_n"] = lastN, ["from"] = from, ["to"] = to, ["going"] = going, ["distance_band"] = distanceBand, ["course_id"] = courseId, ["limit"] = limit, ["cursor"] = cursor }, cancel);

    /// <summary><c>GET /v1/horses/{horse_id}/pedigree</c>: a horse's sire, dam and dam's sire, and others by the same sire. Plan: Paid.</summary>
    /// <param name="horseId">A horse id, such as hs_14RMTTR.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> PedigreeAsync(string horseId, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/horses/{horse_id}/pedigree", new Dictionary<string, object?> { ["horse_id"] = horseId }, cancel);

    /// <summary><c>GET /v1/horses/compare</c>: every race two to six horses have run in together, and who finished ahead. Plan: Paid.</summary>
    /// <param name="ids">Two to six horse ids.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> CompareAsync(OneOrMore ids, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/horses/compare", new Dictionary<string, object?> { ["ids"] = ids }, cancel);

    /// <summary><c>GET /v1/horses/{horse_id}/stats</c>: a horse's record, whole or split by course, going, distance, jockey and more. Plan: Analyst.</summary>
    /// <param name="horseId">A horse id, such as hs_14RMTTR.</param>
    /// <param name="by">A breakdown dimension: course, region, run_type, distance, going, surface, class, year, month, draw, field_size, layoff, sp_band, trainer, jockey, owner or sire. Omit for the overall block.</param>
    /// <param name="minRuns">Drop breakdown rows with fewer runs than this. Defaults to 1.</param>
    /// <param name="months">The last so many months, 1 to 240, instead of dates.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> StatsAsync(string horseId, string? by = null, int? minRuns = null, int? months = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/horses/{horse_id}/stats", new Dictionary<string, object?> { ["horse_id"] = horseId, ["by"] = by, ["min_runs"] = minRuns, ["months"] = months }, cancel);

    /// <summary><c>GET /v1/horses/{horse_id}/trend</c>: each run measured against what was expected of the horse, with a rolling average. Plan: Analyst.</summary>
    /// <param name="horseId">A horse id, such as hs_14RMTTR.</param>
    /// <param name="window">Runs per rolling window, 3 to 20. Defaults to 6. rolling on each run is the average of above_market over that many runs, and the summary covers the last window.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> TrendAsync(string horseId, int? window = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/horses/{horse_id}/trend", new Dictionary<string, object?> { ["horse_id"] = horseId, ["window"] = window }, cancel);

    /// <summary><c>GET /v1/horses/{horse_id}/layoff</c>: how a horse runs by the days since its last run. Plan: Analyst.</summary>
    /// <param name="horseId">A horse id, such as hs_14RMTTR.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> LayoffAsync(string horseId, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/horses/{horse_id}/layoff", new Dictionary<string, object?> { ["horse_id"] = horseId }, cancel);
}

/// <summary>Trainers: their record, their runners, and whom they win with.</summary>
public sealed class TrainersCalls
{
    private readonly HorseRacingClient _client;

    internal TrainersCalls(HorseRacingClient client) => _client = client;

    /// <summary><c>GET /v1/trainers/search</c>: trainers by name. Plan: Paid.</summary>
    /// <param name="q">At least two characters, matched against the name. A prefix match sorts above a match in the middle.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="cursor">Meta.Text("next_cursor") of the last answer.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> SearchAsync(string q, int? limit = null, string? cursor = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/trainers/search", new Dictionary<string, object?> { ["q"] = q, ["limit"] = limit, ["cursor"] = cursor }, cancel);

    /// <summary><c>GET /v1/trainers/{trainer_id}</c>: a trainer's runs, wins and number of horses. Plan: Paid.</summary>
    /// <param name="trainerId">A trainer id, such as tr_E25224.</param>
    /// <param name="dateFrom">The first day, as text such as 2026-01-31, a DateOnly or a DateTime. The last twelve months are read when no dates are given.</param>
    /// <param name="dateTo">The last day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="months">The last so many months, 1 to 240, instead of dates.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> GetAsync(string trainerId, Day? dateFrom = null, Day? dateTo = null, int? months = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/trainers/{trainer_id}", new Dictionary<string, object?> { ["trainer_id"] = trainerId, ["date_from"] = dateFrom, ["date_to"] = dateTo, ["months"] = months }, cancel);

    /// <summary><c>GET /v1/trainers/{trainer_id}/form</c>: a trainer's runners, newest first. Plan: Paid.</summary>
    /// <param name="trainerId">A trainer id, such as tr_E25224.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="cursor">Meta.Text("next_cursor") of the last answer.</param>
    /// <param name="dateFrom">The first day, as text such as 2026-01-31, a DateOnly or a DateTime. The last twelve months are read when no dates are given.</param>
    /// <param name="dateTo">The last day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="months">The last so many months, 1 to 240, instead of dates.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> FormAsync(string trainerId, int? limit = null, string? cursor = null, Day? dateFrom = null, Day? dateTo = null, int? months = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/trainers/{trainer_id}/form", new Dictionary<string, object?> { ["trainer_id"] = trainerId, ["limit"] = limit, ["cursor"] = cursor, ["date_from"] = dateFrom, ["date_to"] = dateTo, ["months"] = months }, cancel);

    /// <summary><c>GET /v1/trainers/{trainer_id}/stats</c>: a trainer's record, whole or split by course, going, distance, jockey and more. Plan: Analyst.</summary>
    /// <param name="trainerId">A trainer id, such as tr_E25224.</param>
    /// <param name="by">A breakdown dimension: course, region, run_type, distance, going, surface, class, year, month, draw, field_size, layoff, sp_band, jockey, owner or sire. Omit for the overall block.</param>
    /// <param name="minRuns">Drop breakdown rows with fewer runs than this. Defaults to 1, but 30 is a more useful floor for anything you intend to act on.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="order">Runs, wins or profit, largest first, or dim for the order of the names. runs when left out.</param>
    /// <param name="dateFrom">The first day, as text such as 2026-01-31, a DateOnly or a DateTime. The last twelve months are read when no dates are given.</param>
    /// <param name="dateTo">The last day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="months">The last so many months, 1 to 240, instead of dates.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> StatsAsync(string trainerId, string? by = null, int? minRuns = null, int? limit = null, string? order = null, Day? dateFrom = null, Day? dateTo = null, int? months = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/trainers/{trainer_id}/stats", new Dictionary<string, object?> { ["trainer_id"] = trainerId, ["by"] = by, ["min_runs"] = minRuns, ["limit"] = limit, ["order"] = order, ["date_from"] = dateFrom, ["date_to"] = dateTo, ["months"] = months }, cancel);

    /// <summary><c>GET /v1/trainers/{trainer_id}/courses</c>: a trainer's record at each course. Plan: Analyst.</summary>
    /// <param name="trainerId">A trainer id, such as tr_E25224.</param>
    /// <param name="minRuns">Drop courses with fewer runs than this. Defaults to 1.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="order">Runs, wins or profit, largest first, or dim for the order of the names. runs when left out.</param>
    /// <param name="dateFrom">The first day, as text such as 2026-01-31, a DateOnly or a DateTime. The last twelve months are read when no dates are given.</param>
    /// <param name="dateTo">The last day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="months">The last so many months, 1 to 240, instead of dates.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> CoursesAsync(string trainerId, int? minRuns = null, int? limit = null, string? order = null, Day? dateFrom = null, Day? dateTo = null, int? months = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/trainers/{trainer_id}/courses", new Dictionary<string, object?> { ["trainer_id"] = trainerId, ["min_runs"] = minRuns, ["limit"] = limit, ["order"] = order, ["date_from"] = dateFrom, ["date_to"] = dateTo, ["months"] = months }, cancel);

    /// <summary><c>GET /v1/trainers/{trainer_id}/jockeys</c>: a trainer's record with each jockey. Plan: Analyst.</summary>
    /// <param name="trainerId">A trainer id, such as tr_E25224.</param>
    /// <param name="minRuns">Drop riders with fewer rides than this. Defaults to 1.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="order">Runs, wins or profit, largest first, or dim for the order of the names. runs when left out.</param>
    /// <param name="dateFrom">The first day, as text such as 2026-01-31, a DateOnly or a DateTime. The last twelve months are read when no dates are given.</param>
    /// <param name="dateTo">The last day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="months">The last so many months, 1 to 240, instead of dates.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> JockeysAsync(string trainerId, int? minRuns = null, int? limit = null, string? order = null, Day? dateFrom = null, Day? dateTo = null, int? months = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/trainers/{trainer_id}/jockeys", new Dictionary<string, object?> { ["trainer_id"] = trainerId, ["min_runs"] = minRuns, ["limit"] = limit, ["order"] = order, ["date_from"] = dateFrom, ["date_to"] = dateTo, ["months"] = months }, cancel);

    /// <summary><c>GET /v1/trainers/{trainer_id}/owners</c>: a trainer's record for each owner. Plan: Analyst.</summary>
    /// <param name="trainerId">A trainer id, such as tr_E25224.</param>
    /// <param name="minRuns">Drop owners with fewer runners than this. Defaults to 1.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="order">Runs, wins or profit, largest first, or dim for the order of the names. runs when left out.</param>
    /// <param name="dateFrom">The first day, as text such as 2026-01-31, a DateOnly or a DateTime. The last twelve months are read when no dates are given.</param>
    /// <param name="dateTo">The last day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="months">The last so many months, 1 to 240, instead of dates.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> OwnersAsync(string trainerId, int? minRuns = null, int? limit = null, string? order = null, Day? dateFrom = null, Day? dateTo = null, int? months = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/trainers/{trainer_id}/owners", new Dictionary<string, object?> { ["trainer_id"] = trainerId, ["min_runs"] = minRuns, ["limit"] = limit, ["order"] = order, ["date_from"] = dateFrom, ["date_to"] = dateTo, ["months"] = months }, cancel);
}

/// <summary>Jockeys: their record and rides.</summary>
public sealed class JockeysCalls
{
    private readonly HorseRacingClient _client;

    internal JockeysCalls(HorseRacingClient client) => _client = client;

    /// <summary><c>GET /v1/jockeys/search</c>: jockeys by name. Plan: Paid.</summary>
    /// <param name="q">At least two characters, matched against the name.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="cursor">Meta.Text("next_cursor") of the last answer.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> SearchAsync(string q, int? limit = null, string? cursor = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/jockeys/search", new Dictionary<string, object?> { ["q"] = q, ["limit"] = limit, ["cursor"] = cursor }, cancel);

    /// <summary><c>GET /v1/jockeys/{jockey_id}</c>: a jockey's rides, wins and number of horses. Plan: Paid.</summary>
    /// <param name="jockeyId">A jockey id, such as jk_WZ2K1F.</param>
    /// <param name="dateFrom">The first day, as text such as 2026-01-31, a DateOnly or a DateTime. The last twelve months are read when no dates are given.</param>
    /// <param name="dateTo">The last day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="months">The last so many months, 1 to 240, instead of dates.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> GetAsync(string jockeyId, Day? dateFrom = null, Day? dateTo = null, int? months = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/jockeys/{jockey_id}", new Dictionary<string, object?> { ["jockey_id"] = jockeyId, ["date_from"] = dateFrom, ["date_to"] = dateTo, ["months"] = months }, cancel);

    /// <summary><c>GET /v1/jockeys/{jockey_id}/form</c>: a jockey's rides, newest first. Plan: Paid.</summary>
    /// <param name="jockeyId">A jockey id, such as jk_WZ2K1F.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="cursor">Meta.Text("next_cursor") of the last answer.</param>
    /// <param name="dateFrom">The first day, as text such as 2026-01-31, a DateOnly or a DateTime. The last twelve months are read when no dates are given.</param>
    /// <param name="dateTo">The last day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="months">The last so many months, 1 to 240, instead of dates.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> FormAsync(string jockeyId, int? limit = null, string? cursor = null, Day? dateFrom = null, Day? dateTo = null, int? months = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/jockeys/{jockey_id}/form", new Dictionary<string, object?> { ["jockey_id"] = jockeyId, ["limit"] = limit, ["cursor"] = cursor, ["date_from"] = dateFrom, ["date_to"] = dateTo, ["months"] = months }, cancel);

    /// <summary><c>GET /v1/jockeys/{jockey_id}/stats</c>: a jockey's record, whole or split by course, going, distance, trainer and more. Plan: Analyst.</summary>
    /// <param name="jockeyId">A jockey id, such as jk_WZ2K1F.</param>
    /// <param name="by">A breakdown dimension: course, region, run_type, distance, going, surface, class, year, month, draw, field_size, layoff, sp_band, trainer, owner or sire. Omit for the overall block.</param>
    /// <param name="minRuns">Drop breakdown rows with fewer rides than this. Defaults to 1; 30 is a more useful floor for anything you intend to act on.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="order">Runs, wins or profit, largest first, or dim for the order of the names. runs when left out.</param>
    /// <param name="dateFrom">The first day, as text such as 2026-01-31, a DateOnly or a DateTime. The last twelve months are read when no dates are given.</param>
    /// <param name="dateTo">The last day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="months">The last so many months, 1 to 240, instead of dates.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> StatsAsync(string jockeyId, string? by = null, int? minRuns = null, int? limit = null, string? order = null, Day? dateFrom = null, Day? dateTo = null, int? months = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/jockeys/{jockey_id}/stats", new Dictionary<string, object?> { ["jockey_id"] = jockeyId, ["by"] = by, ["min_runs"] = minRuns, ["limit"] = limit, ["order"] = order, ["date_from"] = dateFrom, ["date_to"] = dateTo, ["months"] = months }, cancel);

    /// <summary><c>GET /v1/jockeys/{jockey_id}/trainers</c>: a jockey's record for each trainer. Plan: Analyst.</summary>
    /// <param name="jockeyId">A jockey id, such as jk_WZ2K1F.</param>
    /// <param name="minRuns">Drop yards with fewer rides than this. Defaults to 1.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="order">Runs, wins or profit, largest first, or dim for the order of the names. runs when left out.</param>
    /// <param name="dateFrom">The first day, as text such as 2026-01-31, a DateOnly or a DateTime. The last twelve months are read when no dates are given.</param>
    /// <param name="dateTo">The last day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="months">The last so many months, 1 to 240, instead of dates.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> TrainersAsync(string jockeyId, int? minRuns = null, int? limit = null, string? order = null, Day? dateFrom = null, Day? dateTo = null, int? months = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/jockeys/{jockey_id}/trainers", new Dictionary<string, object?> { ["jockey_id"] = jockeyId, ["min_runs"] = minRuns, ["limit"] = limit, ["order"] = order, ["date_from"] = dateFrom, ["date_to"] = dateTo, ["months"] = months }, cancel);
}

/// <summary>Owners, under every name they have raced.</summary>
public sealed class OwnersCalls
{
    private readonly HorseRacingClient _client;

    internal OwnersCalls(HorseRacingClient client) => _client = client;

    /// <summary><c>GET /v1/owners/search</c>: owners by name. Plan: Paid.</summary>
    /// <param name="q">At least two characters, matched against the name as published.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="cursor">Meta.Text("next_cursor") of the last answer.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> SearchAsync(string q, int? limit = null, string? cursor = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/owners/search", new Dictionary<string, object?> { ["q"] = q, ["limit"] = limit, ["cursor"] = cursor }, cancel);

    /// <summary><c>GET /v1/owners/{owner_id}</c>: an owner's runs, wins and horses. Plan: Paid.</summary>
    /// <param name="ownerId">An owner id, such as ow_1NWPCB4.</param>
    /// <param name="names">All counts every name this owner has raced under together.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> GetAsync(string ownerId, string? names = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/owners/{owner_id}", new Dictionary<string, object?> { ["owner_id"] = ownerId, ["names"] = names }, cancel);

    /// <summary><c>GET /v1/owners/{owner_id}/form</c>: an owner's runs, newest first, with the horse, trainer and jockey. Plan: Paid.</summary>
    /// <param name="ownerId">An owner id, such as ow_1NWPCB4.</param>
    /// <param name="lastN">Only the most recent runs that match, 1 to 50: last_n=10 for the last ten. It takes the place of limit.</param>
    /// <param name="from">First day, YYYY-MM-DD. With no dates the last twelve months are read. date_from means the same.</param>
    /// <param name="to">Last day, YYYY-MM-DD. date_to means the same.</param>
    /// <param name="courseId">A course id, such as cr_D1XAJ2.</param>
    /// <param name="runType">Only this kind of race, such as Flat, Hurdle or Chase. Reference.ValuesAsync() lists the values.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="cursor">Meta.Text("next_cursor") of the last answer.</param>
    /// <param name="names">All counts every name this owner has raced under together.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> FormAsync(string ownerId, int? lastN = null, Day? from = null, Day? to = null, string? courseId = null, string? runType = null, int? limit = null, string? cursor = null, string? names = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/owners/{owner_id}/form", new Dictionary<string, object?> { ["owner_id"] = ownerId, ["last_n"] = lastN, ["from"] = from, ["to"] = to, ["course_id"] = courseId, ["run_type"] = runType, ["limit"] = limit, ["cursor"] = cursor, ["names"] = names }, cancel);

    /// <summary><c>GET /v1/owners/{owner_id}/aliases</c>: every name an owner has raced under, with its first and last day and number of runs. Plan: Paid.</summary>
    /// <param name="ownerId">An owner id, such as ow_1NWPCB4.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> AliasesAsync(string ownerId, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/owners/{owner_id}/aliases", new Dictionary<string, object?> { ["owner_id"] = ownerId }, cancel);

    /// <summary><c>GET /v1/owners/{owner_id}/stats</c>: an owner's record, whole or split by course, going, distance and more. Plan: Analyst.</summary>
    /// <param name="ownerId">An owner id, such as ow_1NWPCB4.</param>
    /// <param name="names">All counts every name this owner has raced under together.</param>
    /// <param name="by">A breakdown dimension: course, region, run_type, distance, going, surface, class, year, month, draw, field_size, layoff, sp_band, trainer, jockey or sire.</param>
    /// <param name="minRuns">Drop breakdown rows with fewer runners than this. Defaults to 1.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="order">Runs, wins or profit, largest first, or dim for the order of the names. runs when left out.</param>
    /// <param name="dateFrom">The first day, as text such as 2026-01-31, a DateOnly or a DateTime. The last twelve months are read when no dates are given.</param>
    /// <param name="dateTo">The last day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="months">The last so many months, 1 to 240, instead of dates.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> StatsAsync(string ownerId, string? names = null, string? by = null, int? minRuns = null, int? limit = null, string? order = null, Day? dateFrom = null, Day? dateTo = null, int? months = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/owners/{owner_id}/stats", new Dictionary<string, object?> { ["owner_id"] = ownerId, ["names"] = names, ["by"] = by, ["min_runs"] = minRuns, ["limit"] = limit, ["order"] = order, ["date_from"] = dateFrom, ["date_to"] = dateTo, ["months"] = months }, cancel);

    /// <summary><c>GET /v1/owners/{owner_id}/courses</c>: an owner's record at each course. Plan: Analyst.</summary>
    /// <param name="ownerId">An owner id, such as ow_1NWPCB4.</param>
    /// <param name="names">All counts every name this owner has raced under together.</param>
    /// <param name="minRuns">Drop courses with fewer runners than this. Defaults to 1.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="order">Runs, wins or profit, largest first, or dim for the order of the names. runs when left out.</param>
    /// <param name="dateFrom">The first day, as text such as 2026-01-31, a DateOnly or a DateTime. The last twelve months are read when no dates are given.</param>
    /// <param name="dateTo">The last day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="months">The last so many months, 1 to 240, instead of dates.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> CoursesAsync(string ownerId, string? names = null, int? minRuns = null, int? limit = null, string? order = null, Day? dateFrom = null, Day? dateTo = null, int? months = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/owners/{owner_id}/courses", new Dictionary<string, object?> { ["owner_id"] = ownerId, ["names"] = names, ["min_runs"] = minRuns, ["limit"] = limit, ["order"] = order, ["date_from"] = dateFrom, ["date_to"] = dateTo, ["months"] = months }, cancel);

    /// <summary><c>GET /v1/owners/{owner_id}/jockeys</c>: an owner's record with each jockey. Plan: Analyst.</summary>
    /// <param name="ownerId">An owner id, such as ow_1NWPCB4.</param>
    /// <param name="names">All counts every name this owner has raced under together.</param>
    /// <param name="minRuns">Drop riders with fewer rides than this. Defaults to 1.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="order">Runs, wins or profit, largest first, or dim for the order of the names. runs when left out.</param>
    /// <param name="dateFrom">The first day, as text such as 2026-01-31, a DateOnly or a DateTime. The last twelve months are read when no dates are given.</param>
    /// <param name="dateTo">The last day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="months">The last so many months, 1 to 240, instead of dates.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> JockeysAsync(string ownerId, string? names = null, int? minRuns = null, int? limit = null, string? order = null, Day? dateFrom = null, Day? dateTo = null, int? months = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/owners/{owner_id}/jockeys", new Dictionary<string, object?> { ["owner_id"] = ownerId, ["names"] = names, ["min_runs"] = minRuns, ["limit"] = limit, ["order"] = order, ["date_from"] = dateFrom, ["date_to"] = dateTo, ["months"] = months }, cancel);
}

/// <summary>Courses, and what a course does to a race.</summary>
public sealed class CoursesCalls
{
    private readonly HorseRacingClient _client;

    internal CoursesCalls(HorseRacingClient client) => _client = client;

    /// <summary><c>GET /v1/courses</c>: every course, with its first and last meeting and number of races. Plan: Free.</summary>
    /// <param name="region">One or more countries, such as "GB" or ["GB", "IRE"]. Reference.CountriesAsync() lists the codes.</param>
    /// <param name="country">A country code finer than region: Scot and Wale are both within GB.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> ListAsync(OneOrMore? region = null, string? country = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/courses", new Dictionary<string, object?> { ["region"] = region, ["country"] = country }, cancel);

    /// <summary><c>GET /v1/courses/{course_id}</c>: one course: the types of race, surfaces and distances run there. Plan: Free.</summary>
    /// <param name="courseId">A course id, such as cr_D1XAJ2.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> GetAsync(string courseId, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/courses/{course_id}", new Dictionary<string, object?> { ["course_id"] = courseId }, cancel);

    /// <summary><c>GET /v1/courses/{course_id}/draw-bias</c>: how low, middle and high stalls do at a course, for each distance. Plan: Analyst.</summary>
    /// <param name="courseId">A course id, such as cr_D1XAJ2.</param>
    /// <param name="distance">Restrict to one distance as published, e.g. 5f. Strongly recommended; omitting it averages away the effect you are looking for.</param>
    /// <param name="minRunners">Smallest field to include. 2 to 40. Defaults to 6, because a draw cannot matter in a field of four.</param>
    /// <param name="going">Restrict to one going. Draw effects on turf often depend on the ground.</param>
    /// <param name="dateFrom">The first day, as text such as 2026-01-31, a DateOnly or a DateTime. The last twelve months are read when no dates are given.</param>
    /// <param name="dateTo">The last day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="months">The last so many months, 1 to 240, instead of dates.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> DrawBiasAsync(string courseId, string? distance = null, int? minRunners = null, string? going = null, Day? dateFrom = null, Day? dateTo = null, int? months = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/courses/{course_id}/draw-bias", new Dictionary<string, object?> { ["course_id"] = courseId, ["distance"] = distance, ["min_runners"] = minRunners, ["going"] = going, ["date_from"] = dateFrom, ["date_to"] = dateTo, ["months"] = months }, cancel);

    /// <summary><c>GET /v1/courses/{course_id}/standard-times</c>: the median winning time at a course, for each distance. Plan: Analyst.</summary>
    /// <param name="courseId">A course id, such as cr_D1XAJ2.</param>
    /// <param name="runType">Restrict to one run type.</param>
    /// <param name="going">Restrict to one going. A standard time without a going is close to meaningless on turf.</param>
    /// <param name="dateFrom">The first day, as text such as 2026-01-31, a DateOnly or a DateTime. The last twelve months are read when no dates are given.</param>
    /// <param name="dateTo">The last day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="months">The last so many months, 1 to 240, instead of dates.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> StandardTimesAsync(string courseId, string? runType = null, string? going = null, Day? dateFrom = null, Day? dateTo = null, int? months = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/courses/{course_id}/standard-times", new Dictionary<string, object?> { ["course_id"] = courseId, ["run_type"] = runType, ["going"] = going, ["date_from"] = dateFrom, ["date_to"] = dateTo, ["months"] = months }, cancel);

    /// <summary><c>GET /v1/courses/{course_id}/going-record</c>: how the ground changes what wins at a course. Plan: Analyst.</summary>
    /// <param name="courseId">A course id, such as cr_D1XAJ2.</param>
    /// <param name="runType">Restrict to Flat, Hurdle, Chase or NH Flat.</param>
    /// <param name="minRuns">Drop goings with fewer runners than this. Defaults to 1.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="order">Runs, wins or profit, largest first, or dim for the order of the names. runs when left out.</param>
    /// <param name="dateFrom">The first day, as text such as 2026-01-31, a DateOnly or a DateTime. The last twelve months are read when no dates are given.</param>
    /// <param name="dateTo">The last day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="months">The last so many months, 1 to 240, instead of dates.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> GoingRecordAsync(string courseId, string? runType = null, int? minRuns = null, int? limit = null, string? order = null, Day? dateFrom = null, Day? dateTo = null, int? months = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/courses/{course_id}/going-record", new Dictionary<string, object?> { ["course_id"] = courseId, ["run_type"] = runType, ["min_runs"] = minRuns, ["limit"] = limit, ["order"] = order, ["date_from"] = dateFrom, ["date_to"] = dateTo, ["months"] = months }, cancel);

    /// <summary><c>GET /v1/courses/{course_id}/casualties</c>: how often horses fail to finish at a course, by type of race. Plan: Analyst.</summary>
    /// <param name="courseId">A course id, such as cr_D1XAJ2.</param>
    /// <param name="runType">Restrict to Hurdle, Chase or NH Flat. Casualties in flat racing are rare enough to be uninformative.</param>
    /// <param name="going">Restrict to one going.</param>
    /// <param name="dateFrom">The first day, as text such as 2026-01-31, a DateOnly or a DateTime. The last twelve months are read when no dates are given.</param>
    /// <param name="dateTo">The last day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="months">The last so many months, 1 to 240, instead of dates.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> CasualtiesAsync(string courseId, string? runType = null, string? going = null, Day? dateFrom = null, Day? dateTo = null, int? months = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/courses/{course_id}/casualties", new Dictionary<string, object?> { ["course_id"] = courseId, ["run_type"] = runType, ["going"] = going, ["date_from"] = dateFrom, ["date_to"] = dateTo, ["months"] = months }, cancel);

    /// <summary><c>GET /v1/courses/{course_id}/stats</c>: the record of everything run at a course, whole or split by distance, going, draw, trainer and more. Plan: Analyst.</summary>
    /// <param name="courseId">A course id, such as cr_D1XAJ2.</param>
    /// <param name="by">A breakdown dimension: region, run_type, distance, going, surface, class, year, month, draw, field_size, layoff, sp_band, trainer, jockey, owner or sire.</param>
    /// <param name="minRuns">Drop breakdown rows with fewer runners than this. Defaults to 1.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="order">Runs, wins or profit, largest first, or dim for the order of the names. runs when left out.</param>
    /// <param name="dateFrom">The first day, as text such as 2026-01-31, a DateOnly or a DateTime. The last twelve months are read when no dates are given.</param>
    /// <param name="dateTo">The last day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="months">The last so many months, 1 to 240, instead of dates.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> StatsAsync(string courseId, string? by = null, int? minRuns = null, int? limit = null, string? order = null, Day? dateFrom = null, Day? dateTo = null, int? months = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/courses/{course_id}/stats", new Dictionary<string, object?> { ["course_id"] = courseId, ["by"] = by, ["min_runs"] = minRuns, ["limit"] = limit, ["order"] = order, ["date_from"] = dateFrom, ["date_to"] = dateTo, ["months"] = months }, cancel);

    /// <summary><c>GET /v1/courses/{course_id}/favourites</c>: how often the favourite wins at a course, by type of race, going, distance and more. Plan: Analyst.</summary>
    /// <param name="courseId">A course id, such as cr_D1XAJ2.</param>
    /// <param name="runType">Restrict to one run type.</param>
    /// <param name="fieldSize">2-7, 8-11, 12-15 or 16+, or one number of runners. Favourite performance depends heavily on how many it is beating.</param>
    /// <param name="by">How to split the answer: run_type, going, distance, field_size, class, year and the rest of the course statistics dimensions. Defaults to run_type.</param>
    /// <param name="minRuns">Drop breakdown rows with fewer favourites than this. Defaults to 1.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="order">Runs, wins or profit, largest first, or dim for the order of the names. runs when left out.</param>
    /// <param name="dateFrom">The first day, as text such as 2026-01-31, a DateOnly or a DateTime. The last twelve months are read when no dates are given.</param>
    /// <param name="dateTo">The last day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="months">The last so many months, 1 to 240, instead of dates.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> FavouritesAsync(string courseId, string? runType = null, string? fieldSize = null, string? by = null, int? minRuns = null, int? limit = null, string? order = null, Day? dateFrom = null, Day? dateTo = null, int? months = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/courses/{course_id}/favourites", new Dictionary<string, object?> { ["course_id"] = courseId, ["run_type"] = runType, ["field_size"] = fieldSize, ["by"] = by, ["min_runs"] = minRuns, ["limit"] = limit, ["order"] = order, ["date_from"] = dateFrom, ["date_to"] = dateTo, ["months"] = months }, cancel);
}

/// <summary>Questions of your own, over every race held.</summary>
public sealed class AnalysisCalls
{
    private readonly HorseRacingClient _client;

    internal AnalysisCalls(HorseRacingClient client) => _client = client;

    /// <summary><c>GET /v1/analysis/breakdown</c>: the whole archive, split by country, going, surface, field size, days off, year and more. Plan: Analyst.</summary>
    /// <param name="by">Split by region, run_type, going, surface, field_size, sp_band, favourite, layoff, year or month. Omit for one block.</param>
    /// <param name="region">One or more countries, such as "GB" or ["GB", "IRE"]. Reference.CountriesAsync() lists the codes.</param>
    /// <param name="runType">One run type.</param>
    /// <param name="going">One going as published.</param>
    /// <param name="surface">One surface as published.</param>
    /// <param name="fieldSize">2-7, 8-11, 12-15 or 16+.</param>
    /// <param name="spBand">Odds-on to evens, 5/4 to 3/1, 7/2 to 7/1, 15/2 to 15/1, 16/1 and bigger, or unpriced.</param>
    /// <param name="favourite">True for favourites only, false for the rest.</param>
    /// <param name="layoff">Days since the last run: 0-7, 8-27, 28-90, 91-180, 180+ or unknown.</param>
    /// <param name="month">One month of the year, 1 to 12, in every year of the window.</param>
    /// <param name="minRuns">Drop rows with fewer runners than this. Defaults to 1.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="order">Runs, wins or profit, largest first, or dim for the order of the names. runs when left out.</param>
    /// <param name="dateFrom">The first day, as text such as 2026-01-31, a DateOnly or a DateTime. The last twelve months are read when no dates are given.</param>
    /// <param name="dateTo">The last day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="months">The last so many months, 1 to 240, instead of dates.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> BreakdownAsync(string? by = null, OneOrMore? region = null, string? runType = null, string? going = null, string? surface = null, string? fieldSize = null, string? spBand = null, bool? favourite = null, string? layoff = null, int? month = null, int? minRuns = null, int? limit = null, string? order = null, Day? dateFrom = null, Day? dateTo = null, int? months = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/analysis/breakdown", new Dictionary<string, object?> { ["by"] = by, ["region"] = region, ["run_type"] = runType, ["going"] = going, ["surface"] = surface, ["field_size"] = fieldSize, ["sp_band"] = spBand, ["favourite"] = favourite, ["layoff"] = layoff, ["month"] = month, ["min_runs"] = minRuns, ["limit"] = limit, ["order"] = order, ["date_from"] = dateFrom, ["date_to"] = dateTo, ["months"] = months }, cancel);

    /// <summary><c>GET /v1/analysis/angles</c>: any mix of filters, whole or split by one thing: age, draw, headgear, sire, trainer, distance and many more. Plan: Analyst.</summary>
    /// <param name="by">Group the answer by course, region, run_type, distance, distance_band, going, surface, class, handicap, year, month, draw, field_size, layoff, sp_band, age_band, headgear, first_time_headgear, trainer, jockey, owner, sire, dam or damsire. Omit for one block.</param>
    /// <param name="handicap">True for handicaps only, false for other races.</param>
    /// <param name="ageBand">The horse's age: 2, 3, 4, 5, 6 or 7+.</param>
    /// <param name="headgear">Any, none, or one piece as published, such as Blinkers or Tongue strap.</param>
    /// <param name="firstTimeHeadgear">True for a horse's first run in headgear, or in the piece named by headgear; false for later ones. Judged only from the runs held. At most three years at once, unless a trainer, jockey or parent is named.</param>
    /// <param name="distanceBand">Sprint, mile, middle or staying.</param>
    /// <param name="sire">Only runners by this sire, by name, such as Frankel.</param>
    /// <param name="dam">Only runners out of this dam, by name.</param>
    /// <param name="damsire">Only runners whose dam is by this sire, by name.</param>
    /// <param name="region">One or more countries, such as "GB" or ["GB", "IRE"]. Reference.CountriesAsync() lists the codes.</param>
    /// <param name="courseId">A course id, such as cr_D1XAJ2.</param>
    /// <param name="runType">Flat, Hurdle, Chase or NH Flat.</param>
    /// <param name="distance">One distance as published.</param>
    /// <param name="going">One going as published.</param>
    /// <param name="class">One race class.</param>
    /// <param name="fieldSize">2-7, 8-11, 12-15 or 16+, or one number of runners.</param>
    /// <param name="spBand">Odds-on to evens, 5/4 to 3/1, 7/2 to 7/1, 15/2 to 15/1, or 16/1 and bigger.</param>
    /// <param name="draw">Low, middle or high third of the stalls, or one stall number.</param>
    /// <param name="layoff">Days since the last run: 0-7, 8-27, 28-90, 91-180, 180+ or unknown.</param>
    /// <param name="favourite">True for favourites only, false for the rest.</param>
    /// <param name="marketPosition">Rank by price: 1 is the favourite, 2 the second favourite.</param>
    /// <param name="minPrice">Lowest starting price, decimal. Pair with max_price.</param>
    /// <param name="maxPrice">Highest starting price, decimal.</param>
    /// <param name="minRunners">Smallest field. Pair with max_runners.</param>
    /// <param name="maxRunners">Largest field.</param>
    /// <param name="minLayoff">Fewest days since the last run. Pair with max_layoff.</param>
    /// <param name="maxLayoff">Most days since the last run.</param>
    /// <param name="surface">One surface as published.</param>
    /// <param name="trainerId">A trainer id, such as tr_E25224.</param>
    /// <param name="jockeyId">A jockey id, such as jk_WZ2K1F.</param>
    /// <param name="minRuns">Drop rows with fewer runners than this. Defaults to 1; 100 is sensible for anything you intend to believe.</param>
    /// <param name="minExpected">Drop rows with fewer expected wins than this. It is 5 when the order is a_e or a_e_low, and 0 otherwise.</param>
    /// <param name="significant">True for only the rows whose range leaves out 1.00.</param>
    /// <param name="order">Runs, wins, profit, a_e or a_e_low, largest first, or dim for the order of the names. a_e_low is the lower end of the range, so a high figure from few runs does not lead.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="cursor">Meta.Text("next_cursor") of the last answer.</param>
    /// <param name="dateFrom">The first day, as text such as 2026-01-31, a DateOnly or a DateTime. The last twelve months are read when no dates are given.</param>
    /// <param name="dateTo">The last day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="months">The last so many months, 1 to 240, instead of dates.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> AnglesAsync(string? by = null, bool? handicap = null, string? ageBand = null, string? headgear = null, bool? firstTimeHeadgear = null, string? distanceBand = null, string? sire = null, string? dam = null, string? damsire = null, OneOrMore? region = null, string? courseId = null, string? runType = null, string? distance = null, string? going = null, string? @class = null, string? fieldSize = null, string? spBand = null, string? draw = null, string? layoff = null, bool? favourite = null, int? marketPosition = null, double? minPrice = null, double? maxPrice = null, int? minRunners = null, int? maxRunners = null, int? minLayoff = null, int? maxLayoff = null, string? surface = null, string? trainerId = null, string? jockeyId = null, int? minRuns = null, double? minExpected = null, bool? significant = null, string? order = null, int? limit = null, string? cursor = null, Day? dateFrom = null, Day? dateTo = null, int? months = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/analysis/angles", new Dictionary<string, object?> { ["by"] = by, ["handicap"] = handicap, ["age_band"] = ageBand, ["headgear"] = headgear, ["first_time_headgear"] = firstTimeHeadgear, ["distance_band"] = distanceBand, ["sire"] = sire, ["dam"] = dam, ["damsire"] = damsire, ["region"] = region, ["course_id"] = courseId, ["run_type"] = runType, ["distance"] = distance, ["going"] = going, ["class"] = @class, ["field_size"] = fieldSize, ["sp_band"] = spBand, ["draw"] = draw, ["layoff"] = layoff, ["favourite"] = favourite, ["market_position"] = marketPosition, ["min_price"] = minPrice, ["max_price"] = maxPrice, ["min_runners"] = minRunners, ["max_runners"] = maxRunners, ["min_layoff"] = minLayoff, ["max_layoff"] = maxLayoff, ["surface"] = surface, ["trainer_id"] = trainerId, ["jockey_id"] = jockeyId, ["min_runs"] = minRuns, ["min_expected"] = minExpected, ["significant"] = significant, ["order"] = order, ["limit"] = limit, ["cursor"] = cursor, ["date_from"] = dateFrom, ["date_to"] = dateTo, ["months"] = months }, cancel);

    /// <summary><c>GET /v1/analysis/layoff</c>: how horses run by the days since their last run, across every race. Plan: Analyst.</summary>
    /// <param name="region">One or more countries, such as "GB" or ["GB", "IRE"]. Reference.CountriesAsync() lists the codes.</param>
    /// <param name="runType">One run type.</param>
    /// <param name="minRuns">Drop rows with fewer runners than this.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="order">Runs, wins or profit, largest first, or dim for the order of the names. runs when left out.</param>
    /// <param name="dateFrom">The first day, as text such as 2026-01-31, a DateOnly or a DateTime. The last twelve months are read when no dates are given.</param>
    /// <param name="dateTo">The last day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="months">The last so many months, 1 to 240, instead of dates.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> LayoffAsync(OneOrMore? region = null, string? runType = null, int? minRuns = null, int? limit = null, string? order = null, Day? dateFrom = null, Day? dateTo = null, int? months = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/analysis/layoff", new Dictionary<string, object?> { ["region"] = region, ["run_type"] = runType, ["min_runs"] = minRuns, ["limit"] = limit, ["order"] = order, ["date_from"] = dateFrom, ["date_to"] = dateTo, ["months"] = months }, cancel);

    /// <summary><c>GET /v1/analysis/precedents</c>: races run under the same conditions as one you name. Plan: Analyst.</summary>
    /// <param name="raceId">A race id, to find races like it. Or give courseId and distance.</param>
    /// <param name="courseId">A course id, such as cr_D1XAJ2.</param>
    /// <param name="distance">One distance.</param>
    /// <param name="going">One going.</param>
    /// <param name="runType">One run type.</param>
    /// <param name="class">One class.</param>
    /// <param name="fieldSize">2-7, 8-11, 12-15 or 16+, or one number of runners.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="dateFrom">The first day, as text such as 2026-01-31, a DateOnly or a DateTime. The last twelve months are read when no dates are given.</param>
    /// <param name="dateTo">The last day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="months">The last so many months, 1 to 240, instead of dates.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> PrecedentsAsync(string? raceId = null, string? courseId = null, string? distance = null, string? going = null, string? runType = null, string? @class = null, string? fieldSize = null, int? limit = null, Day? dateFrom = null, Day? dateTo = null, int? months = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/analysis/precedents", new Dictionary<string, object?> { ["race_id"] = raceId, ["course_id"] = courseId, ["distance"] = distance, ["going"] = going, ["run_type"] = runType, ["class"] = @class, ["field_size"] = fieldSize, ["limit"] = limit, ["date_from"] = dateFrom, ["date_to"] = dateTo, ["months"] = months }, cancel);
}

/// <summary>The biggest shocks, and why they were one.</summary>
public sealed class UpsetsCalls
{
    private readonly HorseRacingClient _client;

    internal UpsetsCalls(HorseRacingClient client) => _client = client;

    /// <summary><c>GET /v1/upsets</c>: the biggest shocks of a day, or of up to 7 days, with a score from 0 to 100 and the reasons in plain words. Plan: Free.</summary>
    /// <param name="date">A day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="from">First day of a range, YYYY-MM-DD. A range covers at most 7 days. Given without to, it means that one day.</param>
    /// <param name="to">Last day of a range, YYYY-MM-DD. Given without from, it means that one day.</param>
    /// <param name="region">One or more countries, such as "GB" or ["GB", "IRE"]. Reference.CountriesAsync() lists the codes.</param>
    /// <param name="minScore">Lowest shock_score to include, 0 to 100. Defaults to 0, which lists every upset.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="lang">En or de, the language of the reasons.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> ListAsync(Day? date = null, Day? from = null, Day? to = null, OneOrMore? region = null, int? minScore = null, int? limit = null, string? lang = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/upsets", new Dictionary<string, object?> { ["date"] = date, ["from"] = from, ["to"] = to, ["region"] = region, ["min_score"] = minScore, ["limit"] = limit, ["lang"] = lang }, cancel);

    /// <summary><c>GET /v1/upsets/{race_id}</c>: whether one race was an upset, and why. Plan: Free.</summary>
    /// <param name="raceId">A race id, such as rc_3158DA0.</param>
    /// <param name="lang">En or de, the language of the reasons.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> GetAsync(string raceId, string? lang = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/upsets/{race_id}", new Dictionary<string, object?> { ["race_id"] = raceId, ["lang"] = lang }, cancel);
}

/// <summary>Written race reports.</summary>
public sealed class ReportsCalls
{
    private readonly HorseRacingClient _client;

    internal ReportsCalls(HorseRacingClient client) => _client = client;

    /// <summary><c>GET /v1/reports</c>: written race reports, newest first. Plan: Complete.</summary>
    /// <param name="from">Earliest race date, YYYY-MM-DD.</param>
    /// <param name="to">Latest race date, YYYY-MM-DD.</param>
    /// <param name="course">Course name, or part of one.</param>
    /// <param name="region">One or more countries, such as "GB" or ["GB", "IRE"]. Reference.CountriesAsync() lists the codes.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> ListAsync(Day? from = null, Day? to = null, string? course = null, OneOrMore? region = null, int? limit = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/reports", new Dictionary<string, object?> { ["from"] = from, ["to"] = to, ["course"] = course, ["region"] = region, ["limit"] = limit }, cancel);

    /// <summary><c>GET /v1/reports/{race_id}</c>: the written report of one race, with a line for every runner. Plan: Complete.</summary>
    /// <param name="raceId">A race id, such as rc_3158DA0.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> GetAsync(string raceId, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/reports/{race_id}", new Dictionary<string, object?> { ["race_id"] = raceId }, cancel);

    /// <summary><c>GET /v1/meta/reports</c>: how many written reports there are, by country and year. Plan: Paid.</summary>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> CoverageAsync(CancellationToken cancel = default) =>
        _client.GetAsync("/v1/meta/reports", null, cancel);
}

/// <summary>Starting prices over many races.</summary>
public sealed class MarketCalls
{
    private readonly HorseRacingClient _client;

    internal MarketCalls(HorseRacingClient client) => _client = client;

    /// <summary><c>GET /v1/market/sp-performance</c>: how often runners at each starting price won, beside what the price said. Plan: Analyst.</summary>
    /// <param name="region">One or more countries, such as "GB" or ["GB", "IRE"]. Reference.CountriesAsync() lists the codes.</param>
    /// <param name="runType">Restrict to Flat, Hurdle, Chase or NH Flat.</param>
    /// <param name="fieldSize">2-7, 8-11, 12-15 or 16+, or one number of runners.</param>
    /// <param name="by">Split by another dimension instead of price. Defaults to sp_band.</param>
    /// <param name="minRuns">Drop rows with fewer runners than this. Defaults to 1.</param>
    /// <param name="courseId">A course id, such as cr_D1XAJ2.</param>
    /// <param name="dateFrom">The first day, as text such as 2026-01-31, a DateOnly or a DateTime. The last twelve months are read when no dates are given.</param>
    /// <param name="dateTo">The last day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="months">The last so many months, 1 to 240, instead of dates.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> SpPerformanceAsync(OneOrMore? region = null, string? runType = null, string? fieldSize = null, string? by = null, int? minRuns = null, string? courseId = null, Day? dateFrom = null, Day? dateTo = null, int? months = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/market/sp-performance", new Dictionary<string, object?> { ["region"] = region, ["run_type"] = runType, ["field_size"] = fieldSize, ["by"] = by, ["min_runs"] = minRuns, ["course_id"] = courseId, ["date_from"] = dateFrom, ["date_to"] = dateTo, ["months"] = months }, cancel);

    /// <summary><c>GET /v1/market/movers</c>: whether runners whose price moved did better or worse than others. Plan: Analyst.</summary>
    /// <param name="direction">Shortened or drifted: which runners are listed under examples. Omit for the biggest moves either way. by_movement always covers both.</param>
    /// <param name="minMove">Smallest move to include, as a share of the opening price. 0.25 is a quarter shorter or longer. Leaves smaller moves out of by_movement and examples.</param>
    /// <param name="limit">How many examples, up to 50.</param>
    /// <param name="region">One or more countries, such as "GB" or ["GB", "IRE"]. Reference.CountriesAsync() lists the codes.</param>
    /// <param name="runType">Restrict to one run type.</param>
    /// <param name="dateFrom">The first day, as text such as 2026-01-31, a DateOnly or a DateTime. The last twelve months are read when no dates are given.</param>
    /// <param name="dateTo">The last day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="months">The last so many months, 1 to 240, instead of dates.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> MoversAsync(string? direction = null, double? minMove = null, int? limit = null, OneOrMore? region = null, string? runType = null, Day? dateFrom = null, Day? dateTo = null, int? months = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/market/movers", new Dictionary<string, object?> { ["direction"] = direction, ["min_move"] = minMove, ["limit"] = limit, ["region"] = region, ["run_type"] = runType, ["date_from"] = dateFrom, ["date_to"] = dateTo, ["months"] = months }, cancel);

    /// <summary><c>GET /v1/market/overround</c>: the book percentage by field size, course, country or year. Plan: Analyst.</summary>
    /// <param name="by">Field_size, course, region, run_type, class or year. Defaults to field_size.</param>
    /// <param name="region">One or more countries, such as "GB" or ["GB", "IRE"]. Reference.CountriesAsync() lists the codes.</param>
    /// <param name="dateFrom">The first day, as text such as 2026-01-31, a DateOnly or a DateTime. The last twelve months are read when no dates are given.</param>
    /// <param name="dateTo">The last day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="months">The last so many months, 1 to 240, instead of dates.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> OverroundAsync(string? by = null, OneOrMore? region = null, Day? dateFrom = null, Day? dateTo = null, int? months = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/market/overround", new Dictionary<string, object?> { ["by"] = by, ["region"] = region, ["date_from"] = dateFrom, ["date_to"] = dateTo, ["months"] = months }, cancel);
}

/// <summary>Search, countries, and what is held.</summary>
public sealed class ReferenceCalls
{
    private readonly HorseRacingClient _client;

    internal ReferenceCalls(HorseRacingClient client) => _client = client;

    /// <summary><c>GET /v1/search</c>: horses, trainers, jockeys and courses by name, in one call. Plan: Paid.</summary>
    /// <param name="q">At least two characters. Matched against names; a prefix match sorts above a match in the middle.</param>
    /// <param name="type">Horse, trainer, jockey or course.</param>
    /// <param name="limit">Rows of each type, up to 25. 10 when left out.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> SearchAsync(string q, string? type = null, int? limit = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/search", new Dictionary<string, object?> { ["q"] = q, ["type"] = type, ["limit"] = limit }, cancel);

    /// <summary><c>GET /v1/countries</c>: every country, with its number of races and what they carry. Plan: Free.</summary>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> CountriesAsync(CancellationToken cancel = default) =>
        _client.GetAsync("/v1/countries", null, cancel);

    /// <summary><c>GET /v1/reference</c>: the values that filters take: goings, classes, surfaces and types of race. Plan: Free.</summary>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> ValuesAsync(CancellationToken cancel = default) =>
        _client.GetAsync("/v1/reference", null, cancel);

    /// <summary><c>GET /v1/meta/coverage</c>: how many races, runners and horses are held, and what your plan reads. Plan: Free.</summary>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> CoverageAsync(CancellationToken cancel = default) =>
        _client.GetAsync("/v1/meta/coverage", null, cancel);

    /// <summary><c>GET /v1/meta/catalogue</c>: every country year by year: its races, and the share of them that carry each field. Plan: Free.</summary>
    /// <param name="country">One country code or several, such as GB or GB,IRE. Reference.CountriesAsync() lists the codes. Every country when left out.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> CatalogueAsync(string? country = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/meta/catalogue", new Dictionary<string, object?> { ["country"] = country }, cancel);

    /// <summary><c>GET /v1/meta/corrections</c>: past days whose races were added, changed or removed, so you can read them again. Plan: Paid.</summary>
    /// <param name="country">One country code or several, such as FR,GER. Reference.CountriesAsync() lists the codes.</param>
    /// <param name="changedSince">Only changes seen after this UTC time, as text such as 2026-01-31T19:00:00Z, a DateTimeOffset or a DateTime.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="cursor">Meta.Text("next_cursor") of the last answer.</param>
    /// <param name="since">For the Great Britain list only: dates whose last_changed_utc is later than this.</param>
    /// <param name="from">For the Great Britain list only: dates after this one. Pass Meta.Text("next_from") for the next page.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> CorrectionsAsync(string? country = null, Moment? changedSince = null, int? limit = null, string? cursor = null, Moment? since = null, Day? from = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/meta/corrections", new Dictionary<string, object?> { ["country"] = country, ["changed_since"] = changedSince, ["limit"] = limit, ["cursor"] = cursor, ["since"] = since, ["from"] = from }, cancel);
}

/// <summary>Your calls and errors.</summary>
public sealed class AccountCalls
{
    private readonly HorseRacingClient _client;

    internal AccountCalls(HorseRacingClient client) => _client = client;

    /// <summary><c>GET /v1/account/usage</c>: your calls and errors, day by day and by endpoint. Plan: Free.</summary>
    /// <param name="days">How many days by_day goes back, 1 to 90. Defaults to 30. The totals, by_endpoint and refused cover this month.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> UsageAsync(int? days = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/account/usage", new Dictionary<string, object?> { ["days"] = days }, cancel);
}
