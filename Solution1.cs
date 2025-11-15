using System;

namespace HelloWorld
{
  class Program
  {
  	public void Write()
    {
    	Console.WriteLine(":");
	}
    static void Main(string[] args)
    {
    	string s = "codility";
        int removeIndex = s.Length-1;
        for(int i =0 ; i < s.Length -1 ; i++)
        {
        	if(s[i] >= s[i+1])
            {
            removeIndex = i;
            break;
            }
        }
        for(int i = 0 ; i< s.Length ; i++)
        {
        if(i != removeIndex ) Console.Write(s[i]);
		}
        
    }
  }
}