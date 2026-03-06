using PuppeteerSharp;
using PuppeteerSharp.Media;

namespace ProyectoGeneracionPdf.Services;

public class PdfService
{
    public async Task GeneratePdf(string html, string output)
    {
        await new BrowserFetcher().DownloadAsync();

        var browser = await Puppeteer.LaunchAsync(new LaunchOptions
        {
            Headless = true
        });

        var page = await browser.NewPageAsync();

        await page.SetContentAsync(html);

        await page.PdfAsync(output, new PdfOptions
        {
            Format = PaperFormat.A4,
            PrintBackground = true
        });

        await browser.CloseAsync();
    }
}