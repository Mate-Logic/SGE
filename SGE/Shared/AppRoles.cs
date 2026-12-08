using SGE.Data.Enums;

namespace SGE.Shared
{
    /// <summary>
    /// Roles del sistema. Los roles funcionales son los de la escuela; Administrador
    /// gestiona los usuarios y puede combinarse con un rol funcional.
    /// </summary>
    public static class AppRoles
    {
        public const string Administrador = "Administrador";
        public const string Directivo = "Directivo";
        public const string Ematp = "Ematp";
        public const string Profesor = "Profesor";
        public const string Preceptor = "Preceptor";
        public const string Secretario = "Secretario";
        public const string Estudiante = "Estudiante";
        public const string Responsable = "Responsable";

        /// <summary>Todos los roles, separados por comas, para [Authorize(Roles = ...)].</summary>
        public const string Todos = Administrador + "," + Directivo + "," + Ematp + "," + Profesor + "," + Preceptor + "," + Secretario + "," + Estudiante + "," + Responsable;

        /// <summary>
        /// Personal de la escuela (todos salvo estudiantes y responsables), para [Authorize(Roles = ...)].
        /// Por ejemplo, ven el plano del edificio.
        /// </summary>
        public const string Personal = Directivo + "," + Ematp + "," + Profesor + "," + Preceptor + "," + Secretario;

        /// <summary>Roles que piden y gestionan préstamos y peticiones, para [Authorize(Roles = ...)].</summary>
        public const string PrestamosYPeticiones = Profesor + "," + Ematp + "," + Directivo;

        /// <summary>Roles funcionales de la escuela (cada usuario tiene como máximo uno).</summary>
        public static readonly IReadOnlyList<string> Funcionales = [Directivo, Ematp, Profesor, Preceptor, Secretario, Estudiante, Responsable];

        public static readonly IReadOnlyList<string> All = [Administrador, .. Funcionales];

        /// <summary>
        /// Roles que pueden tener y pedir correo educativo: todos los de la escuela salvo los responsables,
        /// para [Authorize(Roles = ...)].
        /// </summary>
        public const string CorreoEducativo = Directivo + "," + Ematp + "," + Profesor + "," + Preceptor + "," + Secretario + "," + Estudiante;

        /// <summary>Si el rol funcional puede tener correo educativo (todos salvo los responsables).</summary>
        public static bool PuedeTenerCorreoEducativo(string? role) =>
            !string.IsNullOrWhiteSpace(role) && role != Responsable && Funcionales.Contains(role);

        public static string DisplayName(string? role) => role switch
        {
            Administrador => "Administrador",
            Directivo => "Equipo Directivo",
            Ematp => "EMATP",
            Profesor => "Profesor",
            Preceptor => "Preceptor",
            Secretario => "Secretaría",
            Estudiante => "Estudiante",
            Responsable => "Responsable",
            _ => "Sin rol"
        };

        /// <summary>Tipo de persona (discriminador de Person) que corresponde a cada rol funcional.</summary>
        public static TypePerson? ToTypePerson(string? role) => role switch
        {
            Directivo => TypePerson.SchoolDirector,
            Ematp => TypePerson.EMATP,
            Profesor => TypePerson.Teacher,
            Preceptor => TypePerson.Preceptor,
            Secretario => TypePerson.Secretary,
            Estudiante => TypePerson.Student,
            Responsable => TypePerson.Responsible,
            _ => null
        };
    }

    public static class AppClaimTypes
    {
        /// <summary>Presente cuando el usuario tiene que cambiar la contraseña antes de seguir.</summary>
        public const string MustChangePassword = "sge:must_change_password";

        /// <summary>Presente cuando el usuario es un EMATP responsable de computadoras.</summary>
        public const string ManagesComputers = "sge:manages_computers";

        /// <summary>Orientación cuyo depósito maneja el EMATP. Si no está, maneja todos los depósitos.</summary>
        public const string EmatpOrientation = "sge:ematp_orientation";

        /// <summary>Orientación del depósito del EMATP, o null si maneja todos (o no es EMATP).</summary>
        public static int? GetEmatpOrientationId(System.Security.Claims.ClaimsPrincipal user) =>
            int.TryParse(user.FindFirst(EmatpOrientation)?.Value, out var id) ? id : null;
    }

    /// <summary>Políticas de autorización (se registran en Program.cs).</summary>
    public static class AppPolicies
    {
        /// <summary>
        /// EMATP con la opción «Responsable de computadoras»: gestiona ordenadores, peticiones,
        /// cuentas escolares y préstamos de netbooks.
        /// </summary>
        public const string GestionComputadoras = "GestionComputadoras";
    }
}
