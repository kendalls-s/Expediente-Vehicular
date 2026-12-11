namespace ExpedienteWeb.Models;

public class Rol
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
}

public class Usuario
{
    public int Id { get; set; }
    public int RolId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;

    // Al crear lleva la contraseña en texto plano (el servidor la cifra con BCrypt). Nunca mostrarla ni registrarla.
    public string PasswordHash { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;
}
