public class Solution {
    public bool IsValidSudoku(char[][] board) {                        

        for(int i = 0; i < board.Length; i++)
        {
            var hashRow = new HashSet<char>();

            for(int j = 0; j < board[i].Length; j++)
            {
                var c = board[i][j];

                if(c == '.')
                {
                    continue;
                }
                if(hashRow.Contains(c))
                {
                    return false;
                }

                hashRow.Add(c);
            }
        }

        

        for(int i = 0; i < 9; i++)
        {
            var hashCol = new HashSet<char>();

            for(int j = 0; j < board.Length; j++)
            {
                var c = board[j][i];

                if(c == '.')
                {
                    continue;
                }
                if(hashCol.Contains(c))
                {
                    return false;
                }                

                hashCol.Add(c);
            }
        }        

        for (int row = 0; row < 9; row += 3)
        {
            for (int col = 0; col < 9; col += 3)
            {
                var hashBox = new HashSet<char>();

                for (int i = row; i < row + 3; i++)
                {
                    for (int j = col; j < col + 3; j++)
                    {
                        var c = board[i][j];

                        if (c == '.')
                            continue;

                        if (hashBox.Contains(c))
                            return false;

                        hashBox.Add(c);
                    }
                }
            }
        }

        return true;

    }
}
