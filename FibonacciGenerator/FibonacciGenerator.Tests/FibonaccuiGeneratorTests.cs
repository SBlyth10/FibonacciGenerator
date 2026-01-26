using System;
using System.Collections.Generic;
using System.Text;

namespace FibonacciGenerator.Tests
{
    public class FibonaccuiGeneratorTests
    {
        [Fact]
        public void IfLengthIsTenReturnTenItems()
        {
            var gen = new FibanacciGenerator();

            var response = gen.Generate(10);

            Assert.Equal(10, response.Count());
        }

        [Fact]
        public void IfTenthItemEqualsThirtyFour()
        {
            var gen = new FibanacciGenerator();

            var response = gen.Generate(10);

            Assert.Equal(34, response.Last());
        }
    }
}
