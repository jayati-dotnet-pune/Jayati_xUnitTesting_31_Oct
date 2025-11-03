using Xunit;
using ArithmeticLib;
using System;

namespace ArithmeticLib
{
    public class ArithmeticTests
    {
        Arithmetic arithmetic = new Arithmetic();

        [Fact]
        public void SumOfTwoNumbers_ShouldReturnCorrectSum()
        {
            int result = arithmetic.SumOfTwoNumbers(10, 5);
            Assert.Equal(15, result);
        }

        [Fact]
        public void DifferenceOfTwoNumbers_ShouldReturnCorrectDifference()
        {
            int result = arithmetic.DifferenceOfTwoNumbers(10, 5);
            Assert.Equal(5, result);
        }

        [Fact]
        public void ProductOfTwoNumbers_ShouldReturnCorrectProduct()
        {
            int result = arithmetic.ProductOfTwoNumbers(10, 5);
            Assert.Equal(50, result);
        }

        [Fact]
        public void DivisionOfTwoNumbers_ShouldReturnCorrectQuotient()
        {
            double result = arithmetic.DivisionOfTwoNumbers(10, 5);
            Assert.Equal(2, result);
        }

        [Fact]
        public void DivisionOfTwoNumbers_ShouldThrowException_WhenDividingByZero()
        {
            Assert.Throws<DivideByZeroException>(() => arithmetic.DivisionOfTwoNumbers(10, 0));
        }
    }
}
