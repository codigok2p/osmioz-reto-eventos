namespace OsmiozRetoEventos.Domain.Constants;

public static class EstadoEvento
{
    public const string Activo = "Activo";
    public const string Inactivo = "Inactivo";

    public static bool EsValido(string? estado) =>
        string.Equals(estado, Activo, StringComparison.Ordinal) ||
        string.Equals(estado, Inactivo, StringComparison.Ordinal);
}
