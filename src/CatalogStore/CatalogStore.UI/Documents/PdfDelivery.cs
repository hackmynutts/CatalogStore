using Microsoft.AspNetCore.Mvc;
using Microsoft.Net.Http.Headers;

namespace CatalogStore.UI.Documents
{
    // Entrega de los PDF de QuestPDF (factura, nota de crédito, proforma, tiquete).
    // Descarga (attachment) por defecto; con inline = true el navegador lo abre en su visor, que es lo que usa el botón Imprimir.
    // Imprimir el PDF en lugar de la página HTML garantiza la hoja carta del documento, sin depender del papel que tenga
    // configurado la impresora o el navegador de cada equipo.
    public static class PdfDelivery
    {
        public static IActionResult Send(ControllerBase controller, byte[] pdf, string fileName, bool inline)
        {
            if (!inline)
                return controller.File(pdf, "application/pdf", fileName);

            var disposition = new ContentDispositionHeaderValue("inline");
            disposition.SetHttpFileName(fileName);
            controller.Response.Headers[HeaderNames.ContentDisposition] = disposition.ToString();
            return controller.File(pdf, "application/pdf");
        }
    }
}
