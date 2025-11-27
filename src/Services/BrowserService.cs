using PuppeteerSharp;
using PuppeteerSharp.Media;

namespace AgencyCardPro.Services
{
    public class BrowserService : IDisposable
    {
        private static IBrowser? _browser;
        private static readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);
        private bool _disposed;

        public async Task<IBrowser> GetBrowserAsync()
        {
            await _semaphore.WaitAsync();
            try
            {
                if (_browser == null || !_browser.IsConnected)
                {
                    // Download Chromium if not already installed
                    var browserFetcher = new BrowserFetcher();
                    var installedBrowser = await browserFetcher.DownloadAsync();

                    // Launch the browser
                    _browser = await Puppeteer.LaunchAsync(new LaunchOptions
                    {
                        Headless = true,
                        ExecutablePath = installedBrowser.GetExecutablePath(),
                        Args = new[] 
                        { 
                            "--no-sandbox", 
                            "--disable-dev-shm-usage",
                            "--disable-setuid-sandbox"
                        }
                    });
                }
                return _browser;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<byte[]> GeneratePdfAsync(string htmlContent)
        {
            var browser = await GetBrowserAsync();
            using var page = await browser.NewPageAsync();
            await page.SetContentAsync(htmlContent);
            return await page.PdfDataAsync(new PdfOptions
            {
                Format = PaperFormat.A4,
                PrintBackground = true,
                MarginOptions = new MarginOptions
                {
                    Top = "20mm",
                    Bottom = "20mm",
                    Left = "20mm",
                    Right = "20mm"
                }
            });
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    _browser?.CloseAsync().GetAwaiter().GetResult();
                    _browser?.Dispose();
                }
                _disposed = true;
            }
        }

        ~BrowserService()
        {
            Dispose(false);
        }
    }
}
