List<string> manifest = new List<string> { "LENS", "BATTERY", "FILTER", "CABLE" };

Console.WriteLine(ContainsItem(manifest, "SHORTS"));
Console.WriteLine(ContainsItem(manifest, "FILTER"));

static bool ContainsItem(List<string> items, string search)

{
    foreach (string tools in items)
    {
        if (tools == search)
        {
            return true;
        }
    }
    return false;
}