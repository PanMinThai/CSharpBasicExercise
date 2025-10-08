using CSharpBasicHomework.Interfaces;
using System;
using DataAnalyserSolution;
using DataAnalyserSolution.Services;
using DataAnalyserSolution.Interfaces;
namespace CSharpBasicHomework
{
    public class Program
    {
        static void Main(string[] args)
        {
            var analyser = new DataAnalyser(
                new FileDataReader(),
                new StringProcessor(),
                new StringCounter(),
                new ConsoleOutputService()
            );

            analyser.Analyse(@"C:\\Users\\titus.phan\\source\\repos\\Test\\CSharpBasicHomework\\Data\");

        }
    }
}
