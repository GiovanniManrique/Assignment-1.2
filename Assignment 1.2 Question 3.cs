using System;

int choice;
double num1, num2;
char again = 'y';

while (again == 'y' || again == 'Y')
{
    Console.WriteLine("Calculator Menu");
    Console.WriteLine("1. Addition");
    Console.WriteLine("2. Subtraction");
    Console.WriteLine("3. Multiplication");
    Console.WriteLine("4. Division");

    Console.Write("Enter your choice: ");
    choice = Convert.ToInt32(Console.ReadLine());

    Console.Write("Enter first number: ");
    num1 = Convert.ToDouble(Console.ReadLine());

    Console.Write("Enter second number: ");
    num2 = Convert.ToDouble(Console.ReadLine());

    if (choice == 1)
    {
        Console.WriteLine("Result: " + Add(num1, num2));
    }
    else if (choice == 2)
    {
        Console.WriteLine("Result: " + Subtract(num1, num2));
    }
    else if (choice == 3)
    {
        Console.WriteLine("Result: " + Multiply(num1, num2));
    }
    else if (choice == 4)
    {
        if (num2 != 0)
        {
            Console.WriteLine("Result: " + Divide(num1, num2));
        }
        else
        {
            Console.WriteLine("Cannot divide by zero");
        }
    }
    else
    {
        Console.WriteLine("Invalid choice");
    }

    Console.Write("Do you want to continue? y/n: ");
    again = Convert.ToChar(Console.ReadLine());

    Console.WriteLine();
}

double Add(double a, double b)
{
    return a + b;
}

double Subtract(double a, double b)
{
    return a - b;
}

double Multiply(double a, double b)
{
    return a * b;
}

double Divide(double a, double b)
{
    return a / b;
}
