using System;
using System.Globalization;
using System.Linq;
using System.Collections.Generic;
using System.Numerics;

var ranges = Input.freshInput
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
        if (end < start) (start, end) = (end, start);
        return (Start: start, End: end);
    })
    .ToList();

ranges.Sort((a, b) =>
{
    var c = a.Start.CompareTo(b.Start);
    return c != 0 ? c : a.End.CompareTo(b.End);
});

var merged = new List<(long Start, long End)>();
foreach (var r in ranges)
{
    if (merged.Count == 0)
    {
        merged.Add(r);
        continue;
    }

    var last = merged[^1];
    // merge if overlapping or adjacent
    if (r.Start <= last.End + 1)
    {
        merged[^1] = (last.Start, Math.Max(last.End, r.End));
    }
    else
    {
        merged.Add(r);
    }
}

BigInteger uniqueCount = 0;
foreach (var m in merged)
{
    uniqueCount += (BigInteger)(m.End - m.Start) + 1;
}

Console.WriteLine($"Unique numbers covered by fresh ranges: {uniqueCount}");
Console.ReadLine();