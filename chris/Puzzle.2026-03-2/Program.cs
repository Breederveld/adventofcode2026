using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Puzzle_2026_03_2
{
    class Program
    {
        static async Task Main(string[] args)
        {
            var rootFolder = Path.GetDirectoryName(System.Diagnostics.Process.GetCurrentProcess().MainModule.FileName);
            var input = File.ReadAllText(Path.Combine(rootFolder, "input.txt"));

            var sw = new Stopwatch();
            var strings = input.Trim().Split("\n").Select(s => s.TrimEnd()).ToArray();
            sw.Start();

            var height = strings.Length;
            var width = strings[0].Length;
            var result = 0;
            for (var y = 0; y < height; y++)
            {
                for (var x = 0; x < width; x++)
                {
                    if (strings[y][x] != '#')
                    {
                        continue;
                    }
                    for (var yy = 1; yy < height - y; yy++)
                    {
                        for (var xx = 0; xx < width - x; xx++)
                        {
                            (int x, int y)[] points = [(x: x + xx, y: y + yy), (x: x - yy, y: y + xx), (x: x + xx - yy, y: y + xx + yy)];
                            if (points.All(p => p.x >= 0 && p.y >= 0 && p.x < width && p.y < height && strings[p.y][p.x] == '#'))
                            {
                                result++;
                            }
                        }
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