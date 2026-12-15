while (true)
{
    Console.WriteLine("Hva er din kommando?");
    string? command = Console.ReadLine();
    if (command == "EXIT")
    {
        Console.WriteLine("Receiver stopped.");
        break;
    }
    Console.WriteLine($"Received: {command}");
}