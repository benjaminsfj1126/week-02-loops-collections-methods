List<string> specimens = new List<string>();

while (true)
{
    Console.Write("Command (ADD/REMOVE/LIST/COUNT/QUIT): ");
    string? command = Console.ReadLine();

    // TODO: Implementer kommandoene.
    // Tips: specimens må IKKE opprettes på nytt inne i løkken.

    if (command == "QUIT")
    {
        break;
    }
    else if (command == "ADD")
    {
        Console.WriteLine("What do you want to add? ");
        string? addToList = Console.ReadLine();

        if (addToList != null)
        {
            specimens.Add(addToList);
        }
    }
    else if (command == "REMOVE")
    {
        Console.WriteLine("What do you want to remove?");
        string? removeFromList = Console.ReadLine();

        if (removeFromList != null)
        {
            specimens.Remove(removeFromList);
        }
    }
    else if (command == "LIST")
    {
        foreach (string names in specimens)
        {
            Console.WriteLine(names);
        }
    }
    else if (command == "COUNT")
    {
        Console.WriteLine($"Specimen count: {specimens.Count}");
    }
    else
    {
        Console.WriteLine("UGYLDIG KOMMANDO");
    }
}


// Hovedfokus: programtilstand gjennom en session

// Lag en liten terminal som holder en liste med specimen-navn i minnet mens programmet kjører.

// Kommandoer:

// ADD → les et navn og legg det til
// REMOVE → les et navn og fjern det
// LIST → skriv alle navn
// COUNT → skriv antall
// QUIT → avslutt
// Krav:

// Bruk en kontinuerlig løkke.
// Listen skal opprettes før løkken slik at data overlever mellom kommandoene.
// Ugyldige kommandoer skal gi en melding, ikke krasj.
// Ikke bruk filer ennå; state skal kun leve mens prosessen kjører.