// See https://aka.ms/new-console-template for more information
using ChainResponsibityPattern.CustomerHandlers;
using ChainResponsibityPattern.Handlers;
using ChainResponsibityPattern.Models;

Console.WriteLine("Hello, World!");


var vipHandler = new VIPDiscountHandler();

vipHandler.SetNextHandler(new RegularDiscountHandler())
          .SetNextHandler(new NewCustomerDiscountHandler())
          .SetNextHandler(new NoDiscountHandler());

// Create test customers
var customers = new List<Customer>
            {
                new Customer
                {
                    Id = 1001,
                    Name = "Emma Watson",
                    Type = CustomerType.IsViP,
                    OrderTotal = 1250.50m
                },
                new Customer
                {
                    Id = 1002,
                    Name = "John Smith",
                    Type = CustomerType.IsRegular,
                    OrderTotal = 750.25m
                },
                new Customer
                {
                    Id = 1003,
                    Name = "Alice Johnson",
                    Type = CustomerType.IsNew,
                    OrderTotal = 320.00m
                },
                new Customer
                {
                    Id = 1004,
                    Name = "Bob Brown",
                    Type = CustomerType.IsWalking,
                    OrderTotal = 99.99m
                },
                new Customer
                {
                    Id = 1005,
                    Name = "Charlie Wilson",
                    Type = CustomerType.IsViP,
                    OrderTotal = 5000.00m
                }
            };

//// Process each customer through the chain
//foreach (var customer in customers)
//{
//    ProcessCustomerDiscount(vipHandler, customer);
//}

Console.WriteLine("\n=== Demonstrating Chain Flexibility ===");
DemonstrateChainFlexibility();

Console.WriteLine("\n=== Interactive Mode ===");
RunInteractiveMode();

static void ProcessCustomerDiscount(DiscountHandler handler, Customer customer)
{
    Console.WriteLine($"Processing: {customer.Name} (ID: {customer.Id})");
    Console.WriteLine($"Customer Type: {customer.Type}");
    Console.WriteLine($"Original Order Total: ${customer.OrderTotal:F2}");

    // Calculate discount by passing through the chain
    decimal finalPrice = handler.CalculateDiscount(customer, customer.OrderTotal);
    decimal discountAmount = customer.OrderTotal - finalPrice;
    decimal discountPercentage = customer.OrderTotal > 0
        ? (discountAmount / customer.OrderTotal) * 100
        : 0;

    // Color-coded output based on discount
    if (discountAmount > 0)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"✅ Discount Applied: ${discountAmount:F2} ({discountPercentage:F0}% off)");
        Console.WriteLine($"Final Price: ${finalPrice:F2}");
    }
    else
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"ℹ️ No Discount Applied");
        Console.WriteLine($"Final Price: ${finalPrice:F2}");
    }

    Console.ResetColor();
    Console.WriteLine(new string('=', 60) + "\n");
}

static void DemonstrateChainFlexibility()
{
    // Different chain configurations
    Console.WriteLine("1. VIP Priority Chain (VIP → Regular → New → None):");
    var vipPriorityChain = new VIPDiscountHandler()
        .SetNextHandler(new RegularDiscountHandler())
        .SetNextHandler(new NewCustomerDiscountHandler())
        .SetNextHandler(new NoDiscountHandler());

    var testCustomer = new Customer
    {
        Name = "Test Customer",
        Type = CustomerType.IsRegular,
        OrderTotal = 100m
    };

    decimal result = vipPriorityChain.CalculateDiscount(testCustomer, testCustomer.OrderTotal);
    Console.WriteLine($"   Regular customer gets: ${result} (10% discount)");

    Console.WriteLine("\n2. New Customer Priority Chain (New → VIP → Regular → None):");
    var newCustomerPriorityChain = new NewCustomerDiscountHandler()
        .SetNextHandler(new VIPDiscountHandler())
        .SetNextHandler(new RegularDiscountHandler())
        .SetNextHandler(new NoDiscountHandler());

    result = newCustomerPriorityChain.CalculateDiscount(testCustomer, testCustomer.OrderTotal);
    Console.WriteLine($"   Regular customer gets: ${result} (5% discount if New handler catches first)");

    Console.WriteLine("\n3. No Discount Chain (Only NoDiscountHandler):");
    var noDiscountChain = new NoDiscountHandler();
    result = noDiscountChain.CalculateDiscount(testCustomer, testCustomer.OrderTotal);
    Console.WriteLine($"   Regular customer gets: ${result} (No discount)");

    Console.WriteLine(new string('=', 60) + "\n");
}

static void RunInteractiveMode()
{
    // Build the standard chain
    var standardChain = new VIPDiscountHandler()
        .SetNextHandler(new RegularDiscountHandler())
        .SetNextHandler(new NewCustomerDiscountHandler())
        .SetNextHandler(new NoDiscountHandler());

    bool continueRunning = true;

    while (continueRunning)
    {
        try
        {
            var customer = GetCustomerInput();
            ProcessCustomerDiscount(standardChain, customer);

            Console.Write("Calculate another discount? (y/n): ");
            continueRunning = Console.ReadLine()?.Trim().ToLower() == "y";
            Console.WriteLine();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}. Please try again.\n");
        }
    }
}

static Customer GetCustomerInput()
{
    var customer = new Customer();

    Console.WriteLine("--- Enter Customer Details ---");

    Console.Write("Customer Name: ");
    customer.Name = Console.ReadLine() ?? "Unknown Customer";

    customer.Id = new Random().Next(1000, 9999);

    Console.Write("Order Total: $");
    if (!decimal.TryParse(Console.ReadLine(), out decimal orderTotal))
    {
        throw new ArgumentException("Invalid order total");
    }
    customer.OrderTotal = orderTotal;

    Console.WriteLine("\nSelect Customer Type:");
    Console.WriteLine("1. VIP (20% discount)");
    Console.WriteLine("2. Regular (10% discount)");
    Console.WriteLine("3. New (5% discount)");
    Console.WriteLine("4. Walking (No discount)");
    Console.Write("Choice (1-4): ");

    string choice = Console.ReadLine() ?? "4";
    customer.Type = choice switch
    {
        "1" => CustomerType.IsViP,
        "2" => CustomerType.IsRegular,
        "3" => CustomerType.IsNew,
        _ => CustomerType.IsWalking
    };

    return customer;
}