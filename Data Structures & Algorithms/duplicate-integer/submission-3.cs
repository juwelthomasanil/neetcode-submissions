public class Solution {
    public bool hasDuplicate(int[] nums) {
        HashSet<int> map= new HashSet<int>();

foreach(int num in nums)
{
        map.Add(num);

}
        if(map.Count<nums.Length)
            return true;
        else
            return false;
         
    }
}