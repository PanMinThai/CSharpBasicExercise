using System;
using System.Collections.Generic;
using System.Text;

namespace DataAnalyserSolution.Interfaces
{
    public interface IOutputService
    {
        void Display(IEnumerable<KeyValuePair<string, int>> results);
    }
}