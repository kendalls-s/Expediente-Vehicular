namespace MicroServicioUsuarios;

public static class ValidationHelper
{
    public static bool EsCorreoValido(string correo)
    {
        return !string.IsNullOrWhiteSpace(correo) && correo.Contains("@");
    }
}
