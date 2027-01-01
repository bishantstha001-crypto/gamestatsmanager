using System;
using System.Collections.Generic;
using System.Text;

namespace GameStats;

public static class Search
{
    // Binary search, O(log n). The list must be sorted by ID.
    public static Player? ById(IList<Player> sorted, int id)
    {
        int low = 0, high = sorted.Count - 1;
        while (low <= high)
        {
            int mid = low + (high - low) / 2;
            if (sorted[mid].Id == id) return sorted[mid];
            if (sorted[mid].Id < id) low = mid + 1;
            else high = mid - 1;
        }
        return null;
    }

    // Linear search, O(n). Usernames are not in sorted order.
    public static Player? ByUsername(IEnumerable<Player> players, string name)
    {
        var wanted = name.Trim();
        foreach (var p in players)
            if (p.Username.Equals(wanted, StringComparison.OrdinalIgnoreCase))
                return p;
        return null;
    }
}