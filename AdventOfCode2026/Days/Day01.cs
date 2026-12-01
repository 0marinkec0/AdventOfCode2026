using AdventOfCode2026.Common;

namespace AdventOfCode2026.Days;

internal class Day01 : IDay
{
    public void SolvePart1(string input)
    {
        var inputNumbers = GetAllNumbersByLine(input);

        Dictionary<int, int> numbers = new Dictionary<int, int>();

        foreach (var item in inputNumbers)
        {
            if (numbers.ContainsKey(item))
                numbers[item] += 1;

            else numbers[item] = 1;    
        }

        var sum = numbers.OrderByDescending(x => x.Value).Take(3).Select(x=>x.Key).Aggregate((x,y)=>x*y);

        Console.WriteLine(sum);

    }

    public void SolvePart2(string input)
    {
        var inputNumbers = GetAllNumbersByLine(input);

        Dictionary<int, int> numbers = new Dictionary<int, int>();

        foreach (var item in inputNumbers)
        {
            if (numbers.ContainsKey(item))
                numbers[item] += 1;

            else numbers[item] = 1;
        }

        var sum = numbers.OrderBy(x => x.Value).Take(3).Select(x => x.Key).Aggregate((x, y) => x * y);

        Console.WriteLine(sum);
    }


    private List<int> GetAllNumbersByLine(string input)
    {
        return File.ReadAllLines(input).Select(int.Parse).ToList();
    }
}
