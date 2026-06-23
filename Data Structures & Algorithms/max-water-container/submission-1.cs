public class Solution {
    public int MaxArea(int[] height) {
        int res=0;
        for(int i=0;i<height.Length;i++)
        {
            for(int j=i+1;j<height.Length;j++)
            {
                int width=j-i;
                int min=Math.Min(height[i],height[j]);
                int r=min*width;

                if(r>res)
                    res=r;

            }

        }
        return res;
    }
}