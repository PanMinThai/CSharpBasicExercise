using System;
using System.Collections.Generic;
using System.Text;

namespace DataAnalyserSolution.Interfaces
{
    public interface IStringCounter
    {
        void CountStrings(IEnumerable<string> items);
        IEnumerable<KeyValuePair<string, int>> GetTopStrings(int count);
        public void CountString(string item);
    }
}
