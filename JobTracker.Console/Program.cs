List<string> applications = new();

// Menu functionality
while (true)
{
    Console.WriteLine("1. Add application");
    Console.WriteLine("2. View applications");
    Console.WriteLine("3. Exit");

    string? choice = Console.ReadLine();

    if (choice == "1")
    {
        Console.Write("Company name: ");
        string? company = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(company))
        {
            applications.Add(company);
            Console.WriteLine("Application added.");
        }
    }
    else if (choice == "2")
    {
        foreach (string app in applications)
        {
            Console.WriteLine(app);
        }
    }
    else if (choice == "3")
    {
        break;
    }
}