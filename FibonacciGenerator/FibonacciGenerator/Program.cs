using System.Diagnostics.CodeAnalysis;

namespace FibonacciGenerator
{
    [ExcludeFromCodeCoverage]
    internal class Program
    {
        static void Main(string[] args)
        {
            FibanacciGenerator generator = new FibanacciGenerator();
            var results = generator.Generate(50);

            foreach (var result in results)
            {
                Console.WriteLine(result);
            }
        }
    }
}