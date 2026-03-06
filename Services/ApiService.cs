using System.Net.Http.Json;
using ProyectoGeneracionPdf.Models;

namespace ProyectoGeneracionPdf.Services;

public class ApiService
{
    private readonly HttpClient _http;

    public ApiService()
    {
        _http = new HttpClient();
    }

    public async Task<ObtenerDatosComprobantePreliminar> ObtenerFactura()
    {
        string url = "https://localhost:44373/api/pagos/Facturacion/datosFacturacion?documentType=BV&documentNumber=B600-0200148&idActor=1683128&idMarca=1";

        var result = await _http.GetFromJsonAsync<Response>(url);

        return result.results;
    }
}