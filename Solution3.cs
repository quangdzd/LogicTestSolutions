using System;
using System.Collections.Generic;


namespace HelloWorld
{
  class Solution3
    {
        public int solution(int[] a)
        {
            int[] b = new int[a.Length +1];
            Queue<int> queue = new Queue<int>();
            
            
            int sum = 0;
            for(int i = 0 ; i< a.Length ; i++ )
            {	
                b[a[i]]+= 1;
            }
            for(int i = 0 ; i< b.Length ; i++ )
            {	
                if(b[i] > 1)
                {
                    while(b[i] != 1)
                    {
                        queue.Enqueue(i);
                        b[i] -=1;
                    }
                }
                
            }
            for(int i = 1 ; i< b.Length ; i++ )
            {	
                if(b[i] == 0)
                {
                    sum += Math.Abs(i - queue.Dequeue());
                }
                
            }
            
            if(sum > 1000000000) sum = -1;
            return sum;	
            
        }
    static void Main(string[] args)
    {
      Solution s = new Solution();
      int[] aaaa = {1,2,1};
      int result = s.solution(aaaa);
      Console.Write(result);
    }
  }
}