// Yesterday's racing, course by course. Works on the free key.
//
// Run: HORSE_RACING_API_KEY=... dotnet run --project examples/Quickstart -- GB
using HorseRacing;

using var racing = new HorseRacingClient();

var meetings = (await racing.Results.YesterdayAsync(region: args.Length > 0 ? args[0] : "GB")).Rows;
foreach (var m in meetings)
{
    Console.WriteLine($"\n{m.Text("course")}, {m.Text("region")}");
    foreach (var r in m.Rows("races"))
    {
        Console.WriteLine($"  {r.Text("time")}  {r.Text("distance"),-10} {r.Int("runners"),2} runners  {r.Text("name")}");
    }
}
if (meetings.Count == 0)
{
    Console.WriteLine("No races were run yesterday.");
}
