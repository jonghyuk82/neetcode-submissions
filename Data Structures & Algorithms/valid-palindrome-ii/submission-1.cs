public class Solution {
    public bool ValidPalindrome(string s) {
        var left = 0; 
        var right = s.Length - 1;
        var count = 0;

        while(left <= right)
        {
            var c1 = s[left];
            var c2 = s[right];

            if(c1 != c2)
            {
                return IsPalindrome(left + 1, right) || IsPalindrome(left, right - 1);
            }
            else
            {
                left++;
                right--; 
            }                       
        }

        return true;

        bool IsPalindrome(int left, int right)
        {
            while(left <= right)
            {
                var c1 = s[left];
                var c2 = s[right];

                if(c1 != c2)
                {
                    return false;
                }

                left++;
                right--;
            }

            return true;
        }
    }
}