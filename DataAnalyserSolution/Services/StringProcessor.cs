using CSharpBasicHomework.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAnalyserSolution.Services
{
    public class StringProcessor : IStringProcessor
    {
        public string Normalize(string input)
        {
            return input.Trim().ToLowerInvariant();
        }
    }
}
