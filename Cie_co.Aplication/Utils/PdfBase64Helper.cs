using DinkToPdf;
using DinkToPdf.Contracts;

using System.Drawing.Imaging;


namespace Cie_co.Aplication.Utils
{
    public class PdfBase64Helper(IConverter converter)
    {        

        public string ConvertPdfToBase64(byte[] pdfBytes)
        {
            return Convert.ToBase64String(pdfBytes);
        }

        public async Task<byte[]> ConvertHtmlToPdf(string html)
        {

            var doc = new HtmlToPdfDocument()
            {
                GlobalSettings = {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = Orientation.Portrait,
                PaperSize = PaperKind.A4,
            },
                Objects = {
                new ObjectSettings() {
                    PagesCount = true,
                    HtmlContent = html,
                    WebSettings = { DefaultEncoding = "utf-8" }
                }
            }
            };

            return converter.Convert(doc);
        }

        public string ConvertToBase64(string texto)
        {
            var bytes = System.Text.Encoding.UTF8.GetBytes(texto);
            return Convert.ToBase64String(bytes);
        }


    }
}
