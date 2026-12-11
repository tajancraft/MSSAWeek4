/*
If number contains 3

Write a method that checks if given number (positive integer) contains digit 3. 
Do not convert number to other type. Do not use built-in functions like Contains(), StartsWith(), etc.

Expected input and output

IfNumberContains3(7201432) → true IfNumberContains3(87501) → false
*/

Console.Write("Enter the number to test : ");
Console.WriteLine($"{IfNumberContains3(int.Parse(Console.ReadLine()))}");

bool IfNumberContains3(int num)
{
    int numRemain;
    while (num > 0)
    {
        numRemain = num % 10;
        if (numRemain == 3)
            return true;
        else 
            num /= 10;
    }
    return false;
}