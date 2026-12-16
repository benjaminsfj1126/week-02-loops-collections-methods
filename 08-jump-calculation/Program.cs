Console.WriteLine(CalculateFuel(10, 3, 5));
Console.WriteLine(CalculateFuel(0, 4, 12));
Console.WriteLine(CalculateFuel(7, 2, 0));

static int CalculateFuel(int distance, int fuelPerUnit, int reserve)
{
    return (distance * fuelPerUnit) + reserve;
}

//! Parantesene rundt formel distance * fuelPerUnit + reserve er ikke nødvendig, men har de for at det skal være mer oversiktlig