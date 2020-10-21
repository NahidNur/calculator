using System;

namespace BriefTask1
{
    class Program
    {
        static void Main(string[] args)
        {
            // Put commands into here
            static void InputFunction()
            {
                string[] commandList = { "quit", "help" };
                Console.WriteLine("For a list of commands please enter \'help\'");
                Console.WriteLine("Please enter a command: ");
                string Input = Console.ReadLine().Trim();
                double Answer = Calculate(Input);
            }

            // Function will decide what will happen according to input
            static double Calculate(string InputHere)
            {
                //set a value to return from this function as a way to store the answer for the next calculation
                double Value = 0;
                //Calculation will be performed 
                if (InputHere[1] == '+')
                {
                    Value = Addition(Convert.ToInt32(InputHere[0]), Convert.ToInt32(InputHere[2]));
                }
                if (InputHere[1] == '-')
                {
                    Value = Subtraction(Convert.ToInt32(InputHere[0]), Convert.ToInt32(InputHere[2]));
                }
                if (InputHere[1] == '/')
                {
                    Value = Division(Convert.ToInt32(InputHere[0]), Convert.ToInt32(InputHere[2]));
                }
                if (InputHere[1] == '*')
                {
                    Value = Multiplication(Convert.ToInt32(InputHere[0]), Convert.ToInt32(InputHere[2]));
                }
                if (InputHere[1] == '%')
                {
                    Value = Modulus(Convert.ToInt32(InputHere[0]), Convert.ToInt32(InputHere[2]));
                }
                if (InputHere[1] == 'I')
                {
                    Value = Inverse(InputHere[0]);
                }
                if (InputHere[1] == 'P' || InputHere[2] == 'P')
                {
                    if (InputHere[1] == 'T' && InputHere[2] == 'P')
                    {
                        Value = TenToThePowerOf(InputHere[0]);
                    }
                    else
                    {
                        Value = ToThePowerOf(InputHere[0], InputHere[2]);
                    }
                }
                if (InputHere[1] == '!')
                {
                    Value = Factorial(Convert.ToInt32(InputHere[0]));
                }
                return Value;
            }

            // Basic arithmetic functions here   
            static int Addition(int num1, int num2)
            {
                return num1 + num2;
            }
            static int Subtraction(int num1, int num2)
            {
                return num1 - num2;
            }
            static int Division(int num1, int num2)
            {
                return num1 / num2;
            }
            static int Multiplication(int num1, int num2)
            {
                return num1 * num2;
            }
            // Scientific calculations here
            static int ToThePowerOf(int num1, int num2)
            {
                int Result = (int)Math.Pow(num1, num2);
                return Result;
            }
            static int TenToThePowerOf(int num)
            {
                int Result = (int)Math.Pow(10, num);
                return Result;
            }

            static int Modulus(int num1, int num2)
            {
                return num1 % num2;
            }

            static float Inverse(int num)
            {
                float Result = (float)1 / num;
                return Result;
            }

            static int Factorial(int num)
            {
                int n;
                n = num; // Assign n to num
                for (int i = n - 1; i > 0; i--)
                {
                    n *= i;
                }
                return n;
            }

        }

    }
}
