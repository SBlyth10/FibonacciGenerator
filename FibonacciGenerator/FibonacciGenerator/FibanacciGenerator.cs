using System;
using System.Collections.Generic;
using System.Text;

namespace FibonacciGenerator
{
    public class FibanacciGenerator
    {
        public List<long> Generate()
        {
            var output = new List<long>();

            var a = 0;
            var b = 1;
            output.Add(a);
            output.Add(b);
            for (var i = 0; i < 10; i++)
            {
                var c = a + b;
                output.Add(c);
                a = b;
                b = c;
            }

            return output;
        }
    }
}
