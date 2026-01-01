using System;
using System.Collections.Generic;
using System.Text;

namespace FibonacciGenerator
{
    public class FibanacciGenerator
    {
        public void Generate()
        {
            var a = 0;
            var b = 1;
            Console.WriteLine(a);
            Console.WriteLine(b);
            for (var i = 0; i < 10; i++)
            {
                var c = a + b;
                Console.WriteLine(c);
                a = b;
                b = c;
            }
        }
    }
}
