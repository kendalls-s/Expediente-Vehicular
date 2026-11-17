namespace MicroServicioVencimientos;

public static class ValidationHelper
{
    // Equivale al CHECK CK_Vencimiento_Fechas de la base de datos
    public static bool EsRangoFechasValido(DateTime fechaEmision, DateTime fechaVencimiento)
    {
        return fechaVencimiento >= fechaEmision;
    }
}
