using ProyectoGeneracionPdf.Services;

class Program
{
    static async Task Main(string[] args)
    {
        var apiService = new ApiService();

        Console.WriteLine("Consultando API..." + DateTime.Now);

        var factura = await apiService.ObtenerFactura();

        factura.brand = "zegel";

        var razorService = new RazorService();

        Console.WriteLine("Generando HTML..." + DateTime.Now);

        var html = await razorService.RenderAsync(
            "Templates/InvoiceTemplate.cshtml",
            factura
        );

        var pdfService = new PdfService();

        Console.WriteLine("Generando PDF..." + DateTime.Now);

        await pdfService.GeneratePdf(html, "factura.pdf");

        Console.WriteLine("PDF generado correctamente." + DateTime.Now);
    }
}