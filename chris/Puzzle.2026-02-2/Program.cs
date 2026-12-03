using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Puzzle_2026_02_2
{
    class Program
    {
        static async Task Main(string[] args)
        {
            var rootFolder = Path.GetDirectoryName(System.Diagnostics.Process.GetCurrentProcess().MainModule.FileName);
            var input = File.ReadAllText(Path.Combine(rootFolder, "input.txt"));

            var sw = new Stopwatch();
            var dirs = input.Trim().Split("\n")[0].GroupBy(dir => dir).ToDictionary(grp => grp.Key, grp => grp.Count());
            sw.Start();

            var steps = "roygbv";
            foreach (var step in steps)
            {
                if (!dirs.ContainsKey(step))
                {
                    dirs[step] = 0;
                }
            }
            var result = 0;
            var curr = 0;
            var found = true;
            while (found)
            {
                found = false;
                for (var dist = 6; dist > 0; dist--)
                {
                    var next = (curr + dist) % 6;
                    if (dirs[steps[next]] > 0)
                    {
                        dirs[steps[next]]--;
                        result += dist;
                        found = true;
                        curr = next;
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
