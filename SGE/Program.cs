using SGE.Data;
using SGE.Services;
using Microsoft.EntityFrameworkCore;
using SGE.Components;
// Autenticación local (ASP.NET Core Identity)
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using SGE.Data.Models.Identity;
using SGE.Services.Identity;
using SGE.Shared;
using Microsoft.AspNetCore.Localization;
using System.Globalization;
using AntDesign;
using ImageService = SGE.Services.ImageService;
using Microsoft.Extensions.Options;
using Mapster;
using MapsterMapper;

namespace SGE
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            var connectionString = builder.Configuration["ConnectionString"];
            var serverVersion = ServerVersion.AutoDetect(connectionString);

            builder.Services.AddDbContextFactory<SGEDbContext>(options =>
                options.UseMySql(connectionString, serverVersion)
                       .LogTo(Console.WriteLine, LogLevel.Information)
                       .EnableSensitiveDataLogging() // Muestra datos sensibles en los logs (solo para desarrollo)
                       .EnableDetailedErrors()       // Detalla los errores en los logs
            );

            // Autenticación local con ASP.NET Core Identity: usuarios, contraseñas y roles en la propia base de datos
            builder.Services.AddCascadingAuthenticationState();
            builder.Services.AddScoped<AuthenticationStateProvider, IdentityRevalidatingAuthenticationStateProvider>();

            builder.Services.AddAuthentication(options =>
                {
                    options.DefaultScheme = IdentityConstants.ApplicationScheme;
                    options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
                })
                .AddIdentityCookies();

            builder.Services.AddIdentityCore<ApplicationUser>(options =>
                {
                    // Contraseñas: mínimo 8 caracteres, con al menos un número y una minúscula
                    options.Password.RequiredLength = 8;
                    options.Password.RequireDigit = true;
                    options.Password.RequireLowercase = true;
                    options.Password.RequireUppercase = false;
                    options.Password.RequireNonAlphanumeric = false;
                    options.Password.RequiredUniqueChars = 4;

                    // Bloqueo temporal tras varios intentos fallidos
                    options.Lockout.MaxFailedAccessAttempts = 5;
                    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(10);
                    options.Lockout.AllowedForNewUsers = true;

                    // Se inicia sesión con el DNI (solo números); el correo es opcional
                    options.User.AllowedUserNameCharacters = "0123456789";
                    options.User.RequireUniqueEmail = false;
                    options.SignIn.RequireConfirmedAccount = false;
                })
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<SGEDbContext>()
                .AddSignInManager()
                .AddDefaultTokenProviders()
                .AddErrorDescriber<SpanishIdentityErrorDescriber>()
                .AddPasswordValidator<DocumentPasswordValidator>()
                .AddClaimsPrincipalFactory<AppClaimsPrincipalFactory>();

            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.Cookie.Name = "SGE.Auth";
                options.LoginPath = "/Account/Login";
                options.LogoutPath = "/Auth/Logout";
                options.AccessDeniedPath = "/Account/AccessDenied";
                options.ExpireTimeSpan = TimeSpan.FromHours(8);
                options.SlidingExpiration = true;
            });

            // Revisar cada 5 minutos que la sesión siga siendo válida (usuario bloqueado, eliminado o con otro rol)
            builder.Services.Configure<SecurityStampValidatorOptions>(options =>
                options.ValidationInterval = TimeSpan.FromMinutes(5));

            builder.Services.AddControllersWithViews();

            // HttpClient para los componentes que piden imágenes a la API (AreasABM, ItemTable).
            // Antes lo registraba Microsoft.Identity.Web de forma implícita.
            builder.Services.AddHttpClient();

            // Autorización: roles y, para los EMATP responsables de computadoras, una política propia
            builder.Services.AddAuthorization(options =>
                options.AddPolicy(AppPolicies.GestionComputadoras, policy => policy
                    .RequireRole(AppRoles.Ematp)
                    .RequireClaim(AppClaimTypes.ManagesComputers, "true")));

            // Servicios
            builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents();
            builder.Services.AddHostedService<InitData>();
            builder.Services.AddAntDesign();

            // Datos de la escuela (nombre, logo, contacto), configurables en la sección "School"
            builder.Services.Configure<SGE.Shared.SchoolOptions>(builder.Configuration.GetSection(SGE.Shared.SchoolOptions.SectionName));

            // Registrar los Servicios Hospedados personalizados
            builder.Services.AddHostedService<RequestsHostedService>();

            // Registrar los servicios personalizados
            builder.Services.AddScoped<IItemService, ItemService>();
            builder.Services.AddScoped<IComputerService, ComputerService>();
            builder.Services.AddScoped<IQRService, QRService>();
            builder.Services.AddScoped<IRequestService, RequestService>();
            builder.Services.AddScoped<IUserAccountService, UserAccountService>();
            builder.Services.AddScoped<IOrientationService, OrientationService>();
            builder.Services.AddScoped<ISchoolEnrollmentService, SchoolEnrollmentService>();
            builder.Services.AddScoped<IAreaService, AreaService>();
            builder.Services.AddScoped<IFloorPlanService, FloorPlanService>();
            builder.Services.AddScoped<IImageService, ImageService>();
            builder.Services.AddScoped<ICategoryService, CategoryService>();
            builder.Services.AddScoped<ILoanService, LoanService>();
            builder.Services.AddScoped<ILoanDeskService, LoanDeskService>();
            builder.Services.AddScoped<ISchoolSettingsService, SchoolSettingsService>();
            builder.Services.AddScoped<IEducationalEmailService, EducationalEmailService>();
            builder.Services.AddScoped<IReservationService, ReservationService>();
            builder.Services.AddScoped<IReservableAreaService, ReservableAreaService>();
            builder.Services.AddScoped<IAttendanceService, AttendanceService>();
            builder.Services.AddScoped<IStudentService, StudentService>();

            // Mapster: mapeos entre entidades y view models (ver la sección «Mapeos: Mapster» de AGENTS.md).
            // - Las reglas van en clases que implementan IRegister, en Data/Mapping; Scan las busca en
            //   este ensamblado y las carga al arrancar, así que no hay que registrarlas una por una.
            // - TypeAdapterConfig es único para toda la app (singleton). Los servicios reciben IMapper
            //   (ServiceMapper, scoped como ellos) y usan _mapper.Config con ProjectToType en las consultas.
            var mapsterConfig = TypeAdapterConfig.GlobalSettings;
            mapsterConfig.Scan(typeof(Program).Assembly);
            builder.Services.AddSingleton(mapsterConfig);
            builder.Services.AddScoped<IMapper, ServiceMapper>();

            // Registrar los servicios Singleton


            // Cache
            builder.Services.AddMemoryCache();

            // Configurar la localización
            builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");

            builder.Services.Configure<RequestLocalizationOptions>(options =>
            {
                var supportedCultures = new List<CultureInfo>
                {
                    new CultureInfo("es-AR")
                };

                options.DefaultRequestCulture = new RequestCulture("es-AR");
                options.SupportedCultures = supportedCultures;
                options.SupportedUICultures = supportedCultures;
            });

            var app = builder.Build();

            // Configurar el pipeline de solicitud HTTP
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                app.UseHsts();
            }

            //Localizacion AntDesign
            LocaleProvider.SetLocale("es-Es");

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            // Añadir el middleware de localización
            var localizationOptions = app.Services.GetService<IOptions<RequestLocalizationOptions>>()?.Value;

            // Middleware de autenticación y autorización
            app.UseAuthentication();
            app.UseAuthorization();

            // Después de la autenticación: el token antifalsificación se valida con el usuario de la sesión
            app.UseAntiforgery();

            // Quien entra con la contraseña inicial (su DNI) tiene que cambiarla antes de usar el sistema
            app.Use(async (context, next) =>
            {
                var path = context.Request.Path;
                if (context.User.HasClaim(AppClaimTypes.MustChangePassword, "true")
                    && HttpMethods.IsGet(context.Request.Method)
                    && !path.StartsWithSegments("/Account")
                    && !path.StartsWithSegments("/Auth")
                    && !path.StartsWithSegments("/_framework")
                    && !path.StartsWithSegments("/_blazor")
                    && !path.StartsWithSegments("/_content")
                    && !Path.HasExtension(path.Value))
                {
                    context.Response.Redirect("/Account/ChangePassword");
                    return;
                }
                await next();
            });

            app.MapControllers();
            app.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode();

            app.Run();
        }
    }
}