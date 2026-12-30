// One race: the conditions and the finishing order. Works on the free key for a race run yesterday.
//
// Run: HORSE_RACING_API_KEY=... dotnet run --project examples/RaceResult -- rc_3158DA0
using HorseRacing;

using var racing = new HorseRacingClient();

var race = (await racing.Races.GetAsync(args.Length > 0 ? args[0] : "rc_3158DA0")).Row;
Console.WriteLine($"{race.Text("course")}, {race.Text("date")} {race.Text("time")}\n{race.Text("name")}\n{race.Text("distance")}, {race.Text("going") ?? "going not known"}\n");
foreach (var r in race.Rows("runners").OrderBy(r => r.Int("position") ?? 999))
{
    Console.WriteLine($"{r.Text("position") ?? "-",3}  {r.Text("horse"),-26} {r.Text("jockey"),-24} {r.Text("trainer")}");
}
