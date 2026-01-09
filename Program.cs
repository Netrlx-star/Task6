using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var A = Console.ReadLine().Split(' ').Select(int.Parse).ToHashSet();
            var B = Console.ReadLine().Split(' ').Select(int.Parse).ToHashSet();

            var insersection = A.Intersect(B);
            var union = A.Union(B);
            var difference = A.Except(B);

            Console.WriteLine("Intersection: " + string.Join(" ", insersection.OrderBy(x => x)));
            Console.WriteLine("Union: " + string.Join(" ", union.OrderBy(x => x)));
            Console.WriteLine("Difference A - B: " + string.Join(" ", difference.OrderBy(x => x)));
        }
    }
}
