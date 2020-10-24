using System;
using System.Linq; //To check lists and strings
using System.IO; //To read out calculator manual
//Problem with the program; calculator can only do single digit numbers
namespace BriefTask1
{
    class Program
    {
        // There will be only one instance of these object in the program class so static is used here
        static string[] commands = { "quit", "help", "+", "-", "*", "/", "%", "^", "10^", "1/x", "!", "sqrt", };
        static string[] symbols = { "pi", "e", "answer" };
        public static bool isDone = false;
        public static bool firstOperationPerformed = false;
        public static double answer = 0;
        static void Main(string[] args)
        {
            while (isDone == false)
            {
                InputFunction();
            }
            QuitProgram();
            static void InputFunction()
            {
                // Put commands into here
                Console.WriteLine("For a list of commands please enter \'help\'");
                double FirstInput = SetNumber("Enter first number: ");
                double SecondInput = SetNumber("Enter second number: ");
                string StringFirstNumber = Convert.ToString(FirstInput);
                string StringSecondNumber = Convert.ToString(SecondInput);

                string CommandInput = SetCommand("Enter the operation you would like to perform:\n" +
                    "To enter an operation, type in it\'s respective symbol\n" +
                    " e.g. Addition is + ");
                answer = Calculate(FirstInput, SecondInput, CommandInput);
                firstOperationPerformed = true;
                Console.WriteLine("Your current stored answer is" + answer + "\nTo use your answer in an operation, simply type ans whenever prompted for your next number");

            }

            static double ReplaceValue(string value)
            {
                double valueAssigned = 0;
                if (value.Contains("pi"))
                {
                    valueAssigned = Math.PI;
                }
                if (value.Contains("pi"))
                {
                    valueAssigned = Math.PI;
                }
                if (value.Contains("e"))
                {
                    valueAssigned = Math.E;
                }
                if (value.Contains("e"))
                {
                    valueAssigned = Math.E;
                }
                if (value.Contains("ans"))
                {
                    valueAssigned = answer;
                }
                if (value.Contains("ans"))
                {
                    valueAssigned = answer;
                }
                return valueAssigned;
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


            static bool isValidSymbol(string input)
            {
                return symbols.Contains(input);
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
                    isDone = false;
                    InputFunction();
                }

            }
            // Function will decide what will happen according to input
            static double Calculate(double FirstNumber, double SecondNumber, string Operation)
            {
                double Result = 0;
                switch (Operation)
                {
                    case "+":
                    case "addition":
                        Result = Addition(FirstNumber, SecondNumber);
                        break;
                    case "-":
                    case "subtraction":
                        Result = Subtraction(FirstNumber, SecondNumber);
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
                        isDone = true;
                        QuitProgram();
                        break;
                }

                // Modify output according to type of operation performed
                //first statement covers +,-,*,/,% and power
                if (Operation == commands[2] || Operation == commands[3] || Operation == commands[4] || Operation == commands[5] || Operation == commands[6] || Operation == commands[7])
                {
                    Console.WriteLine("Result of {0} {1} {2} = {3}", FirstNumber, Operation, SecondNumber, Result);
                }
                //second statement covers both 10 power, inverse and square root
                if (Operation == commands[8] || Operation == commands[9] || Operation == commands[11])
                {
                    Console.WriteLine("Result of {0}{1} = {2}", Operation, FirstNumber, Result);
                }
                //last statement covers factorial
                if (Operation == commands[10])
                {
                    Console.WriteLine("Result of {0}{1} = {2}", FirstNumber, Operation, Result);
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
