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

        var dicBox = new Dictionary<int, HashSet<char>>(); 

        for(int i = 0; i < board.Length; i++)
        {                       
            for(int j = 0; j < board[i].Length; j++)
            {
                var c = board[i][j];
                var key = (i / 3) * 3 + (j / 3);

                if(c == '.')
                {
                    continue;
                }
                if(dicBox.ContainsKey(key))
                {
                    if(dicBox[key].Contains(c))
                    {
                        return false;
                    }
                    else
                    {
                        dicBox[key].Add(c);
                    }
                }
                else
                {
                    dicBox[key] = new HashSet<char>();
                    dicBox[key].Add(c);
                }
               
            }
        }

        return true;

    }
}
