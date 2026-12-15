





/*
using System.Net.Http.Json;
using HttpClinet clinet = new() {
    BaseAddress = new Uri("https://api.example.com/")
};

// Get and deserialize.
User? user = await clinet.GetFromJsonAsync<User>("users/1");
// Serialize and Post.
HttpResponseMessage response = await clinet.PostAsJsonAsync("users", new User { Name = "John Doe" });
*/






/*
var httpClient = new HttpClient
{
    BaseAddress = new Uri("https://jsonplaceholder.typicode.com/")
}; 
var todo1 = await httpClient.GetStringAsync("todos/1");
var todo2 = await httpClient.GetStringAsync("todos/2");
var todo3 = await httpClient.GetStringAsync("todos/3");

Task.WaitAll(todo1, todo2, todo3); 
*/




/*
int[] numbers = { 1, 2, 3, 4, 5 };
foreach (var number in numbers)
{
    Console.WriteLine($"Processing number: {number}");
    Thread.Sleep(5000); // Simulate some work
}

Parallel.ForEach(numbers, number =>
{
    Console.WriteLine($"Processing number: {number}");
    Thread.Sleep(5000); // Simulate some work
});
*/



/*
Console.WriteLine("Starting tasks...");
Task<String> task1 = Task.Run(() =>
{
    Thread.Sleep(5000);
    Console.WriteLine("Task 1 running...");
    return "Task 1 result.";
});
Console.WriteLine(await task1);
*/




/*
Console.WriteLine("Starting tasks...");
Task task1 = new Task(() =>
{
    Thread.Sleep(5000); // Simulate some work
    Console.WriteLine("Task 1 running");
});

Task task2 = new Task(() =>
{
    Thread.Sleep(3000); // Simulate some work
    Console.WriteLine("Task 2 running");
});

Task task3 = new Task(() =>
{
    Thread.Sleep(2000); // Simulate some work
    Console.WriteLine("Task 3 running");
});
Console.WriteLine();
Console.WriteLine("All tasks started..");

task1.Start();
task2.Start();
task3.Start();

Task.WaitAll(task1, task2, task3); // Wait for all tasks to complete

Console.WriteLine("All tasks completed.");

//Console.WriteLine();
//Console.WriteLine("Starting background ops.");
//BackgroundOp1();
//BackgroundOp2();
//BackgroundOp3();
//Console.WriteLine("background op completed.");
Console.WriteLine();
Console.WriteLine("starting parallel background ops");
Parallel.Invoke(BackgroundOp1, BackgroundOp2, BackgroundOp3); // running methods 
Console.WriteLine("All parallel background op completed.");


Console.ReadLine();

static void BackgroundOp1()
{
    Thread.Sleep(5000); // Simulate some work
    Console.WriteLine("Background operation 1 is running.");
}
static void BackgroundOp2()
{
    Thread.Sleep(3000); // Simulate some work
    Console.WriteLine("Background operation 2 is running.");
}
static void BackgroundOp3()
{
    Thread.Sleep(2000); // Simulate some work
    Console.WriteLine("Background operation 3 is running.");
}

*/