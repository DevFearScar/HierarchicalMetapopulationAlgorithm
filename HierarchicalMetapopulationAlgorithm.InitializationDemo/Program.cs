using System.Diagnostics;
using System.Globalization;
using System.Text;
using Hma.InitializationDemo;

Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
Console.OutputEncoding = Encoding.UTF8;

var numberOfRuns = ParseIntArg(args, "--runs", 30);
var noBrowser = args.Any(a => a.Equals("--no-browser", StringComparison.OrdinalIgnoreCase));
var noServer = args.Any(a => a.Equals("--no-server", StringComparison.OrdinalIgnoreCase));

Console.WriteLine("==========================================================================================");
Console.WriteLine("          HIERARCHICAL METAPOPULATION ALGORITHM (HMA) — ТЕСТИРОВАНИЕ ИНИЦИАЛИЗАЦИИ");
Console.WriteLine("==========================================================================================\n");

var globalStopwatch = Stopwatch.StartNew();

var stage = new Stage(numberOfRuns);
var result = stage.Run();

globalStopwatch.Stop();
Console.WriteLine($"\nРасчёт завершён за {globalStopwatch.Elapsed.TotalSeconds:F2} с (результаты переданы в веб-дашборд, на диск не сохранялись).");

if (noServer)
    return;

var html = DemoDashboardRenderer.Render(result);
var webServer = new DemoWebServer(html);
webServer.StartAndWait(openBrowser: !noBrowser);

static int ParseIntArg(string[] cliArgs, string flag, int defaultValue)
{
    for (var i = 0; i < cliArgs.Length - 1; i++)
        if (cliArgs[i].Equals(flag, StringComparison.OrdinalIgnoreCase) && int.TryParse(cliArgs[i + 1], out var parsed) && parsed > 0)
            return parsed;

    return defaultValue;
}
