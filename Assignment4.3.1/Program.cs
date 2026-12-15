/*
 * Write a program in C# Sharp to calculate and print the Electricity bill of a given customer. 
 * The customer id., name and unit consumed by the user should be taken from the keyboard and 
 * display the total amount to pay to the customer. 
 * The charge are as follows: (you may change the charge sheet values)
 * 
Unit

Charge/unit

upto 199

@1.20

200 and above but less than 400

@1.50

400 and above but less than 600

@1.80

600 and above

@2.00

If bill exceeds $ 400 then a surcharge of 15% will be charged.

Test Data :
1001
James
800
Expected Output :
Customer IDNO :1001
Customer Name :James
unit Consumed :800
Amount Charges @$ 2.00 per unit : 1600.00
Surcharge Amount : 240.00
Net Amount Paid By the Customer : 1840.00
*/
using Assignment4._3._1;

Dictionary<string, Customer> customers = new Dictionary<string, Customer>();

int userChoice;
do
{
    Console.WriteLine();
    Console.WriteLine("===== Electricity Billing =====");
    Console.WriteLine("1. Add customer and show bill");
    Console.WriteLine("2. Find a customer's bill by ID");
    Console.WriteLine("3. Exit");
    Console.Write("Choose an option: ");
    userChoice = int.Parse(Console.ReadLine().Trim());
    switch (userChoice)
    {
        case 1: AddCustomer(); break;
        case 2: FindCustomer(); break;
        case 3: return;
        default: Console.WriteLine("Invalid option."); break;
    }
} while (userChoice != 3);

void AddCustomer()
{
    Console.Write("Enter customer ID: ");
    string id = Console.ReadLine().Trim();
    ArgumentNullException.ThrowIfNullOrEmpty(id, "Customer ID cannot be null or empty.");
    if (customers.ContainsKey(id))
    {
        Console.WriteLine($"Customer with ID {id} already exists.");
        return;
    }

    Console.Write("Enter customer name: ");
    string name = Console.ReadLine().Trim();
    ArgumentNullException.ThrowIfNullOrEmpty(name, "Customer name cannot be null or empty.");

    Console.Write("Enter units consumed: ");
    int unitsConsumed = int.Parse(Console.ReadLine().Trim());
    ArgumentNullException.ThrowIfNull(unitsConsumed, "Units consumed cannot be null.");

    var customer = new Customer(id, name, unitsConsumed);

    customers.Add(id, customer); // add customer to dictionary

    Console.WriteLine();
    new ElecBill(customer).DisplayBill(); // display bill for the customer
}

void FindCustomer()
{
    Console.Write("Enter customer ID to find: ");
    string id = Console.ReadLine().Trim();
    
    if (customers.TryGetValue(id, out Customer customer))
    {
        new ElecBill(customer).DisplayBill(); // display bill for the found customer
    }
    else
    {
        Console.WriteLine($"Customer with ID {id} not found.");
    }
}
