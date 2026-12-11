/*
Divisible by 2 or 3

Given two integers, write a method that returns their multiplication if they are both divisible by 2 or 3,
otherwise returns their sum.

Expected input and output

DivisibleBy2Or3(15, 30) → 450 DivisibleBy2Or3(2, 90) → 180 DivisibleBy2Or3(7, 12) → 19

*/
Console.WriteLine($"Enter the first number : ");
int num1 = int.Parse(Console.ReadLine());
Console.WriteLine($"Enter the second number : ");
int num2 = int.Parse(Console.ReadLine());


Console.WriteLine($"Result : {DivisibleBy2Or3(num1, num2)}");

int DivisibleBy2Or3(int num1, int num2)
{
    if ((num1 % 2 == 0 || num1 % 3 == 0) && (num2 % 2 == 0 || num2 % 3 == 0))
        return num1 * num2;
return num1 + num2;
}   