using System.Text.Json;
using System.Text.RegularExpressions;

namespace aoc_csharp.puzzles;

public sealed partial class Day03 : PuzzleBaseText
{
    public override string? FirstPuzzle()
    {
        var matches = MulRegex().Matches(Data);

        var sum = matches
            .Select(match => match.Value.Replace("mul(", "").Replace(")", "").SplitAndMapToPair(int.Parse))
            .Select(pair => pair.First * pair.Second)
            .Sum();
        Printer.DebugMsg($"Matches ({matches.Count}) add up to {sum}");
        return sum.ToString();
    }

    public override string? SecondPuzzle()
    {
        var matches = DoDontMulRegex().Matches(Data);

        var isDoContext = true;
        var validMatches = new List<string>();
        foreach (Match match in matches)
        {
            if (match.Value.StartsWith("don't()")) isDoContext = false;
            else if (match.Value.StartsWith("do()")) isDoContext = true;
            else if(!isDoContext) continue;
            else validMatches.Add(match.Value);
        }
        var sum = validMatches
            .Select(match => match.Replace("mul(", "").Replace(")", "").SplitAndMapToPair(int.Parse))
            .Select(pair => pair.First * pair.Second)
            .Sum();
        Printer.DebugMsg($"Matches ({validMatches.Count}) add up to {sum}");
        return sum.ToString();
    }

    [GeneratedRegex(@"mul\(\d{1,3},\d{1,3}\)", RegexOptions.Compiled)]
    private static partial Regex MulRegex();
    [GeneratedRegex(@"mul\(\d{1,3},\d{1,3}\)|do\(\)|don't\(\)", RegexOptions.Compiled)]
    private static partial Regex DoDontMulRegex();
}