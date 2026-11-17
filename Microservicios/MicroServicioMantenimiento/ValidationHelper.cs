namespace MicroServicioMantenimiento;

public static class ValidationHelper
{
    private static readonly string[] Estados = { "Solicitada", "Autorizada", "EnTaller", "Cerrada", "Rechazada" };
    private static readonly string[] Tipos = { "Preventivo", "Correctivo", "Predictivo" };

    public static bool EsEstadoOrdenValido(string estado) => Estados.Contains(estado);

    public static bool EsTipoValido(string tipo) => Tipos.Contains(tipo);
}
