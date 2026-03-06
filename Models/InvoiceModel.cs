namespace ProyectoGeneracionPdf.Models;

public class Response
{
    public string message { get; set; }
    public string messagePublic { get; set; }
    public ObtenerDatosComprobantePreliminar results { get; set; }
}

public class ObtenerDatosComprobantePreliminar
{
    public CompanyData companyData { get; set; }
    public headerDataDocument headerData { get; set; }
    public List<detailDataDocument> detailData { get; set; }
    public string brand { get; set; }

}
public class CompanyData
{
    public string businessName { get; set; }
    public string address { get; set; }
    public string phone { get; set; }
    public string ruc { get; set; }
    public string urlQr { get; set; }

}

public class headerDataDocument
{
    public string campus { get; set; }
    public string campusAddress { get; set; }
    public string campusPhone { get; set; }
    public string documentNumber { get; set; }
    public string documentDate { get; set; }
    public string dueDate { get; set; }
    public string igv { get; set; }
    public string totalAmount { get; set; }
    public string letters { get; set; }
    public string referenceDocument { get; set; }
    public string referenceNumberDocument { get; set; }
    public string businessName { get; set; }
    public string ruc { get; set; }
    public string address { get; set; }
    public string observations { get; set; }
    public string electronicVoucherLink { get; set; }
    public string electronicVoucheQr { get; set; }
    public string electronicVoucherLinkUserManual { get; set; }
    public string currency { get; set; }
    public string isIquitos { get; set; }
    public string isNewVersion { get; set; }
}

public class detailDataDocument
{
    public string itemCode { get; set; }
    public string description { get; set; }
    public int purchaseQty { get; set; }
    public double amount { get; set; }
}