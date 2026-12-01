using AdventOfCode2026.Common;
using AdventOfCode2026.Days;

if (args.Length == 0)
{
    Console.WriteLine("Usage: dotnet run -- [day] [part]");
    return;
}

int day = int.Parse(args[0]);
int? part = args.Length > 1 ? int.Parse(args[1]) : null;

var days = new Dictionary<int, IDay>
{
    { 1, new Day01() },
    { 2, new Day02() }
};

if (!days.TryGetValue(day, out var solver))
{
    Console.WriteLine($"Day {day} is not implemented yet.");
    return;
}

string inputPath = Path.Combine(AppContext.BaseDirectory, "Inputs", $"Day{day:00}.txt");

if (!File.Exists(inputPath))
{
    Console.WriteLine($"Input file not found: {inputPath}");
    return;
}

//var input = File.ReadAllLines(inputPath).ToList();

if (part == null || part == 1)
    solver.SolvePart1(inputPath);

if (part == null || part == 2)
    solver.SolvePart2(inputPath);