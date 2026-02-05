using System;

class GfG {
    public static void printTable(int n) 
    {
        for (int i = 1; i <= 10 ; ++i)
        {
            Console.WriteLine(n + "*" + i + "=" + n*i);
        }
    }
  
    public static void Main()  
    { 
        int n = 10;
        GfG.printTable(n);
    }
}