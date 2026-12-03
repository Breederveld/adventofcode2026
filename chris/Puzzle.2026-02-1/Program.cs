using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Puzzle_2026_02_1
{
    class Program
    {
        static async Task Main(string[] args)
        {
            var rootFolder = Path.GetDirectoryName(System.Diagnostics.Process.GetCurrentProcess().MainModule.FileName);
            var input = File.ReadAllText(Path.Combine(rootFolder, "input.txt"));

            var sw = new Stopwatch();
            var dirs = input.Trim().Split("\n")[0];
            sw.Start();

            var steps = "roygbv";
            var result = 0;
            var curr = 0;
            foreach (var dir in dirs)
            {
                var next = steps.IndexOf(dir);
                result += next - curr;
                if (next <= curr)
                    result += 6;
                curr = next;
            }

            sw.Stop();
            Console.WriteLine(result);
            Console.WriteLine($"Took {sw.Elapsed}");
            await Task.FromResult(0);
        }
    }
}
