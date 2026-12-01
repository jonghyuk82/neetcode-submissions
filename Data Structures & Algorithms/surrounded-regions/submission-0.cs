public class Solution {
    public void Solve(char[][] board) {
        var rows = board.Length;
        var cols = board[0].Length;

        for(int i = 0; i < rows; i++)
        {
            for(int j = 0; j < cols; j++)
            {
                if(i == 0 || i == rows - 1 || j == 0 || j == cols - 1)
                {            
                    Search(i, j); 
                }
            }
        }

        for(int i = 0; i < rows; i++)
        {
            for(int j = 0; j < cols; j++)
            {
                var c = board[i][j];

                if(c == '#')
                {
                    board[i][j] = 'O';
                }   
                else if (c == 'O')
                {
                    board[i][j] = 'X';
                }                      
            }
        }

        void Search(int row, int col)
        {
            var c = board[row][col];

            if(c != 'O')
            {
                return;
            }

            board[row][col] = '#';

            if(row > 0)
            {
                Search(row - 1, col);
            }
            if(row < board.Length - 1)
            {
                Search(row + 1, col);
            }
            if(col > 0)
            {
                Search(row, col - 1);
            }
            if(col < board[row].Length - 1)
            {
                Search(row, col + 1);
            }            
        }
    }
}
