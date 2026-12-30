// Where a trainer wins most, as bars. Needs the Analyst plan.
//
// Run: HORSE_RACING_API_KEY=... dotnet run --project examples/TrainerCourses -- tr_E25224
using HorseRacing;

using var racing = new HorseRacingClient();

var trainer = (await racing.Trainers.CoursesAsync(args.Length > 0 ? args[0] : "tr_E25224", minRuns: 20)).Row;
Console.WriteLine($"{trainer.Text("trainer")}, courses with 20 runners or more\n");
var best = trainer.Rows("course").OrderByDescending(c => c.Number("win_pct") ?? 0).Take(15).ToList();
foreach (var c in best)
{
    var share = c.Number("win_pct") ?? 0;
    Console.WriteLine($"{c.Text("course"),-22} {new string('#', (int)Math.Round(100 * share)),-42} {100 * share:F1}% of {c.Int("runs")}");
}
if (best.Count == 0)
{
    Console.WriteLine("No course with that many.");
}
