using System;

namespace PROG6221_ICE_Task_4
{
    public class LambdaExpressions
    {
        public int Square(int x)
        {
            Func<int, int> square = n => n * n;
            return square(x);
        }

        public void ShowExample()
        {
            Console.WriteLine("Inside LambdaExpressions class:");

            int number = 4;
            Console.WriteLine($"Square of {number} is {Square(number)}");
        }
     }

        delegate int DoubleNumber(int x);

        class Program
    {
        static void Main(string[] args)
        {
            LambdaExpressions obj = new LambdaExpressions();
            obj.ShowExample();

            DoubleNumber anonDouble = delegate (int x)
            {
                return x * 2;
            };

            Console.WriteLine("Anonymous Method Result: " + anonDouble(5));

            DoubleNumber lambdaDouble = x => x * 2;

            Console.WriteLine("Lambda Expression Result: " + lambdaDouble(5));
        }
    }
}