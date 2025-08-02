using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ex._201.Clases
{
    public static class FileHelper
    {

        public static class FileHelper
        {
            public static void SaveToFile(string path, List<string> lines)
            {
                File.WriteAllLines(path, lines);
            }

            public static List<string> LoadFromFile(string path)
            {
                if (!File.Exists(path)) return new List<string>();
                return new List<string>(File.ReadAllLines(path));
            }
        }
    }
}
