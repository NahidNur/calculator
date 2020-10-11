using System;

namespace BriefTask1
{
    class Program
    {
        static void Main(string[] args)
        {
            bool isDone = false;

            while (isDone == false)
            {
                Console.WriteLine("For a list of commands please enter \'help\'");
                Console.WriteLine("Please enter a command: ");
                string Input = Console.ReadLine();
                string answer = Input;

            }

            static int Addition(int num1, int num2)
            {
                return num1 + num2;
            }
            static int Subtraction(int num1, int num2)
            {
                return num1 - num2;
            }
        }
    }
}
