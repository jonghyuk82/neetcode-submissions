public class Solution {
    public int FindChampion(int n, int[][] edges) {
        var weak = new HashSet<int>();
        var result = new List<int>();

        for(int i = 0; i < edges.Length; i ++)
        {
            var w = edges[i][1];

            if(!weak.Contains(w))
            {
                weak.Add(w);
            }
        }

        for(int i = 0; i < n; i++)
        {
            if(!weak.Contains(i))
            {
                result.Add(i);
            }
        }

        return result.Count == 1 ? result[0] : -1;

    }
}
