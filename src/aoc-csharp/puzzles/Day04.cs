using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;

namespace aoc_csharp.puzzles;

public sealed partial class Day04 : PuzzleBaseLines
{
    [GeneratedRegex(@"(?=(XMAS|SAMX))", RegexOptions.Compiled)]
    private static partial Regex XmasRegex();
    public override string? FirstPuzzle()
    {
        var grid = Data.Select(line => line.ToArray()).ToArray();
        var countHorizontal = Data.Sum(line => XmasRegex().Matches(line).Count);
        Printer.DebugMsg("Normal grid");
        Printer.DebugMsg(grid.AsPrintable());

        var gridTransposed = grid.Transpose();
        var countVertical = gridTransposed.Sum(line => XmasRegex().Matches(new string(line)).Count);
        Printer.DebugMsg("Transposed grid");
        Printer.DebugMsg(gridTransposed.AsPrintable());
        
        var smoothedGrid = grid.As2dArray();

        var diagonalLinesDown = smoothedGrid.GetDiagonalLinesDown();
        var diagonalLinesUp = smoothedGrid.GetDiagonalLinesUp();
        
        var countDiagonalDown = diagonalLinesDown.Sum(line => XmasRegex().Matches(new string(line.ToArray())).Count);
        var countDiagonalUp = diagonalLinesUp.Sum(line => XmasRegex().Matches(new string(line.ToArray())).Count);
        
        var times = countHorizontal + countVertical + countDiagonalDown + countDiagonalUp;
        Printer.DebugMsg($"The term XMAS appeared {times} times");
        Printer.DebugMsg($"[{countHorizontal},{countVertical},{countDiagonalDown},{countDiagonalUp}]");
        Printer.DebugMsg($"Diagonals: {diagonalLinesDown.Select(line => new string(line.ToArray())).ToListString("\n", "\n", "\n")}");
        Printer.DebugMsg($"DiagonalsTransposed: {diagonalLinesUp.Select(line => new string(line.ToArray())).ToListString("\n", "\n", "\n")}");
        return times.ToString();
    }

    public override string? SecondPuzzle()
    {
        var grid = Data.Select(line => line.ToArray()).ToArray();
        var smoothedGrid = grid.As2dArray();

        var height = smoothedGrid.GetLength(0);
        var width = smoothedGrid.GetLength(1);

        var numMasXes = 0;
        for (int row = 1; row < height - 1; row++)
        {
            for (int col = 1; col < width - 1; col++)
            {
                if (smoothedGrid[row, col] != 'A') continue;
                var topLeft = smoothedGrid[row - 1, col - 1];
                var topRight = smoothedGrid[row - 1, col + 1];
                var bottomLeft = smoothedGrid[row + 1, col - 1];
                var bottomRight = smoothedGrid[row + 1, col + 1];
                
                var hasDownDiag = topLeft == 'M' && bottomRight == 'S' || topLeft == 'S' && bottomRight == 'M';
                var hasUpDiag = topRight == 'M' && bottomLeft == 'S' || topRight == 'S' && bottomLeft == 'M';

                if (hasDownDiag && hasUpDiag) numMasXes++;
            }
        }
        Printer.DebugMsg($"MAS-Xes appeared {numMasXes} times");
        return numMasXes.ToString();
    }
}