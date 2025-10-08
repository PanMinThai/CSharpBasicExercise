using DataAnalyserSolution.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAnalyserSolution.Services
{
    public class ConsoleOutputService : IOutputService
    {
        public void Display(IEnumerable<KeyValuePair<string, int>> results)
        {
            Console.WriteLine("Top 10 most frequent strings:");
            foreach (var (key, value) in results)
                Console.WriteLine($"{key}: {value}");
        }
    }
}
