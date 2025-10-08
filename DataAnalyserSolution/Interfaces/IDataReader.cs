using System;
using System.Collections.Generic;
using System.Text;

namespace CSharpBasicHomework.Interfaces
{
    public interface IDataReader
    {
        public IEnumerable<string> ReadData(string folderPath);
    }
}
