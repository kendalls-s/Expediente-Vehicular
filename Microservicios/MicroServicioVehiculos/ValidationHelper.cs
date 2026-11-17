namespace MicroServicioVehiculos;

public static class ValidationHelper
{
    private static readonly string[] Estados = { "Activo", "EnTaller", "FueraDeServicio", "DadoDeBaja" };
    private static readonly string[] Unidades = { "km", "horas" };

    public static bool EsEstadoValido(string estado) => Estados.Contains(estado);

    public static bool EsUnidadMedidaValida(string unidad) => Unidades.Contains(unidad);
}
