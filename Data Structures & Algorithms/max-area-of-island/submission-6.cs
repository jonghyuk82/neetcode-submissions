public class Solution {
    public int MaxAreaOfIsland(int[][] grid) {
        var max = 0;
        

        for(int i = 0; i < grid.Length; i++)
        {
            for(int j = 0; j < grid[i].Length; j++)
            {
                var current = Search(i, j);          

                max = Math.Max(max, current);      
            }
        }

        return max;

        int Search(int row, int col)
        {
            var curr = grid[row][col];

            if(curr == 0)
            {
                return 0;
            }

            grid[row][col] = 0;            
            var up = 0;
            var down = 0;
            var left = 0;
            var right = 0;

            if(row > 0)
            {
                up = Search(row - 1, col);                                
            }
            if(row < grid.Length - 1)
            {
                down = Search(row + 1, col);                
            }
            if(col > 0)
            {
                left = Search(row, col - 1);                
            }
            if(col < grid[row].Length - 1)
            {
                right = Search(row, col + 1);                
            }

            return up + down + left + right + 1;
        }
    }
}
