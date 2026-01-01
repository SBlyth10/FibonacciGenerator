namespace FibonacciGenerator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            FibanacciGenerator generator = new FibanacciGenerator();
            var results = generator.Generate();

            foreach (var result in results)
            {
                Console.WriteLine(result);
            }
        }
    }
}