namespace LogHound.Core;

public sealed class ScanDetector
{
    public IReadOnlyList<Finding> Detect(IEnumerable<LogEntry> entries, int threshold, TimeSpan window)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(threshold, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(window, TimeSpan.Zero);

        var findings = new List<Finding>();
        var groups = entries.Where(entry => entry.Status == 404).GroupBy(entry => entry.Ip);

        foreach (var group in groups)
        {
            var requests = group.OrderBy(entry => entry.Time).ToArray();
            var pathCounts = new Dictionary<string, int>(StringComparer.Ordinal);
            int left = 0;
            int bestStart = 0;
            int bestEnd = 0;
            int bestCount = 0;

            for (int right = 0; right < requests.Length; right++)
            {
                var request = requests[right];
                pathCounts[request.Path] = pathCounts.GetValueOrDefault(request.Path) + 1;

                while (request.Time - requests[left].Time > window)
                {
                    string path = requests[left++].Path;
                    if (--pathCounts[path] == 0)
                    {
                        pathCounts.Remove(path);
                    }
                }

                if (pathCounts.Count > bestCount)
                {
                    bestCount = pathCounts.Count;
                    bestStart = left;
                    bestEnd = right;
                }
            }

            if (bestCount >= threshold)
            {
                findings.Add(new Finding(group.Key, bestCount, requests[bestStart].Time, requests[bestEnd].Time));
            }
        }

        return findings;
    }
}
