using QRCoder;

namespace ExpedienteWeb.Services;

public static class QrService
{
    public static byte[] Png(string contenido)
    {
        using var gen = new QRCodeGenerator();
        using var datos = gen.CreateQrCode(contenido, QRCodeGenerator.ECCLevel.Q);
        return new PngByteQRCode(datos).GetGraphic(10);
    }
}
