using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Puzzle_2026_04_2
{
    class Program
    {
        static async Task Main(string[] args)
        {
            var rootFolder = Path.GetDirectoryName(System.Diagnostics.Process.GetCurrentProcess().MainModule.FileName);
            var input = File.ReadAllText(Path.Combine(rootFolder, "input.txt"));

            var sw = new Stopwatch();
            var strings = input.Trim().Split("\n").Select(s => s.TrimEnd()).ToArray();
            strings = [string.Join("", strings)];
            sw.Start();

            var result = 0;
            foreach (var code in strings)
            {
                for (var len = 1; len <= code.Length; len++)
                {
                    var match = code.Substring(0, len).ToArray();
                    var isMatch = true;
                    for (var pos = len; isMatch && pos < code.Length; pos++)
                    {
                        if (match[pos % len] != code[pos])
                        {
                            if (match[pos % len] == '?')
                            {
                                match[pos % len] = code[pos];
                            }
                            else
                            {
                                isMatch = code[pos] == '?';
                            }
                        }
                    }
                    if (isMatch)
                    {
                        result += len;
                        break;
                    }
                }
            }

            sw.Stop();
            Console.WriteLine(result);
            Console.WriteLine($"Took {sw.Elapsed}");
            await Task.FromResult(0);
        }
    }
}