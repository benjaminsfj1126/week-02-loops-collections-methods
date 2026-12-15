List<string> crew = new List<string> { "Bex", "Ivo", "Nia" };

crew.Add("Mira");
crew.Add("Sol");
crew.Remove("Bex");

Console.WriteLine($"Crew count: {crew.Count}");

foreach (string men in crew)
{
    Console.WriteLine(men);
}