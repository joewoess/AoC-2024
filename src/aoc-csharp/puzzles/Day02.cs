using System.Runtime.InteropServices;

namespace aoc_csharp.puzzles;

public sealed class Day02 : PuzzleBaseLines
{
    private static readonly Func<List<int>, bool> IsGradualSlopeAsc = ints => ints.PairWithNext().All(pair => pair.From - pair.To < 0);
    private static readonly Func<List<int>, bool> IsGradualSlopeDesc = ints => ints.PairWithNext().All(pair => pair.From - pair.To > 0);
    private static readonly Func<List<int>, int, bool> NoBigDifference = (ints, max) => ints.PairWithNext().All(pair => Math.Abs(pair.From - pair.To).Between(1, 3, true));
    public override string? FirstPuzzle()
    {
        var reports = Data
            .Select(line => line.Split(" ").Select(int.Parse).ToList())
            .Select(report => (IsGradualSlopeAsc(report) || IsGradualSlopeDesc(report)) && NoBigDifference(report, 3))
            .Count(safe => safe);

        Printer.DebugMsg($"Total safe reports: {reports}");
        return reports.ToString();
    }

    public override string? SecondPuzzle()
    {
        var reportsWithSafety = Data
            .Select(line => line.Split(" ").Select(int.Parse).ToList())
            .Select(report => (Report: report, Safe: (IsGradualSlopeAsc(report) || IsGradualSlopeDesc(report)) && NoBigDifference(report, 3)))
            .ToList();
        Printer.DebugMsg($"Total safe reports without dampener: {reportsWithSafety.Count(r => r.Safe)}");

        // variant without for(;;) loops
        // foreach (var ((report, safe), index) in reportsWithSafety.WithIndex().ToList())
        // {
        //     if (safe) continue;
        //     var variants = Util.Range(0, report.Count - 1)
        //         .Select(removeAt => 
        //             report.Take(removeAt)
        //             .Concat(report.Skip(removeAt + 1))
        //             .ToList())
        //         .ToList();
        //     
        //     if(variants.Any(variant => (IsGradualSlopeAsc(variant) || IsGradualSlopeDesc(variant)) && NoBigDifference(variant, 3)))
        //     {
        //         reportsWithSafety[index] = reportsWithSafety[index] with { Safe = true };
        //     }
        // }
        // Printer.DebugMsg($"Total safe reports after dampener: {reportsWithSafety.Count(r => r.Safe)}");
        
        for (int rIdx = 0; rIdx < reportsWithSafety.Count; rIdx++)
        {
            if (reportsWithSafety[rIdx].Safe) continue;
            for (int idx = 0; idx < reportsWithSafety[rIdx].Report.Count; idx++)
            {
                var variant = 
                    reportsWithSafety[rIdx].Report.Take(idx)
                        .Concat(reportsWithSafety[rIdx].Report.Skip(idx + 1))
                        .ToList();
                
                if ((IsGradualSlopeAsc(variant) || IsGradualSlopeDesc(variant)) && NoBigDifference(variant, 3))
                {
                    reportsWithSafety[rIdx] = reportsWithSafety[rIdx] with { Safe = true };
                }
            }
        }

        var numSafe = reportsWithSafety.Count(r => r.Safe);
        Printer.DebugMsg($"Total safe reports after dampener: {numSafe}");
        return numSafe.ToString();    
    }
}