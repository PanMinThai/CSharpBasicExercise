using CSharpBasicHomework.Interfaces;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace DataAnalyserSolution.Services
{
    public class FileDataReader : IDataReader
    {
        public IEnumerable<string> ReadData(string folderPath)
        {
            if (!Directory.Exists(folderPath))
                throw new DirectoryNotFoundException($"Not Found folder: {folderPath}");


            foreach (var file in Directory.EnumerateFiles(folderPath, "*.dat"))
            {
                Console.WriteLine($"[Info] Reading: {Path.GetFileName(file)}");

                foreach (var line in File.ReadLines(file))
                {
                    var parts = line.Split(';', StringSplitOptions.RemoveEmptyEntries);
                    foreach (var part in parts)
                        yield return part;
                }
                double used = GC.GetTotalMemory(true) / (1024.0 * 1024);
                Console.WriteLine($"[Memory] used: {used:F2} MB");
            }
        }
    }
}
