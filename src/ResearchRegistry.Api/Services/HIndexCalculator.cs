namespace ResearchRegistry.Api.Services;

public static class HIndexCalculator
{
    /// <summary>
    /// h-индекс: максимальное h, при котором у автора есть h публикаций,
    /// процитированных не менее h раз каждая.
    /// </summary>
    public static int Calculate(IEnumerable<int> citationCounts)
    {
        var sorted = citationCounts.OrderByDescending(c => c).ToList();

        var h = 0;
        while (h < sorted.Count && sorted[h] >= h + 1)
        {
            h++;
        }

        return h;
    }
}
