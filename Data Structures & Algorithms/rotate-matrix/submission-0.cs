public class Solution {
    public void Rotate(int[][] matrix) {
        for(int row = 0; row < matrix.Length; row++)
        {
            for(int col = row + 1; col < matrix[row].Length; col++)
            {
                var p1 = matrix[row][col];
                var p2 = matrix[col][row];

                matrix[row][col] = p2;
                matrix[col][row] = p1;
            }            
        }

        for(int row = 0; row < matrix.Length; row++)
        {
            var left = 0;
            var right = matrix[row].Length - 1;

            while(left < right)
            {
                var val1 = matrix[row][left];
                var val2 = matrix[row][right];

                matrix[row][left] = val2;
                matrix[row][right] = val1;

                left++;
                right--;
            }
        }
    }
}
