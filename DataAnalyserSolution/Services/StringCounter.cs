using DataAnalyserSolution.Interfaces;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DataAnalyserSolution.Services
{
    public class StringCounter : IStringCounter
    {
        private readonly ConcurrentDictionary<string, int> _counter = new ConcurrentDictionary<string, int>();

        public void CountStrings(IEnumerable<string> items)
        {
            foreach (var item in items)
                _counter.AddOrUpdate(item, 1, (_, count) => count + 1);
        }

        public IEnumerable<KeyValuePair<string, int>> GetTopStrings(int count)
        {
            return _counter
                .OrderByDescending(x => x.Value)
                .Take(count);
        }
        public void CountString(string item)
        {
            _counter.AddOrUpdate(item, 1, (_, count) => count + 1);
        }
    }
}
