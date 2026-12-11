namespace ExpedienteWeb.Security;

// Los microservicios no validan roles: el front los aplica con estas políticas.
public static class Policies
{
    public const string Admin = "Admin";
    public const string Gestion = "Gestion";
    public const string Operativo = "Operativo";
    public const string Reportes = "Reportes";

    public static void Registrar(Microsoft.AspNetCore.Authorization.AuthorizationOptions o)
    {
        o.FallbackPolicy = new Microsoft.AspNetCore.Authorization.AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
        o.AddPolicy(Admin, p => p.RequireRole(Roles.Administrador));
        o.AddPolicy(Gestion, p => p.RequireRole(Roles.Administrador, Roles.CoordinadorOperativo));
        o.AddPolicy(Operativo, p => p.RequireRole(Roles.Administrador, Roles.CoordinadorOperativo, Roles.Funcionario));
        o.AddPolicy(Reportes, p => p.RequireRole(Roles.Administrador, Roles.CoordinadorOperativo, Roles.Consulta));
    }
}
