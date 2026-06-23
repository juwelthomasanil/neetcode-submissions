public class Solution {
    public bool IsPalindrome(int x) {
        if(x<0)
            return false;
        
        int y=x;
        long sum=0;
        while(y>0)
        {
            int t=y%10;
            sum=sum*10+t;
            y=y/10;
        }

    if((long)x==sum)
        return true;
    else
        return false;    
    }
}