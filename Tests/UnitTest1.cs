using LearnTest;

namespace Tests
{

    public class CalculatorTests
    {
        // TODO 1: Test Add() – should return correct sum of 3 numbers
        // TODO 2: Test Multiply() – should return correct product
        // TODO 3: Test IsEven() – true for even, false for odd numbers
        // TODO 4: Test Greet() – "Hello, Anna" and "Hello, stranger" for empty input
        // TODO 5: Test Max() – should return the highest number

        // Example to get them started:

        [Fact]
        public void Add_ShouldReturnSumOfNumbers()
        {
            var calc = new Calculator();

            var result = calc.Add(1, 2, 3);

            Assert.Equal(6, result);
        }
    }
    }


