public class Solution {
    public bool IsAnagram(string s, string t) {
            if(s.Length!=t.Length)
                return false;

            Dictionary<char,int> map= new Dictionary<char,int>();

            foreach(char a in s)
            {
                if(!map.ContainsKey(a))                
                    map[a]=1;
                else    
                    map[a]++;
            }    


             foreach(char a in t)
            {
                if(map.ContainsKey(a))                
                    map[a]--;
                else    
                    return false;

                if(map[a]<0)
                    return false;
            }    
    return true;
    }
}
