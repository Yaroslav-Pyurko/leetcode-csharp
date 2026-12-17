namespace LeetCode;

public class LC0200_NumberOfIslands
{
    private const char Land = '1';
    private const char Water = '0';

    public int NumIslands(char[][] grid)
    {
        var rows = grid.Length;
        var cols = grid[0].Length;
        var numIslands = 0;
        var pending = new Stack<(int Row, int Col)>();

        for (var row = 0; row < rows; row++)
        {
            for (var col = 0; col < cols; col++)
            {
                if (grid[row][col] != Land)
                {
                    continue;
                }

                numIslands++;
                SinkAndPush(grid, pending, row, col, rows, cols);

                while (pending.Count > 0)
                {
                    var (r, c) = pending.Pop();

                    SinkAndPush(grid, pending, r - 1, c, rows, cols);
                    SinkAndPush(grid, pending, r + 1, c, rows, cols);
                    SinkAndPush(grid, pending, r, c - 1, rows, cols);
                    SinkAndPush(grid, pending, r, c + 1, rows, cols);
                }
            }
        }

        return numIslands;
    }

    private static void SinkAndPush(
        char[][] grid, Stack<(int Row, int Col)> pending, int row, int col, int rows, int cols)
    {
        if ((uint)row >= (uint)rows || (uint)col >= (uint)cols || grid[row][col] != Land)
        {
            return;
        }

        grid[row][col] = Water;
        pending.Push((row, col));
    }
}
