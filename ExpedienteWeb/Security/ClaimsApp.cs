namespace ExpedienteWeb.Security;

public static class ClaimsApp
{
    public const string UsuarioId = "usuarioId";
    public const string RolId = "rolId";
    public const string Jwt = "jwt";
    public const string Expira = "expira";
    public const string Pantalla = "pantalla";
}

public static class Roles
{
    public const string Administrador = "Administrador";
    public const string CoordinadorOperativo = "CoordinadorOperativo";
    public const string Funcionario = "Funcionario";
    public const string Consulta = "Consulta";

    public static readonly string[] Todos = { Administrador, CoordinadorOperativo, Funcionario, Consulta };
}
