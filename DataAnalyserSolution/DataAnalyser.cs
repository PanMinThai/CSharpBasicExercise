using CSharpBasicHomework.Contract;
using CSharpBasicHomework.Interfaces;
using DataAnalyserSolution.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DataAnalyserSolution
{
    public class DataAnalyser : IDataAnalyser
    {
        private readonly IDataReader _reader;
        private readonly IStringProcessor _processor;
        private readonly IStringCounter _counter;
        private readonly IOutputService _output;

        public DataAnalyser(
            IDataReader reader,
            IStringProcessor processor,
            IStringCounter counter,
            IOutputService output)
        {
            _reader = reader;
            _processor = processor;
            _counter = counter;
            _output = output;
        }

        public void Analyse(string folderPath)
        {
            try
            {
                Console.WriteLine("[Start] Reading...");

                foreach (var str in _reader.ReadData(folderPath))
                {
                    var normalized = _processor.Normalize(str);
                    _counter.CountString(normalized); 
                }

                var top = _counter.GetTopStrings(10);
                _output.Display(top);

                double used = GC.GetTotalMemory(true) / (1024.0 * 1024);
                Console.WriteLine($"[Memory] used: {used:F2} MB");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Error] {ex.Message}");
            }
        }
    }


}
