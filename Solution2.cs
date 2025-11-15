using System;

namespace HelloWorld
{
  class Solution
  {
  	public int solution(int[,] a)
    {
		int max = -1;
        for(int i = 0 ; i< a.GetLength(0) ;i++)
        {
          for(int j = 0 ; j< a.GetLength(1) ;j++)
          {
          	
          	for(int p = i+1 ; p < a.GetLength(0) ; p++)
            {
            	for(int q = 0 ; q<a.GetLength(1) ; q++)
                {
                	if(q!= j && (a[i,j] + a[p,q]) >=max) max =  a[i,j] + a[p,q];
                }
            }
          }
          
        }
        return max;
    }
    static void Main(string[] args)
    {
          Solution a = new Solution();
          
          int[,] aa = { {15,1,5} , {16,3,8} ,{2,6,4} };
			int s = a.solution(aa);
            Console.Write(s);
          
    }

        internal int solution(int[] a)
        {
            throw new NotImplementedException();
        }
    }
}