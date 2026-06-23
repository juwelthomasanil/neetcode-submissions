public class Solution {
    public int MaxArea(int[] heights) {
        int maxres=0;
        for(int i=0;i<heights.Length;i++)
        {
            for(int j=i+1;j<heights.Length;j++)
            {
                int width=j-i;
                int min=Math.Min(heights[i],heights[j]);

                int res= width*min;

                if(res>maxres)
                    maxres=res;;
            }
        }
        return maxres;
    }
}
