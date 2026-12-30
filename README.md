# Horse Racing API: C# client

The official C# and .NET client for the [Horse Racing API](https://apihorseracing.com): horse racing results, racecards, form, pedigrees, draw bias, standard times and statistics for horses, trainers, jockeys and courses in 37 countries.

[Website](https://apihorseracing.com) · [Documentation](https://apihorseracing.com/documentation) · [Get a free key](https://apihorseracing.com) · [Plans](https://apihorseracing.com/pricing) · [Support](https://apihorseracing.com/support)

```csharp
using HorseRacing;

using var racing = new HorseRacingClient("your-key");

foreach (var meeting in (await racing.Results.YesterdayAsync(region: ["GB", "IRE", "FR"])).Rows)
{
    Console.WriteLine($"{meeting.Text("course")}, {meeting.Text("region")}: {meeting.Rows("races").Count} races, {meeting.Text("going")}");
}
```

That runs on the free key.

## Contents

- [What the data covers](#what-the-data-covers)
- [Install](#install)
- [Quick start](#quick-start)
- [What the free key opens](#what-the-free-key-opens)
- [Recipes](#recipes): [every race of yesterday](#every-race-of-yesterday) · [a horse's form](#a-horses-form) · [draw bias](#draw-bias) · [standard times](#standard-times) · [trainers and jockeys](#trainers-and-jockeys) · [ask your own question](#ask-your-own-question) · [find races](#find-races) · [who runs next](#who-runs-next)
- [Every endpoint](#every-endpoint)
- [Paging](#paging)
- [Errors](#errors)
- [Limits and retries](#limits-and-retries)
- [Settings](#settings)
- [Questions](#questions)

## What the data covers

| | |
|---|---|
| **Results** | More than 980,000 races and 5 million runners since January 2017, in 37 countries |
| **Racecards** | Today and up to a week ahead, with non-runners and changes as they are seen |
| **Horses** | More than 370,000, with career records, form and pedigree |
| **Trainers, jockeys, owners** | Records, recent runners, and who does well with whom and where |
| **Courses** | Draw bias, standard times, the effect of the going, and how often horses fail to finish |
| **Conditions** | Going, surface, distance and class, and the weather at the start for many races |
| **Prices** | Starting prices, and how they moved before the start |

Great Britain, Ireland, France, Germany, the United States, Australia, Japan and Hong Kong are among the countries. Some publish more than others: `racing.Reference.CatalogueAsync()` says, country by country and year by year, what share of the races carry each field.

## Install

In your project's folder, put the client in a folder next to it and add a reference:

```bash
git clone --branch v1.0.0 https://github.com/APIHorseRacing/csharp-sdk ../apihorseracing
dotnet add reference ../apihorseracing/src/HorseRacing/HorseRacing.csproj
```

.NET 8 or newer. The client uses the standard library and nothing else, so it brings no packages with it.

## Quick start

1. Get a [free key](https://apihorseracing.com). No card is needed.
2. Set it as `HORSE_RACING_API_KEY`, or pass it to `new HorseRacingClient("your-key")`.
3. Ask for something:

```csharp
using HorseRacing;

using var racing = new HorseRacingClient();

foreach (var race in (await racing.Results.LatestAsync(limit: 10)).Rows)
{
    Console.WriteLine($"{race.Text("date")} {race.Text("time")} {race.Text("course")}, {race.Text("distance")}: {race.Text("name")}");
}
```

One client is enough for a whole program, and many tasks can use it at once. An answer holds the data, and also tells you about the call. A dot in a name goes inside: `Text("career.wins")`. A field that is missing, or that is not known, is `null`:

```csharp
var race = await racing.Races.GetAsync("rc_3158DA0");
Console.WriteLine(race.Row.Text("course"));               // Wolverhampton
Console.WriteLine(race.Row.Rows("runners").Count);        // every runner, with position, jockey, trainer and weight
Console.WriteLine(race.Meta);                             // paging, and notes on the answer
Console.WriteLine(racing.Limits.QuotaRemaining);          // calls left
```

What a call must have goes first. Everything else is a named argument: `region: "GB", limit: 20`. A region can be one or several, as in `["GB", "IRE"]`. A day can be text, a `DateOnly` or a `DateTime`. The class of a race is `@class`, since `class` is a word of C# itself.

To read an answer into a type of your own, `horse_id` becomes `HorseId` by itself:

```csharp
var found = await racing.Horses.SearchAsync("provencal", limit: 10);
foreach (var h in found.As<List<Horse>>()!)
{
    Console.WriteLine($"{h.HorseId} {h.Name}");
}

record Horse(string HorseId, string Name);
```

There are more ready-to-run programs in [`examples/`](examples).

## What the free key opens

18 of the 72 endpoints here, marked **Free** in [the table below](#every-endpoint), at 60 calls a minute and 50 a day. It reads yesterday's racing in every country, without prices.

A call your plan does not reach throws `UpgradeRequiredException`, and says which plan opens it.

## Recipes

### Every race of yesterday

```csharp
foreach (var meeting in (await racing.Results.YesterdayAsync()).Rows)
{
    foreach (var r in meeting.Rows("races"))
    {
        Console.WriteLine($"{meeting.Text("course")} {r.Text("time")} {r.Text("name")}: {r.Text("distance")}, {r.Text("going")}, {r.Int("runners")} runners");
    }
}
```

### A horse's form

```csharp
foreach (var h in (await racing.Horses.SearchAsync("provencal")).Rows)
{
    Console.WriteLine($"{h.Text("horse_id")} {h.Text("name")}: {h.Int("career.runs")} runs, {h.Int("career.wins")} wins");
}

await foreach (var run in (await racing.Horses.FormAsync("hs_14RMTTR")).AllAsync())
{
    Console.WriteLine($"{run.Text("date")} {run.Text("course")}, {run.Text("distance")}, {run.Text("going")}: {run.Text("position") ?? "-"} of {run.Int("runners")}");
}

var pedigree = await racing.Horses.PedigreeAsync("hs_14RMTTR");
Console.WriteLine(pedigree.Row.Text("pedigree.sire.name"));
```

### Draw bias

```csharp
// Do low, middle or high stalls win more at Wolverhampton, over seven furlongs?
var draw = await racing.Courses.DrawBiasAsync("cr_D1XAJ2", distance: "7f 36y");
foreach (var t in draw.Row.Rows("by_third"))
{
    Console.WriteLine($"{t.Text("section")}: {t.Int("first")} of {t.Int("runs")}, {t.Number("win_pct"):P1}, a/e {t.Number("a_e")}");
}
foreach (var s in draw.Row.Rows("by_stall"))
{
    Console.WriteLine($"stall {s.Int("draw")}: {s.Int("runs")} runs, {s.Number("win_pct"):P1}");
}
```

### Standard times

```csharp
// The median winning time for each distance at Wolverhampton
foreach (var t in (await racing.Courses.StandardTimesAsync("cr_D1XAJ2")).Rows)
{
    Console.WriteLine($"{t.Text("distance")}: {t.Number("standard_seconds")} seconds in {t.Int("races")} races");
}
```

### Trainers and jockeys

```csharp
// Where does this trainer win most, and with whom?
var courses = await racing.Trainers.CoursesAsync("tr_E25224", minRuns: 20);
foreach (var c in courses.Row.Rows("course"))
{
    Console.WriteLine($"{c.Text("course")}: {c.Int("first")} of {c.Int("runs")}, {c.Number("win_pct"):P1}");
}

var riders = await racing.Trainers.JockeysAsync("tr_E25224", months: 24, minRuns: 20);
foreach (var j in riders.Row.Rows("jockey"))
{
    Console.WriteLine($"{j.Text("jockey")}: {j.Int("first")} of {j.Int("runs")}, {j.Number("win_pct"):P1}");
}
```

`win_pct` is a share: 0.25 is one in four, which `:P1` writes as 25.0%. `a_e` is the number of winners beside the number expected, so 1 is as expected.

### Ask your own question

```csharp
// Do horses run worse after a long break, over jumps in Britain?
var breaks = await racing.Analysis.LayoffAsync(region: "GB", runType: "Hurdle", months: 60);
foreach (var x in breaks.Row.Rows("layoff"))
{
    Console.WriteLine($"{x.Text("layoff")}: {x.Int("runs")} runs, {x.Number("win_pct"):P1}, a/e {x.Number("a_e")}");
}

// How much does the size of the field matter?
var fields = await racing.Analysis.BreakdownAsync(by: "field_size", region: "GB");
foreach (var x in fields.Row.Rows("field_size"))
{
    Console.WriteLine($"{x.Text("field_size")}: {x.Int("runs")} runs, {x.Number("win_pct"):P1}");
}
```

### Find races

```csharp
var races = await racing.Races.SearchAsync(region: "GB", runType: "Chase", minDistance: "3m", dateFrom: "2026-01-01", dateTo: "2026-03-31");
await foreach (var r in races.AllAsync(max: 100))
{
    Console.WriteLine($"{r.Text("date")} {r.Text("course")}, {r.Text("distance")}: {r.Text("name")}, {r.Int("runners")} runners");
}
```

### Who runs next

```csharp
foreach (var r in (await racing.Racecards.UpcomingAsync(trainerId: "tr_E25224")).Rows)
{
    Console.WriteLine($"{r.Text("date")} {r.Text("time")} {r.Text("course")}: {r.Text("name")}");
}

foreach (var c in (await racing.Racecards.ChangesAsync(changeType: "non_runner")).Rows)
{
    Console.WriteLine($"{c.Text("changed_at")} {c.Text("course")} {c.Text("time")}: {c.Text("horse")}");
}
```

## Every endpoint

Each endpoint links to its own page in the documentation, with every parameter. **Paid** is any paid plan, and **Live** a plan with the cards of today and the days ahead. The Analyst plan opens everything.

### Results

| Call | Endpoint | What it gives | Plan |
|---|---|---|---|
| `Results.YesterdayAsync` | [`GET /v1/results/yesterday`](https://apihorseracing.com/documentation/results-yesterday) | Every race run yesterday, at each course's own day, grouped into meetings | Free |
| `Results.LatestAsync` | [`GET /v1/results/latest`](https://apihorseracing.com/documentation/results-latest) | The races settled most recently, newest first | Free |
| `Results.DayAsync` | [`GET /v1/results/{date}`](https://apihorseracing.com/documentation/results) | The races run on a day, grouped into meetings | Free |

### Races

| Call | Endpoint | What it gives | Plan |
|---|---|---|---|
| `Races.SearchAsync` | [`GET /v1/races/search`](https://apihorseracing.com/documentation/races-search) | Races by date, country, course, type, going, class, distance or field size | Paid |
| `Races.GetAsync` | [`GET /v1/races/{race_id}`](https://apihorseracing.com/documentation/races) | One race in full: the conditions and every runner with its position, jockey, trainer and weight | Free |
| `Races.RunnersAsync` | [`GET /v1/races/{race_id}/runners`](https://apihorseracing.com/documentation/races-runners) | Only the runners of one race | Free |
| `Races.ResultAsync` | [`GET /v1/races/{race_id}/result`](https://apihorseracing.com/documentation/races-result) | The finishing order of one race, with those that did not finish, times, weather and prize money | Free |
| `Races.AnalysisAsync` | [`GET /v1/races/{race_id}/analysis`](https://apihorseracing.com/documentation/races-analysis) | One race in context: what its course and distance usually produce | Paid |
| `Races.RunnerStatsAsync` | [`GET /v1/races/{race_id}/runner-stats`](https://apihorseracing.com/documentation/races-runner-stats) | For every runner of a race: how its trainer does overall, lately, at the course and with the jockey, and how its draw does | Analyst |
| `Races.MarketAsync` | [`GET /v1/races/{race_id}/market`](https://apihorseracing.com/documentation/races-market) | The starting price of every runner in a race, and how it moved before the start | Paid |
| `Races.DividendsAsync` | [`GET /v1/races/{race_id}/dividends`](https://apihorseracing.com/documentation/races-dividends) | The dividends and prize money of a race, where they were published | Paid |

### Racecards

| Call | Endpoint | What it gives | Plan |
|---|---|---|---|
| `Racecards.TodayAsync` | [`GET /v1/racecards/today`](https://apihorseracing.com/documentation/racecards-today) | Every meeting and race of today, grouped by course | Live |
| `Racecards.UpcomingAsync` | [`GET /v1/racecards/upcoming`](https://apihorseracing.com/documentation/racecards-upcoming) | Races of the next few days | Live |
| `Racecards.DayAsync` | [`GET /v1/racecards/{date}`](https://apihorseracing.com/documentation/racecards) | The full card of a day, grouped into meetings | Free |
| `Racecards.ChangesAsync` | [`GET /v1/racecards/changes`](https://apihorseracing.com/documentation/racecards-changes) | Every non-runner and change to a card before the start, with the time it was seen | Paid |

### Meetings

| Call | Endpoint | What it gives | Plan |
|---|---|---|---|
| `Meetings.DayAsync` | [`GET /v1/meetings/{date}`](https://apihorseracing.com/documentation/meetings) | One row for each course racing on a day, with its going and number of races | Free |
| `Meetings.GetAsync` | [`GET /v1/meetings/{meeting_id}`](https://apihorseracing.com/documentation/meetings-meeting) | One meeting and every race on it | Free |
| `Meetings.CalendarAsync` | [`GET /v1/meetings/calendar`](https://apihorseracing.com/documentation/meetings-calendar) | The fixture list: 30 days back and the week ahead, one row for each course and day | Paid |

### Horses

| Call | Endpoint | What it gives | Plan |
|---|---|---|---|
| `Horses.SearchAsync` | [`GET /v1/horses/search`](https://apihorseracing.com/documentation/horses-search) | Horses by name, with their career totals | Paid |
| `Horses.GetAsync` | [`GET /v1/horses/{horse_id}`](https://apihorseracing.com/documentation/horses) | A horse's career record and pedigree | Paid |
| `Horses.FormAsync` | [`GET /v1/horses/{horse_id}/form`](https://apihorseracing.com/documentation/horses-form) | A horse's runs, newest first | Paid |
| `Horses.PedigreeAsync` | [`GET /v1/horses/{horse_id}/pedigree`](https://apihorseracing.com/documentation/horses-pedigree) | A horse's sire, dam and dam's sire, and others by the same sire | Paid |
| `Horses.CompareAsync` | [`GET /v1/horses/compare`](https://apihorseracing.com/documentation/horses-compare) | Every race two to six horses have run in together, and who finished ahead | Paid |
| `Horses.StatsAsync` | [`GET /v1/horses/{horse_id}/stats`](https://apihorseracing.com/documentation/horses-stats) | A horse's record, whole or split by course, going, distance, jockey and more | Analyst |
| `Horses.TrendAsync` | [`GET /v1/horses/{horse_id}/trend`](https://apihorseracing.com/documentation/horses-trend) | Each run measured against what was expected of the horse, with a rolling average | Analyst |
| `Horses.LayoffAsync` | [`GET /v1/horses/{horse_id}/layoff`](https://apihorseracing.com/documentation/horses-layoff) | How a horse runs by the days since its last run | Analyst |

### Trainers

| Call | Endpoint | What it gives | Plan |
|---|---|---|---|
| `Trainers.SearchAsync` | [`GET /v1/trainers/search`](https://apihorseracing.com/documentation/trainers-search) | Trainers by name | Paid |
| `Trainers.GetAsync` | [`GET /v1/trainers/{trainer_id}`](https://apihorseracing.com/documentation/trainers) | A trainer's runs, wins and number of horses | Paid |
| `Trainers.FormAsync` | [`GET /v1/trainers/{trainer_id}/form`](https://apihorseracing.com/documentation/trainers-form) | A trainer's runners, newest first | Paid |
| `Trainers.StatsAsync` | [`GET /v1/trainers/{trainer_id}/stats`](https://apihorseracing.com/documentation/trainers-stats) | A trainer's record, whole or split by course, going, distance, jockey and more | Analyst |
| `Trainers.CoursesAsync` | [`GET /v1/trainers/{trainer_id}/courses`](https://apihorseracing.com/documentation/trainers-courses) | A trainer's record at each course | Analyst |
| `Trainers.JockeysAsync` | [`GET /v1/trainers/{trainer_id}/jockeys`](https://apihorseracing.com/documentation/trainers-jockeys) | A trainer's record with each jockey | Analyst |
| `Trainers.OwnersAsync` | [`GET /v1/trainers/{trainer_id}/owners`](https://apihorseracing.com/documentation/trainers-owners) | A trainer's record for each owner | Analyst |

### Jockeys

| Call | Endpoint | What it gives | Plan |
|---|---|---|---|
| `Jockeys.SearchAsync` | [`GET /v1/jockeys/search`](https://apihorseracing.com/documentation/jockeys-search) | Jockeys by name | Paid |
| `Jockeys.GetAsync` | [`GET /v1/jockeys/{jockey_id}`](https://apihorseracing.com/documentation/jockeys) | A jockey's rides, wins and number of horses | Paid |
| `Jockeys.FormAsync` | [`GET /v1/jockeys/{jockey_id}/form`](https://apihorseracing.com/documentation/jockeys-form) | A jockey's rides, newest first | Paid |
| `Jockeys.StatsAsync` | [`GET /v1/jockeys/{jockey_id}/stats`](https://apihorseracing.com/documentation/jockeys-stats) | A jockey's record, whole or split by course, going, distance, trainer and more | Analyst |
| `Jockeys.TrainersAsync` | [`GET /v1/jockeys/{jockey_id}/trainers`](https://apihorseracing.com/documentation/jockeys-trainers) | A jockey's record for each trainer | Analyst |

### Owners

| Call | Endpoint | What it gives | Plan |
|---|---|---|---|
| `Owners.SearchAsync` | [`GET /v1/owners/search`](https://apihorseracing.com/documentation/owners-search) | Owners by name | Paid |
| `Owners.GetAsync` | [`GET /v1/owners/{owner_id}`](https://apihorseracing.com/documentation/owners) | An owner's runs, wins and horses | Paid |
| `Owners.FormAsync` | [`GET /v1/owners/{owner_id}/form`](https://apihorseracing.com/documentation/owners-form) | An owner's runs, newest first, with the horse, trainer and jockey | Paid |
| `Owners.AliasesAsync` | [`GET /v1/owners/{owner_id}/aliases`](https://apihorseracing.com/documentation/owners-aliases) | Every name an owner has raced under, with its first and last day and number of runs | Paid |
| `Owners.StatsAsync` | [`GET /v1/owners/{owner_id}/stats`](https://apihorseracing.com/documentation/owners-stats) | An owner's record, whole or split by course, going, distance and more | Analyst |
| `Owners.CoursesAsync` | [`GET /v1/owners/{owner_id}/courses`](https://apihorseracing.com/documentation/owners-courses) | An owner's record at each course | Analyst |
| `Owners.JockeysAsync` | [`GET /v1/owners/{owner_id}/jockeys`](https://apihorseracing.com/documentation/owners-jockeys) | An owner's record with each jockey | Analyst |

### Courses

| Call | Endpoint | What it gives | Plan |
|---|---|---|---|
| `Courses.ListAsync` | [`GET /v1/courses`](https://apihorseracing.com/documentation/courses) | Every course, with its first and last meeting and number of races | Free |
| `Courses.GetAsync` | [`GET /v1/courses/{course_id}`](https://apihorseracing.com/documentation/courses-course) | One course: the types of race, surfaces and distances run there | Free |
| `Courses.DrawBiasAsync` | [`GET /v1/courses/{course_id}/draw-bias`](https://apihorseracing.com/documentation/courses-draw-bias) | How low, middle and high stalls do at a course, for each distance | Analyst |
| `Courses.StandardTimesAsync` | [`GET /v1/courses/{course_id}/standard-times`](https://apihorseracing.com/documentation/courses-standard-times) | The median winning time at a course, for each distance | Analyst |
| `Courses.GoingRecordAsync` | [`GET /v1/courses/{course_id}/going-record`](https://apihorseracing.com/documentation/courses-going-record) | How the ground changes what wins at a course | Analyst |
| `Courses.CasualtiesAsync` | [`GET /v1/courses/{course_id}/casualties`](https://apihorseracing.com/documentation/courses-casualties) | How often horses fail to finish at a course, by type of race | Analyst |
| `Courses.StatsAsync` | [`GET /v1/courses/{course_id}/stats`](https://apihorseracing.com/documentation/courses-stats) | The record of everything run at a course, whole or split by distance, going, draw, trainer and more | Analyst |
| `Courses.FavouritesAsync` | [`GET /v1/courses/{course_id}/favourites`](https://apihorseracing.com/documentation/courses-favourites) | How often the favourite wins at a course, by type of race, going, distance and more | Analyst |

### Analysis across every race

| Call | Endpoint | What it gives | Plan |
|---|---|---|---|
| `Analysis.BreakdownAsync` | [`GET /v1/analysis/breakdown`](https://apihorseracing.com/documentation/analysis-breakdown) | The whole archive, split by country, going, surface, field size, days off, year and more | Analyst |
| `Analysis.AnglesAsync` | [`GET /v1/analysis/angles`](https://apihorseracing.com/documentation/analysis-angles) | Any mix of filters, whole or split by one thing: age, draw, headgear, sire, trainer, distance and many more | Analyst |
| `Analysis.LayoffAsync` | [`GET /v1/analysis/layoff`](https://apihorseracing.com/documentation/analysis-layoff) | How horses run by the days since their last run, across every race | Analyst |
| `Analysis.PrecedentsAsync` | [`GET /v1/analysis/precedents`](https://apihorseracing.com/documentation/analysis-precedents) | Races run under the same conditions as one you name | Analyst |

### Upsets

| Call | Endpoint | What it gives | Plan |
|---|---|---|---|
| `Upsets.ListAsync` | [`GET /v1/upsets`](https://apihorseracing.com/documentation/upsets) | The biggest shocks of a day, or of up to 7 days, with a score from 0 to 100 and the reasons in plain words | Free |
| `Upsets.GetAsync` | [`GET /v1/upsets/{race_id}`](https://apihorseracing.com/documentation/upsets-race) | Whether one race was an upset, and why | Free |

### Race reports

| Call | Endpoint | What it gives | Plan |
|---|---|---|---|
| `Reports.ListAsync` | [`GET /v1/reports`](https://apihorseracing.com/documentation/reports-search) | Written race reports, newest first | Complete |
| `Reports.GetAsync` | [`GET /v1/reports/{race_id}`](https://apihorseracing.com/documentation/reports-race) | The written report of one race, with a line for every runner | Complete |
| `Reports.CoverageAsync` | [`GET /v1/meta/reports`](https://apihorseracing.com/documentation/meta-reports) | How many written reports there are, by country and year | Paid |

### Prices

| Call | Endpoint | What it gives | Plan |
|---|---|---|---|
| `Market.SpPerformanceAsync` | [`GET /v1/market/sp-performance`](https://apihorseracing.com/documentation/market-sp-performance) | How often runners at each starting price won, beside what the price said | Analyst |
| `Market.MoversAsync` | [`GET /v1/market/movers`](https://apihorseracing.com/documentation/market-movers) | Whether runners whose price moved did better or worse than others | Analyst |
| `Market.OverroundAsync` | [`GET /v1/market/overround`](https://apihorseracing.com/documentation/market-overround) | The book percentage by field size, course, country or year | Analyst |

### Search and coverage

| Call | Endpoint | What it gives | Plan |
|---|---|---|---|
| `Reference.SearchAsync` | [`GET /v1/search`](https://apihorseracing.com/documentation/search) | Horses, trainers, jockeys and courses by name, in one call | Paid |
| `Reference.CountriesAsync` | [`GET /v1/countries`](https://apihorseracing.com/documentation/countries) | Every country, with its number of races and what they carry | Free |
| `Reference.ValuesAsync` | [`GET /v1/reference`](https://apihorseracing.com/documentation/reference) | The values that filters take: goings, classes, surfaces and types of race | Free |
| `Reference.CoverageAsync` | [`GET /v1/meta/coverage`](https://apihorseracing.com/documentation/meta-coverage) | How many races, runners and horses are held, and what your plan reads | Free |
| `Reference.CatalogueAsync` | [`GET /v1/meta/catalogue`](https://apihorseracing.com/documentation/meta-catalogue) | Every country year by year: its races, and the share of them that carry each field | Free |
| `Reference.CorrectionsAsync` | [`GET /v1/meta/corrections`](https://apihorseracing.com/documentation/meta-corrections) | Past days whose races were added, changed or removed, so you can read them again | Paid |

### Your key

| Call | Endpoint | What it gives | Plan |
|---|---|---|---|
| `Account.UsageAsync` | [`GET /v1/account/usage`](https://apihorseracing.com/documentation/account-usage) | Your calls and errors, day by day and by endpoint | Free |

## Paging

Lists come a page at a time, up to 50 rows each. `Rows` gives the page you have. `AllAsync` goes through every page, each asked for as it is reached, and `TakeAsync` gives the first so many:

```csharp
var form = await racing.Horses.FormAsync("hs_14RMTTR");
Console.WriteLine(form.Rows.Count);                      // this page
Console.WriteLine((await form.TakeAsync(100)).Count);    // the last 100

await foreach (var run in form.AllAsync())               // every run
{
    Console.WriteLine(run.Text("date"));
}
```

Each page is one call.

## Errors

Every exception extends `HorseRacingException`. Those the API sends are also an `ApiException`, with `Status`, `Code`, `RequestId` and everything the API said in `Details`, such as `doc_url`, a link that explains it.

| Exception | When |
|---|---|
| `AuthenticationException` | No key, or one the API does not know |
| `UpgradeRequiredException` | The endpoint or the day is outside the plan. `PlanNeeded` names the plan that opens an endpoint |
| `NotFoundException` | No such race, horse, trainer, jockey, owner or course |
| `InvalidRequestException` | A parameter is missing, malformed or unknown; the message names it |
| `RateLimitException` | Too many calls this minute, and the retries ran out |
| `QuotaExceededException` | The calls the plan includes are spent |
| `ServerException` | Something went wrong on the API's side |
| `NoAnswerException` | No answer came back |

```csharp
try
{
    var race = await racing.Races.GetAsync("rc_3158DA0");
    Console.WriteLine(race.Row.Text("course"));
}
catch (NotFoundException)
{
    Console.WriteLine("No such race");
}
catch (UpgradeRequiredException e)
{
    Console.WriteLine($"{e.Message} Plan needed: {e.PlanNeeded}");
}
catch (HorseRacingException e)
{
    Console.WriteLine($"Try again later: {e.Message}");      // anything else, a lost connection included
}
```

The API's own list is on the [errors page](https://apihorseracing.com/documentation/errors).

## Limits and retries

- Over the minute's limit, the client waits as long as the API asks, then tries again.
- Server errors and lost connections are tried twice more, with a growing wait.
- A spent quota, a bad request or a missing plan is thrown at once.
- `racing.Limits` holds the limits from the last answer, and `racing.Account.UsageAsync()` counts the calls by day and by endpoint.

The limits for each plan are on the [plans page](https://apihorseracing.com/pricing).

## Settings

```csharp
var patient = new HorseRacingClient(options: new HorseRacingClientOptions
{
    Timeout = TimeSpan.FromSeconds(30),            // for one call
    MaxRetries = 2,
    MaxRetryDelay = TimeSpan.FromMinutes(1),       // a longer wait is an exception instead
    Handler = null,                                // your own HttpMessageHandler, for a proxy
});
Console.WriteLine(patient);
```

Any path can also be asked for directly:

```csharp
var form = await racing.GetAsync("/v1/horses/{horse_id}/form", new Dictionary<string, object?> { ["horse_id"] = "hs_14RMTTR" });
Console.WriteLine($"{form.Rows.Count} runs");
```

## Questions

**Is there a free horse racing API?** Yes. A [free key](https://apihorseracing.com) reads yesterday's results, runners and meetings in every country, with no card.

**Does it cover flat racing and jumps?** Both. `runType` is `Flat`, `Hurdle`, `Chase` or `NH Flat`, and `racing.Reference.ValuesAsync()` lists every value.

**How far back do results go?** To January 2017 in full. A paid plan with the archive also holds some older races.

**Are the runner statistics safe for testing an idea on old races?** `racing.Races.RunnerStatsAsync()` counts only racing before the day of the race. Other statistics cover the dates you give them, so end those before the race you test.

**Is there a version for another language?** Yes: [PHP](https://github.com/APIHorseRacing/horse-racing-api-php), [R](https://github.com/APIHorseRacing/r-sdk), and [Python and Go](https://github.com/APIHorseRacing/horse-racing-api-sdk).

**Which fields does an answer have?** Each call's page in the [documentation](https://apihorseracing.com/documentation) shows a real answer. Read it with `Text`, `Int`, `Number` and `Bool`, or into a type of your own with `As`.

**Does it work in ASP.NET, Blazor and Unity?** It fits any program on .NET 8 or newer, so ASP.NET and Blazor on the server, yes. Register one client: `services.AddSingleton(new HorseRacingClient())`. In Blazor WebAssembly the key would reach every visitor, so ask from the server there. Unity does not run .NET 8.

**Can an AI assistant use it?** Yes. The API has its own [MCP server](https://apihorseracing.com/mcp-server) for Claude and other assistants.

**Something is wrong or missing.** For the data or your account, use the [support page](https://apihorseracing.com/support). For this client, open an [issue](https://github.com/APIHorseRacing/csharp-sdk/issues).

## Licence

The code is MIT licensed, see [LICENSE](LICENSE). The data is under the [API's terms](https://apihorseracing.com/terms).
