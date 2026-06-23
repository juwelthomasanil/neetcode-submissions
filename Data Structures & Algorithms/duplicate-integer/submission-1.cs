public class Solution {
    public bool hasDuplicate(int[] nums) {
        HashSet<int> noduplicate = new HashSet<int>();
        for(int i=0;i<nums.Length;i++)
        {
            if(noduplicate.Contains(nums[i]))
                return true;
            noduplicate.Add(nums[i]);
        }
        
        return false;
            
    }
}
