public class Solution {
    public List<List<int>> Permute(int[] nums) {
        var result = new List<List<int>>();
        var hash = new HashSet<int>();
        var list = new List<int>();

        Search();

        return result;

        void Search()
        {
            if(list.Count == nums.Length)
            {
                result.Add(new List<int>(list));
                return;
            }

            for(int i = 0; i < nums.Length; i++)
            {
                var num = nums[i];

                if(hash.Contains(num))
                {
                    continue;
                }

                list.Add(num);
                hash.Add(num);
                Search();
                hash.Remove(num);
                list.RemoveAt(list.Count - 1);
            }
        }
    }
}
