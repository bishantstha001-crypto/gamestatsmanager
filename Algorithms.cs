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

public static class Sorter
{
    // Manual merge sort: O(n log n) and stable. Returns a new list.
    public static List<T> MergeSort<T>(IEnumerable<T> items, Comparison<T> compare)
    {
        var list = items.ToList();
        if (list.Count <= 1) return list;

        int mid = list.Count / 2;
        var left = MergeSort(list.GetRange(0, mid), compare);
        var right = MergeSort(list.GetRange(mid, list.Count - mid), compare);

        // Merge: repeatedly take the smaller front item.
        var result = new List<T>(list.Count);
        int i = 0, j = 0;
        while (i < left.Count && j < right.Count)
            result.Add(compare(left[i], right[j]) <= 0 ? left[i++] : right[j++]);
        result.AddRange(left.Skip(i));
        result.AddRange(right.Skip(j));
        return result;
    }
}

// Strategy pattern: each report supplies its own ordering rule.
public interface IReportStrategy
{
    string Title { get; }
    int Compare(Player a, Player b);
}

public class MostActiveReport : IReportStrategy
{
    public string Title => "Most Active Players";
    public int Compare(Player a, Player b) => b.TotalHours.CompareTo(a.TotalHours);
}

public class TopScoreReport : IReportStrategy
{
    public string Title => "Top Scores";
    public int Compare(Player a, Player b) => b.TopScore.CompareTo(a.TopScore);
}