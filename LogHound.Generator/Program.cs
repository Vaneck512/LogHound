using System.Globalization;

if (args.Length is < 2 or > 3 || string.IsNullOrWhiteSpace(args[0]) ||
    !int.TryParse(args[1], out int count) || count < 8)
{
    Console.Error.WriteLine("Использование: LogHound.Generator <файл> <число строк от 8> [seed]");
    return 1;
}

int seed = 0;
if (args.Length == 3 && !int.TryParse(args[2], out seed))
{
    Console.Error.WriteLine("Seed должен быть целым числом.");
    return 1;
}

var random = args.Length == 3 ? new Random(seed) : Random.Shared;
string[] ips = Enumerable.Range(1, 25).Select(n => $"192.0.2.{n}").ToArray();
string[] requests = ["GET /", "GET /about", "GET /index.html", "POST /login", "HEAD /admin"];
int burstStart = random.Next(count - 7);
string burstIp = ips[random.Next(ips.Length)];
var start = new DateTimeOffset(2026, 12, 1, 10, 0, 0, TimeSpan.FromHours(3));

try
{
    using var file = new StreamWriter(args[0]);
    for (int i = 0; i < count; i++)
    {
        bool burst = i >= burstStart && i < burstStart + 8;
        string ip = burst ? burstIp : ips[random.Next(ips.Length)];
        string request = burst ? "POST /login" : requests[random.Next(requests.Length)];
        int status = burst ? 401 : 200;
        string time = start.AddSeconds(i).ToString("dd/MMM/yyyy:HH:mm:ss", CultureInfo.InvariantCulture);
        int size = random.Next(100, 4097);
        file.WriteLine($"{ip} - - [{time} +0300] \"{request} HTTP/1.1\" {status} {size}");
    }
}
catch (Exception error) when (error is IOException or UnauthorizedAccessException
                              or ArgumentException or NotSupportedException)
{
    Console.Error.WriteLine($"Не удалось записать лог: {error.Message}");
    return 1;
}

return 0;

