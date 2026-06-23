public class Solution {
    public bool IsPalindrome(int x) {
        int y=x;
        string s=x.ToString();
        char[] arr=s.ToCharArray();
        Array.Reverse(arr);

        string rev=new string(arr);
        return s==rev;
    }
}