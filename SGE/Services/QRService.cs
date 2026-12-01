using QRCoder;

namespace SGE.Services
{
    public interface IQRService
    {
        /// <summary>
        /// Genera un código QR con el contenido indicado y lo devuelve como data URI
        /// (<c>data:image/png;base64,...</c>), listo para usar en el atributo <c>src</c> de una imagen.
        /// </summary>
        /// <param name="content">Texto o enlace que se codifica en el QR.</param>
        /// <param name="pixelsPerModule">Tamaño en píxeles de cada módulo (cuadradito) del QR.</param>
        string GenerateQRCode(string content, int pixelsPerModule = 20);
    }

    public class QRService : IQRService
    {
        public string GenerateQRCode(string content, int pixelsPerModule = 20)
        {
            // El QR se genera en el propio servidor con QRCoder (licencia MIT), sin depender de servicios externos.
            byte[] png = PngByteQRCodeHelper.GetQRCode(content, QRCodeGenerator.ECCLevel.Q, pixelsPerModule);

            return $"data:image/png;base64,{Convert.ToBase64String(png)}";
        }
    }
}
