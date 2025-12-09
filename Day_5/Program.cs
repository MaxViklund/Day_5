using System.Globalization;

int nmbrOfFreshIngredients = 0;

var fresh = Input.freshInput
    .Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries)
    .Select(l => l.Trim())
    .Select(line =>
    {
        var parts = line.Split('-', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length != 2
            || !long.TryParse(parts[0].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var start)
            || !long.TryParse(parts[1].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var end))
        {
            throw new FormatException($"Invalid range line: {line}");
        }
        return (Start: start, End: end);
    })
    .ToList();

foreach (var ingredientLine in Input.ingredientInput
    .Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries)
    .Select(l => l.Trim()))
{
    if (!long.TryParse(ingredientLine, NumberStyles.Integer, CultureInfo.InvariantCulture, out var ingredient))
    {
        Console.WriteLine($"Skipping invalid ingredient: {ingredientLine}");
        continue;
    }

    var isFresh = fresh.Any(range => ingredient >= range.Start && ingredient <= range.End);
    Console.WriteLine($"Ingredient {ingredient} is fresh: {isFresh}");
    if (isFresh)
    {
        nmbrOfFreshIngredients++;
    }
}
Console.WriteLine($"Number of fresh ingredients: {nmbrOfFreshIngredients}");
Console.ReadLine();