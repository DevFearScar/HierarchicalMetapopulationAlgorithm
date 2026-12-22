using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Hma.InitializationDemo;

/// <summary>
/// Лёгкий встроенный локальный HTTP-сервер для отображения HTML-дашборда с результатами
/// прямо из оперативной памятb.
/// </summary>
public sealed class DemoWebServer(string htmlContent)
{
    private readonly byte[] _htmlBytes = Encoding.UTF8.GetBytes(htmlContent ?? throw new ArgumentNullException(nameof(htmlContent)));

    /// <summary>
    /// Запуск локального HTTP-сервера на свободном порту 127.0.0.1 и открытие страницы в браузере.
    /// Сервер работает до нажатия Enter в консоли или сигнала отмены.
    /// </summary>
    public void StartAndWait(bool openBrowser = true)
    {
        var port = GetAvailablePort();
        var url = $"http://127.0.0.1:{port}/";

        using var listener = new HttpListener();
        listener.Prefixes.Add(url);
        listener.Start();

        Console.WriteLine();
        Console.WriteLine("==========================================================================================");
        Console.WriteLine($"  HTML-дашборд запущен в памяти: {url}");
        Console.WriteLine("  Результаты на диск не сохраняются. Нажмите Enter в консоли для завершения сервера.");
        Console.WriteLine("==========================================================================================");

        if (openBrowser)
            TryOpenBrowser(url);

        using var cts = new CancellationTokenSource();
        var serverTask = Task.Run(() => ListenLoopAsync(listener, cts.Token), cts.Token);

        Console.ReadLine();

        cts.Cancel();
        listener.Stop();

        try
        {
            serverTask.Wait(TimeSpan.FromSeconds(2));
        }
        catch (AggregateException)
        {
        }
    }

    private async Task ListenLoopAsync(HttpListener listener, CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested && listener.IsListening)
        {
            HttpListenerContext context;
            try
            {
                context = await listener.GetContextAsync();
            }
            catch (HttpListenerException)
            {
                break;
            }
            catch (ObjectDisposedException)
            {
                break;
            }

            try
            {
                var response = context.Response;
                response.ContentType = "text/html; charset=utf-8";
                response.ContentEncoding = Encoding.UTF8;
                response.StatusCode = (int)HttpStatusCode.OK;
                response.ContentLength64 = _htmlBytes.Length;

                await response.OutputStream.WriteAsync(_htmlBytes, cancellationToken);
                response.OutputStream.Close();
            }
            catch (Exception)
            {
            }
        }
    }

    private static int GetAvailablePort()
    {
        using var tcpListener = new TcpListener(IPAddress.Loopback, 0);
        tcpListener.Start();
        var port = ((IPEndPoint)tcpListener.LocalEndpoint).Port;
        tcpListener.Stop();
        return port;
    }

    private static void TryOpenBrowser(string url)
    {
        try
        {
            Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[INFO] Не удалось автоматически открыть браузер ({ex.Message}). Откройте ссылку вручную: {url}");
        }
    }
}
