using Extension_task;
using System;
namespace Extension_task
{
    public static class Extension
    {
        public static int power(this int a, int b)
        {
            int s = 1;
            for (int i = 0; i < b; i++)
            {
                s *= a;
                
            }
            return s;

        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        int a = 3;
        int pow = a.power(4);    
        Console.WriteLine(pow);
    }
}











