using System.Text;

namespace aoc_csharp.puzzles;

public sealed class Day05 : PuzzleBaseLines
{

    public override string? FirstPuzzle()
    {
        var ruleStrings = Data.TakeWhile(line => !string.IsNullOrWhiteSpace(line)).ToList();
        var updateStrings = Data.SkipWhile(line => !string.IsNullOrWhiteSpace(line)).Skip(1).ToList();
        
        bool Validator(List<int> list, (int First, int Second) pair) => list.IndexOf(pair.First) < list.IndexOf(pair.Second);
        bool IsApplicable(List<int> list, (int First, int Second) pair) => list.Contains(pair.First) && list.Contains(pair.Second);
        var rules  = ruleStrings
            .Select(line => line
                .SplitAndMapToPair(int.Parse, "|"))
            .ToList();
        var updates = updateStrings.Select(line => line.Split(",").Select(int.Parse).ToList()).ToList();
        
        Printer.DebugMsg($"There are {rules.Count} rules.");
        Printer.DebugMsg($"There are {updates.Count} total updates.");

        var sumMedians = 0;
        foreach (var update in updates)
        {
            var isOrdered = rules.All(rule => !IsApplicable(update, rule) || Validator(update, rule));
            Printer.DebugMsg($"{update.ToListString()} was ordered? {isOrdered}");
            if (isOrdered)
            {
                var median = update[(update.Count - 1) / 2];
                sumMedians += median;
            }
        }
        
        return sumMedians.ToString();
    }

    public override string? SecondPuzzle()
    {
        var ruleStrings = Data.TakeWhile(line => !string.IsNullOrWhiteSpace(line)).ToList();
        var updateStrings = Data.SkipWhile(line => !string.IsNullOrWhiteSpace(line)).Skip(1).ToList();
        
        bool Validator(List<int> list, (int First, int Second) pair) => list.IndexOf(pair.First) < list.IndexOf(pair.Second);
        bool IsApplicable(List<int> list, (int First, int Second) pair) => list.Contains(pair.First) && list.Contains(pair.Second);
        var rules  = ruleStrings
            .Select(line => line
                .SplitAndMapToPair(int.Parse, "|"))
            .ToList();
        var updates = updateStrings.Select(line => line.Split(",").Select(int.Parse).ToList()).ToList();
        
        Printer.DebugMsg($"There are {rules.Count} rules.");
        Printer.DebugMsg($"There are {updates.Count} total updates.");

        var sumMedians = 0;
        foreach (var update in updates)
        {
            var rulesForLine = rules.All(rule => !IsApplicable(update, rule);
            var isOrdered = rules.All(rule => !IsApplicable(update, rule) || Validator(update, rule));
            Printer.DebugMsg($"{update.ToListString()} was ordered? {isOrdered}");
            if (isOrdered)
            {
                var median = update[(update.Count - 1) / 2];
                sumMedians += median;
            }
            else
            {
                
            }
        }
        
        return sumMedians.ToString();
    }
}