using System.IO;
using System;

public static class Day01
 {
    public static void Run()
    {
        var lines = File.ReadAllLines("inputs/day01.txt");
        int dial = 50;
        
        int count_of_zeros = 0;

      

      


        foreach (var line in lines)
        {
            char dir = line[0];
            int steps = int.Parse(line.Substring(1));

            for (int i = 0; i < steps; i++)
            {
                if (dir == 'L')
                {
                    dial--;
                    if (dial < 0) dial += 100;
                }
                else if (dir == 'R')
                {
                    dial++;
                    if (dial > 99) dial = 0;
                }
                if (dial == 0) count_of_zeros++;
            }
           


        }
        Console.WriteLine(count_of_zeros);
        
        
    }
}