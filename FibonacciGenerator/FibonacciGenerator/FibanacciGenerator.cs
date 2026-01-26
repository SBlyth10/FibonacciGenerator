using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace FibonacciGenerator
{
    public class FibanacciGenerator
    {
        public List<BigInteger> Generate(int length)
        {
            var output = new List<BigInteger>();

            BigInteger a = 0;
            BigInteger b = 1;
            output.Add(a);
            output.Add(b);

            for (var i = 0; i < length-2; i++)
            {
                BigInteger c = a + b;
                output.Add(c);
                a = b;
                b = c;
            }

            return output;
        }
    }
}
