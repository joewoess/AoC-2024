using System.Diagnostics;

namespace aoc_csharp.puzzles;

public sealed class Day01 : PuzzleBaseLines
{
    public override string? FirstPuzzle()
    {
        var lists = Data
            .Select(line => line.SplitAndMapToPair(int.Parse, "   "))
            .Aggregate((new List<int>(), new List<int>()), (aggr, item) =>
            {
                aggr.Item1.Add(item.First);
                aggr.Item2.Add(item.Second);
                return aggr;
            });
        lists.Item1.Sort();
        lists.Item2.Sort();
        
        Debug.Assert(lists.Item1.Count == lists.Item2.Count);
        
        var distance = lists.Item1
            .Select((item, idx) => Math.Abs(lists.Item2[idx] - item))
            .Sum();
        Printer.DebugMsg($"Distance: {distance}");
        return distance.ToString();
    }

    public override string? SecondPuzzle()
    {
        var lists = Data
            .Select(line => line.SplitAndMapToPair(int.Parse, "   "))
            .Aggregate((new List<int>(), new List<int>()), (aggr, item) =>
            {
                aggr.Item1.Add(item.First);
                aggr.Item2.Add(item.Second);
                return aggr;
            });

        var similarityScore = lists.Item1
            .Select(first => first * lists.Item2.Count(second => second == first))
            .Sum();
        Printer.DebugMsg($"SimilarityScore: {similarityScore}");
        return similarityScore.ToString();
    }
}