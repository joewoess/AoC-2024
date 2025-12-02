using System.Data;
using System.Text;

namespace aoc_csharp.helper;

public static class Grids
{
    /** Maps a generic dictionary to a multidimensional grid with a given mapper function */
    public static TGrid[,] AsGrid<TGrid, TMap>(this Dictionary<Point, TMap> map, Func<TMap?, TGrid> mapper)
    {
        var minX = map.Keys.Min(p => p.X);
        var maxX = map.Keys.Max(p => p.X);
        var minY = map.Keys.Min(p => p.Y);
        var maxY = map.Keys.Max(p => p.Y);
        var width = maxX - minX + 1;
        var height = maxY - minY + 1;
        var grid = new TGrid[height, width];

        for (var lineIdx = 0; lineIdx < height; lineIdx++)
        {
            for (var posIdx = 0; posIdx < width; posIdx++)
            {
                grid[lineIdx, posIdx] = mapper(map.GetValueOrDefault(new Point(minX + posIdx, minY + lineIdx)));
            }
        }

        return grid;
    }

    /** Converts a generic point dictionary to a printable string via PointDictToGrid */
    public static string AsPrintable<TGrid, TMap>(this Dictionary<Point, TMap> map, Func<TMap?, TGrid> mapper) => AsPrintable(AsGrid(map, mapper));

    /** Converts a generic multidimensional array to a printable string */
    public static string AsPrintable<TGrid>(this TGrid[,] grid, Func<TGrid, string>? mapper = null, string? separator = null, int? padLength = null,
        string defaultWithoutMapper = "", string? lineSeparator = "\n")
    {
        return AsPrintable(grid.AsJaggedArray(), mapper, separator, padLength, defaultWithoutMapper, lineSeparator);
    }

    /** Converts a generic jagged array to a printable string */
    public static string AsPrintable<TGrid>(this TGrid[][] grid, Func<TGrid, string>? mapper = null, string? separator = null, int? padLength = null,
        string defaultWithoutMapper = "", string? lineSeparator = "\n")
    {
        var result = new StringBuilder();
        var line = new StringBuilder();

        mapper ??= t => t?.ToString() ?? defaultWithoutMapper;

        for (var lineIdx = 0; lineIdx < grid.Length; lineIdx++)
        {
            line.Clear();
            for (var posIdx = 0; posIdx < grid[lineIdx].Length; posIdx++)
            {
                var val = grid[lineIdx][posIdx];
                var mapping = mapper?.Invoke(val) ?? defaultWithoutMapper;
                line.Append(padLength is not null
                    ? mapping.PadLeft(padLength.Value)
                    : mapping);

                if (separator is not null) line.Append(separator);
            }

            result.Append(line);
            if (lineSeparator is not null) result.Append(lineSeparator);
        }

        return result.ToString();
    }

    /** Converts a multidimensional array to a jagged array */
    public static T[][] AsJaggedArray<T>(this T[,] twoDimensionalArray)
    {
        var rowsFirstIndex = twoDimensionalArray.GetLowerBound(0);
        var rowsLastIndex = twoDimensionalArray.GetUpperBound(0);
        var numberOfRows = rowsLastIndex - rowsFirstIndex + 1;

        var columnsFirstIndex = twoDimensionalArray.GetLowerBound(1);
        var columnsLastIndex = twoDimensionalArray.GetUpperBound(1);
        var numberOfColumns = columnsLastIndex - columnsFirstIndex + 1;

        var jaggedArray = new T[numberOfRows][];
        for (var lineIdx = 0; lineIdx < numberOfRows; lineIdx++)
        {
            jaggedArray[lineIdx] = new T[numberOfColumns];

            for (var posIdx = 0; posIdx < numberOfColumns; posIdx++)
            {
                jaggedArray[lineIdx][posIdx] = twoDimensionalArray[lineIdx + rowsFirstIndex, posIdx + columnsFirstIndex];
            }
        }

        return jaggedArray;
    }
    
    /** Converts a jagged array to a multidimensional array filling any empty spaces with a default value */
    public static T?[,] As2dArray<T>(this T[][] jaggedArray, T? defaultValue = default)
    {
        var rows = jaggedArray.Length;
        var maxColumns = jaggedArray.Max(row => row.Length);

        var grid2d = new T?[rows, maxColumns];
        for (var lineIdx = 0; lineIdx < rows; lineIdx++)
        {
            for (var posIdx = 0; posIdx < maxColumns; posIdx++)
            {
                if (posIdx >= jaggedArray[lineIdx].Length) grid2d[lineIdx, posIdx] = defaultValue;
                else grid2d[lineIdx, posIdx] = jaggedArray[lineIdx][posIdx];
            }
        }
        return grid2d;
    }

    /** Non-generic version of PointDictToGrid for getting a grid with empty spaces as emptySpace */
    public static char[,] AsCharGrid(this Dictionary<Point, char> map, char emptySpace = '.') => AsGrid(map, c => c == 0 ? emptySpace : c);

    /** Set Area inside grid to value provided by the mapper function. The Area will be clamped to the size of the grid **/
    public static TGrid[,] SetArea<TGrid>(this TGrid[,] grid, Point from, Point to, Func<TGrid, TGrid> mapper)
    {
        var minX = Math.Max(Math.Min(from.X, to.X), 0);
        var maxX = Math.Min(Math.Max(from.X, to.X), grid.GetLength(0) - 1);
        var minY = Math.Max(Math.Min(from.Y, to.Y), 0);
        var maxY = Math.Min(Math.Max(from.Y, to.Y), grid.GetLength(1) - 1);

        for (var lineIdx = minY; lineIdx <= maxY; lineIdx++)
        {
            for (var posIdx = minX; posIdx <= maxX; posIdx++)
            {
                grid[lineIdx, posIdx] = mapper(grid[lineIdx, posIdx]);
            }
        }

        return grid;
    }
    
    /** Transposes the grid **/
    public static TGrid[,] Transpose<TGrid>(this TGrid[,] grid)  
    {  
        var rows = grid.GetLength(0);  
        var columns = grid.GetLength(1);  
  
        var result = new TGrid[columns, rows];
        for (var c = 0; c < columns; c++)
        {
            for (var r = 0; r < rows; r++)  
            {  
                result[c, r] = grid[r, c];  
            }
        }
        return result;  
    }
    public static TGrid?[][] Transpose<TGrid>(this TGrid[][] grid, TGrid? defaultValueIfJagged = default)
    {
        var rows = grid.Length;  
        var maxColumns = grid.Max(line => line.Length);
  
        var result = new TGrid?[maxColumns][];
        for (var c = 0; c < maxColumns; c++)
        {
            result[c] = new TGrid?[rows];
            for (var r = 0; r < rows; r++)
            {
                if (c > grid[r].Length) result[c][r] = defaultValueIfJagged;
                else result[c][r] = grid[r][c];
            } 
        }
        return result; 
    }
    /** Gets all diagonal lines from top-left to bottom-right **/
    public static List<List<TGrid>> GetDiagonalLinesDown<TGrid>(this TGrid[,] grid)
    {
        var lines = new List<List<TGrid>>();
        var normalRowLength = grid.GetLength(0);
        var normalColLength = grid.GetLength(1);

        // First half left of center diagonal
        for (int row = 0; row < normalRowLength; row++)
        {
            var diagonal = new List<TGrid>();
            for (int r = row, c = 0; r < normalRowLength && c < normalColLength; r++, c++)
            {
                diagonal.Add(grid[r, c]);
            }
            lines.Add(diagonal);
        }
        // Second half right of center diagonal
        for (int startCol = 1; startCol < normalColLength; startCol++)
        {
            var diagonal = new List<TGrid>();
            for (int r = 0, c = startCol; r < normalRowLength && c < normalColLength; r++, c++)
            {
                diagonal.Add(grid[r, c]);
            }
            lines.Add(diagonal);
        }

        return lines;
    }
    /** Gets all diagonal lines from top-right to bottom-left **/
    public static List<List<TGrid>> GetDiagonalLinesUp<TGrid>(this TGrid[,] grid)
    {
        var lines = new List<List<TGrid>>();
        var normalRowLength = grid.GetLength(0);
        var normalColLength = grid.GetLength(1);

        // First half left of center diagonal
        for (int row = 0; row < normalRowLength; row++)
        {
            var diagonal = new List<TGrid>();
            for (int r = row, c = normalColLength - 1; r < normalRowLength && c >= 0; r++, c--)
            {
                diagonal.Add(grid[r, c]);
            }
            lines.Add(diagonal);
        }
        // Second half right of center diagonal
        for (int col = normalColLength - 2; col >= 0; col--)
        {
            var diagonal = new List<TGrid>();
            for (int r = 0, c = col; r < normalRowLength && c >= 0; r++, c--)
            {
                diagonal.Add(grid[r, c]);
            }
            lines.Add(diagonal);
        }

        return lines;
    }

}