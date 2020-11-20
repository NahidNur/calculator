using System;
using System.Linq; //To check lists and strings

// check symbol using switch
// bool function checking if input is number
// defualt; validInput = isNumber(input)
// isNumber returns true if:
// all characters in input are DIGITS OR all characters in input are DIGITS except for one.
namespace BriefTask1
{
    class Program
    {
        // There will be only one instance of these object in the program class so static is used here
        static string[] commands = { "quit", "addition", "subtraction", "multiplication", "division", "power", "modulus", "ten to the power", "inverse", "factorial", "square root", "+", "-", "*", "/", "%", "^", "10^", "1/x", "!", "sqrt", };
        static string[] symbols = { "pi", "e", "ans", "cancel" ,"quit"};
        public static bool isDone = false;
        public static double answer = 0;
        static void Main(string[] args)
        {
            while (isDone == false)//program loop
            {
                InputFunction();
            }
            QuitProgram();
            static void InputFunction()
            {
                // Put commands into here
                
                double FirstInput = AssignValue("Enter first number: ");//first input
                double SecondInput = AssignValue("Enter second number: ");//second input

                //user gets to decide what to do at this point
                string CommandInput = SetCommand(
                    "Enter the operation you would like to perform:\n" +
                    "To enter an operation, type in it\'s respective symbol\n" +
                    " e.g. Addition is + \n" +
                    "You can also enter any commands here if you wish: ");
                try //try statement in case certain values are entered
                {
                    answer = Calculate(FirstInput, SecondInput, CommandInput);
                }
                catch
                {
                    Console.WriteLine("Error occured, please check your inputs and try again");
                    InputFunction();
                }

                Console.WriteLine("Your current stored answer is " + answer + "\nTo use your answer in an operation, simply type ans whenever prompted for your next number: ");

            }

            static double AssignValue(string outputText)
            {
                Console.WriteLine(outputText);//gives prompt
                string inputValue = Console.ReadLine();//waits for input
                double value = 0;//set value for returning
                bool validNumber, validSymbol;//bools used for conditional
                validNumber = isValidNumber(inputValue);// functions check for format of input
                validSymbol = isValidSymbol(inputValue);
                if (validNumber == true)//conditional based on bools
                {
                    value = Convert.ToDouble(inputValue);
                }
                if (validSymbol == true)
                {
                    value = SetSymbol(inputValue);
                }
                return value;
            }
            // Asks for number using prompt in outputText argument
            static bool isValidNumber(string checkValue)
            {
                bool isValidNumber;
                double parse;
                isValidNumber = double.TryParse(checkValue, out parse); // Trys to parse input
                
                return isValidNumber;
            }

            static double SetSymbol(string value)
            {
                double valueAssigned = 0;
                switch (value) //switch statement based on what value is entered
                               //value is changed corresponding to input
                {
                    case "pi":
                        valueAssigned = Math.PI;
                        break;
                    case "e":
                        valueAssigned = Math.E;
                        break;
                    case "ans":
                        valueAssigned = answer;
                        break;
                    case "cancel":
                        Console.WriteLine("Answer and input have been set to 0");
                        answer = 0;
                        valueAssigned = 0;
                        break;
                    case "quit":
                        isDone = true;
                        QuitProgram();
                        break;
                }
                return valueAssigned;
            }

            // Check to see if symbol entered exists in the program class list
            static bool isValidSymbol(string input)
            {
                return symbols.Contains(input);// Checks array inside program class 
                                               // to see if symbol matches with user's input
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
                switch (Operation) //swtich statement depending on type of operation input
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
                    case "quit":
                        isDone = true;
                        QuitProgram();
                        break;
                    default:
                        Console.WriteLine("Error has occured, ending program");
                        Environment.Exit(0);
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
