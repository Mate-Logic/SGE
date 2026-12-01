namespace SGE.Shared
{
    /// <summary>
    /// El DNI es el usuario para iniciar sesión. Se guarda sin puntos, espacios ni guiones
    /// para que «30.123.456» y «30123456» sean el mismo usuario.
    /// </summary>
    public static class DocumentNumber
    {
        public static string Normalize(string? value) =>
            new string((value ?? string.Empty).Where(c => !char.IsWhiteSpace(c) && c != '.' && c != '-').ToArray());
    }
}
