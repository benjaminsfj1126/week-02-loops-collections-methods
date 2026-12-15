string[] planetCodes = { "ORION-4", "KAPPA-9", "LYRA-2", "NOVA-7", "VEGA-3" };
bool found = false;

Console.WriteLine(planetCodes.Length);
Console.WriteLine(planetCodes[0]);
Console.WriteLine(planetCodes[4]);

foreach (string planet in planetCodes)
{
    if (planet == "KAPPA-9")
    {
        found = true;
    }
}

Console.WriteLine($"Found KAPPA-9: {found}");