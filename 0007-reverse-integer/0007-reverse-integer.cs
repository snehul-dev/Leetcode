public class Solution {
    public int Reverse(int x) {
        int rev = 0;
       while(x != 0){
        int val = x % 10;
        if (rev > int.MaxValue / 10 ||
                (rev == int.MaxValue / 10 && val > 7))
            {
                return 0;
            }

            if (rev < int.MinValue / 10 ||
                (rev == int.MinValue / 10 && val < -8))
            {
                return 0;
            }
        rev = rev*10 + val;
        x = x/10;
       }
     return rev;

    }
}