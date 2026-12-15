namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)

        {
            #region Task1
            var xText = "Yes";
            var yText = "No";
            Console.WriteLine("Give me a number: ");
            var userNumber = Convert.ToDecimal(Console.ReadLine());
            if (userNumber % 5 == 0)
            {
                Console.WriteLine(xText);
            }
            else
            {
                Console.WriteLine(yText);
            }
            #endregion

            #region Task2
            Console.WriteLine("Give me first number: ");
            var userNumber1 = Convert.ToDecimal(Console.ReadLine());
            Console.WriteLine("Select an operation: +, -, *, /");
            var userOperation = Console.ReadLine();
            Console.WriteLine("Give me second number: ");
            var userNumber2 = Convert.ToDecimal(Console.ReadLine());

            switch (userOperation) {
                case "+": 
                    Console.WriteLine(userNumber1 + userNumber2);
                    break;  
                case "-":
                    Console.WriteLine(userNumber1 - userNumber2);
                    break;
                case "*":
                    Console.WriteLine(userNumber1 * userNumber2);
                    break;
                case "/": if (userNumber2 == 0)
                    {
                        Console.WriteLine("Not Allowed To Divide By Zero");
                    }
                    else
                    {
                        Console.WriteLine(userNumber1 / userNumber2);
                    }
                    break;
                default:
                    Console.WriteLine("Invalid Operation");
                    break;
            }

            #endregion

            #region Task3

            Console.WriteLine("Give me X number: ");
            var userNumber3 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Give me Y number: ");
            var userNumber4 = Convert.ToInt32(Console.ReadLine());
            var fakeNumber = 0;
            fakeNumber = userNumber3;
            userNumber3 = userNumber4;
            userNumber4 = fakeNumber;
            Console.WriteLine($"Final Output: X = {userNumber3} Y = {userNumber4}");

            #endregion

            #region Task4

            Console.WriteLine("Give me a number: ");
            var userNumber5 = Convert.ToInt32(Console.ReadLine());

            for(int i = 1; i<10; i++)
            {
                Console.WriteLine($"{userNumber5} * {i} = {userNumber5 * i}");
            }

            #endregion

            #region Task5

            Console.WriteLine("Give me a number: ");
            var n = Convert.ToInt32(Console.ReadLine());

            for(int i = 2; i < n; i += 2)
            {
                Console.WriteLine($"{i} * {i} = {i * i}");
            }
            #endregion
        }
    }
}
