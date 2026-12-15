/*
Write a program in C# Sharp to count the frequency of each element of an array.
Test Data :
Input the number of elements to be stored in the array :3
Input 3 elements in the array :
element - 0 : 25
element - 1 : 12
element - 2 : 43
Expected Output :
Frequency of all elements of array :
25 occurs 1 times
12 occurs 1 times
43 occurs 1 times
*/
Dictionary<int, int> frequency = new Dictionary<int, int>();

int[] myArr = initiateArray();
findFrequencies(myArr);
displayFrequencies(frequency);

int[] initiateArray()
{
    Console.Write("Input the number of elements to be stored in the array : ");
    int n = int.Parse(Console.ReadLine());
    int[] arr = new int[n];
    Console.WriteLine($"Input {n} elements in the array :");
    for (int i = 0; i < n; i++)
    {
        Console.Write($"element - {i} : ");
        arr[i] = int.Parse(Console.ReadLine());
    }
    Console.WriteLine();
    return arr;
}

void findFrequencies(int[] arr)
{
    Console.WriteLine("Frequency of all elements of array :");
    foreach (int num in arr)
    {
        if (frequency.ContainsKey(num)) frequency[num]++;
        else frequency[num] = 1;
    }
}

void displayFrequencies(Dictionary<int, int> frequency)
{
    foreach (var item in frequency)
        Console.WriteLine($"{item.Key} occurs {item.Value} times");
    
}