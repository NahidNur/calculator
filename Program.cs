using System;
using System.Linq; //To check lists and strings
using System.IO; //To read out calculator manual
using System.Reflection.Metadata.Ecma335;

//Problem with the program; calculator can only do single digit numbers
namespace BriefTask1
{
    class Program
    {
        // There will be only one instance of this list of commands so static keyword is used
        static string[] commands = { "quit", "help", "+", "-", "*", "/", "^", "%", "10^", "1/x", "!" };

        static void Main(string[] args)
        {
            static void InputFunction()
            {
                // Put commands into here
                Console.WriteLine("For a list of commands please enter \'help\'");
                double FirstInput = SetNumber("Enter first number: ");
                double SecondInput = SetNumber("Enter second number: ");
                string CommandInput = SetCommand("Enter the operation you would like to perform:\n" +
                    "To enter an operation, type in it\'s respective symbol\n" +
                    " e.g. Addition is \'+\' ");
                double answer = Calculate(FirstInput, SecondInput, CommandInput);
            }

            // Asks for number using prompt in outputText argument
            static double SetNumber(string outputText)
            {
                double parse;
                Console.Write(outputText); // Prompts user for number input
                string tempInput = Console.ReadLine(); // Waits for input
                while (!double.TryParse(tempInput, out parse)) // Trys to parse input 
                                                               // Starts loop if data type is incorrect
                {
                    Console.WriteLine("Incorrect input !");
                    Console.Write(outputText);
                    tempInput = Console.ReadLine();
                }
                return double.Parse(tempInput);
            }

            // Check to see if command entered exists in the program class list
            static bool IsValidOperation(string input)
            {
                return commands.Contains(input); // Checks array inside program class 
                                                 // to see if command matches with user's input
            }
            
            // 
            static string SetCommand(string outputText)
            {
                Console.Write(outputText); // Prompts user to enter something
                string tempInput = Console.ReadLine(); // Waiting for input
                while (!IsValidOperation(tempInput)) // Calls function to check if commands is valid
                                                     // performs loop if command doesn't work until user enters valid command
                {
                    Console.WriteLine("Incorrect input !"); // Prompt user again for valid input
                    Console.Write(outputText);
                    tempInput = Console.ReadLine();
                }
                return tempInput;
            }
            // Quit function to exit the application 
            static void QuitProgram()
            {
                Console.WriteLine("Would you like to exit?\nPlease answer yes or no: "); // Confirm if user wants to exit
                string input = Console.ReadLine();
                if (input == "yes" || input == "y") // If statement looks at input
                {
                    Environment.Exit(0);
                }
                else
                {
                    InputFunction();
                }
                
            }
            // Function will decide what will happen according to input
            static double Calculate(double FirstNumber, double SecondNumber, string Operation)
            {
                string StringFirstNumber = Convert.ToString(FirstNumber);
                string StringSecondNumber = Convert.ToString(SecondNumber);
                double Result = 0;
                if (StringFirstNumber.Contains("pi"))
                {
                    FirstNumber = Math.PI;
                }
                if (StringSecondNumber.Contains("pi"))
                {
                    SecondNumber = Math.PI;
                }
                if (StringFirstNumber.Contains("e"))
                {
                    FirstNumber = Math.E;
                }
                if (StringSecondNumber.Contains("e"))
                {
                    SecondNumber = Math.E;
                }
                switch (Operation)
                {
                    case "+":
                    case "addition":
                        Result = Addition(FirstNumber, SecondNumber);
                        break;
                    case "-":
                    case "subtraction":
                        Result = Subtraction(FirstNumber,SecondNumber);
                        break;
                    case "*":
                    case "multiplication":
                        Result = Multiplication(FirstNumber, SecondNumber);
                        break;
                    case "/":
                    case "division":
                        Result = Division(FirstNumber, SecondNumber);
                        break;
                    case "^":
                    case "power":
                        Result = ToThePowerOf(FirstNumber, SecondNumber);
                        break;
                    case "%":
                    case "modulus":
                        Result = Modulus(FirstNumber, SecondNumber);
                        break;
                    case "10^":
                    case "ten to the power":
                        Result = TenToThePowerOf(FirstNumber);
                        break;
                    case "1/x":
                    case "inverse":
                        Result = Inverse(FirstNumber);
                        break;
                    case "!":
                    case "factorial":
                        Result = Factorial(FirstNumber);
                        break;
                    case "sqrt":
                    case "square root":
                        Result = SquareRoot(FirstNumber);
                        break;
                    case "q":
                    case "quit":
                        QuitProgram();
                        break;

                }
                return Result;
            }
            // Basic arithmetic functions here   
            static double Addition(double num1, double num2)
            {
                return num1 + num2;
            }
            static double Subtraction(double num1, double num2)
            {
                return num1 - num2;
            }
            static double Division(double num1, double num2)
            {
                return num1 / num2;
            }
            static double Multiplication(double num1, double num2)
            {
                return num1 * num2;
            }
            // Scientific calculations here
            static double ToThePowerOf(double num1, double num2)
            {
                double Result = Math.Pow(num1, num2);
                return Result;
            }
            static double TenToThePowerOf(double num)
            {
                double Result = Math.Pow(10, num);
                return Result;
            }

            static double Modulus(double num1, double num2)
            {
                return num1 % num2;
            }

            static double Inverse(double num)
            {
                double Result = 1 / num;
                return Result;
            }

            static double Factorial(double num)
            {
                double n;
                n = num; // Assign n to num
                for (double i = n - 1; i > 0; i--)
                {
                    n *= i;
                }
                return n;
            }

            static double SquareRoot(double num)
            {
                double Result = Math.Sqrt(num);
                return Result;
            }
        }

    }
}
