using System;

namespace BriefTask1
{
    class Program
    {
        static void Main(string[] args)
        {
            static void InputFunction()
            {
                string[] commandList = {"quit", "add", "subtract", "help"};
                Console.WriteLine("For a list of commands please enter \'help\'");
                Console.WriteLine("Please enter a command: ");
                string Input = Console.ReadLine();
                string answer = Input;
                if (Input == commandList[0])
                {
                    Environment.Exit(0);
                }
                if (Input == commandList[3])
                {
                    Console.WriteLine("This is only a test");
                }
            }
            static int Addition(int num1, int num2)
            {
                Console.WriteLine("Enter two numbers to perform addition");
                return num1 + num2;
            }
            static int Subtraction(int num1, int num2)
            {
                Console.WriteLine("Enter two numbers to perform subtraction");
                return num1 - num2;
            }
            static int Division(int num1, int num2)
            {
                Console.WriteLine("Enter two numbers to perform division");
                return num1 / num2;
            }
            static int Multiplication(int num1, int num2)
            {
                Console.WriteLine("Enter two numbers to perform multiplication");
                return num1 * num2;
            }
        }
    }

    }
    }
}
