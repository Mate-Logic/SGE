# Reglas para agentes

Estas reglas se aplican a cualquier agente de IA (Claude Code, Copilot, Cursor, etc.) que trabaje en este repositorio.

## Repositorio de trabajo: solo el fork

- Todos los cambios se hacen en el fork **Mate-Logic/SGE** (https://github.com/Mate-Logic/SGE), que es el remoto `origin`.
- El remoto `upstream` (https://github.com/EEST1Chivilcoy/SGE) es el repositorio original. **Nunca** se hace push hacia él ni se abren pull requests, issues o comentarios en él.
- Con `upstream` solo se permite `git fetch`, y únicamente si se pide sincronizar el fork.
- Al abrir una pull request con `gh`, indicar siempre el repositorio de forma explícita, porque en un fork `gh` puede elegir el repositorio original por defecto:

  ```bash
  gh pr create --repo Mate-Logic/SGE --base main
  ```

## Sistema para cualquier escuela técnica

SGE no pertenece a una escuela concreta: tiene que poder usarlo cualquier escuela técnica sin tocar el código.

- **No escribir en el código** nombres, siglas, logos, direcciones, teléfonos, correos, redes sociales ni fotos de una escuela concreta.
- Los datos de identidad, contacto, redes, año de inicio de la orientación y logo los edita el administrador en **Administración → Configuración**. Se guardan en `SchoolSettings` y se leen **siempre** con `ISchoolSettingsService.GetAsync()`, que los guarda en caché; las pantallas y los servicios no usan `IOptions<SchoolOptions>`.
- Los años de la secundaria y sus divisiones se administran por separado en **Director → Años y divisiones**. Cada `Division` pertenece a un `SchoolYear`, tiene un salón de `Areas` y un `TypeShifts`; el turno del estudiante se obtiene de su división y no se carga individualmente. Los estudiantes guardan el año y, opcionalmente, una división. Cada división tiene un preceptor titular y puede tener una suplencia temporal por vez; `DivisionPreceptorAssignment` conserva el historial. Las divisiones anteriores se completan desde esa pantalla: el turno se migra desde los estudiantes solo cuando todos los valores coinciden y el salón siempre requiere asignación manual antes de admitir nuevos estudiantes.
- Los adultos a cargo de un estudiante son **responsables** (rol `Responsable`, entidad `Responsible`; no se usa «tutor» para el rol). Cada vínculo `StudentResponsible` tiene un nivel (`ResponsibleLevel`: tutor legal, familiar o autorizado a retirar) y un parentesco (`ResponsibleRelationship`). Todos los preceptores buscan y ven a todos los estudiantes en **Estudiantes** (`StudentService`); solo el preceptor titular de la división del estudiante, o el suplente mientras la suplencia no tenga fecha de fin, crea, vincula, edita o quita sus responsables, y el servicio lo vuelve a comprobar en cada operación.
- La sección `School` de la configuración (`SGE/appsettings.json`, *user secrets* o variables de entorno), con `SchoolOptions` (`SGE/Shared/SchoolOptions.cs`), solo da los valores iniciales de la configuración escolar hasta que el administrador guarda los suyos (o si los restablece). Un dato nuevo de configuración escolar se agrega en `SchoolSettings` (con su migración), `SchoolOptions` (valor inicial), los DTO y ViewModels de `SchoolSettings`, `SchoolSettingsService` y la pantalla de Configuración.
- Los textos de la interfaz usan términos genéricos («la escuela», «Gestión Escolar»).
- Las funciones que cada escuela puede usar o no (por ejemplo, la solicitud de correo educativo) las activa el administrador desde **Administración → Configuración**: se guardan en la base (entidad `SchoolSettings`, una sola fila) y se leen con `ISchoolSettingsService`, que las guarda en caché. Una opción nueva de este tipo se agrega como propiedad de `SchoolSettings` (con su migración) y en esa pantalla, con un valor por defecto que no obligue a ninguna escuela a usarla.

## Ramas y worktrees: nada de commits directos en `main`

- **Prohibido** hacer commits directamente en `main`, y también hacer push a `main`, aunque el cambio sea pequeño.
- El clon principal se queda siempre en `main` y solo se usa para actualizarlo (`git pull --ff-only`). No se edita código en él.
- Cada tarea se hace en su propio **worktree**, con una rama nueva creada desde `origin/main`:

  ```bash
  git fetch origin
  git worktree add ../SGE-worktrees/<descripcion-corta> -b <tipo>/<descripcion-corta> origin/main
  # p. ej. git worktree add ../SGE-worktrees/validar-reservas -b feat/validar-reservas origin/main
  ```

- Antes de cada commit, comprobar con `git branch --show-current` que no se está en `main`.
- Los cambios llegan a `main` solo mediante una pull request en el fork (`Mate-Logic/SGE`).
- Cuando la PR se fusiona, borrar el worktree y la rama:

  ```bash
  git worktree remove ../SGE-worktrees/<descripcion-corta>
  git branch -d <tipo>/<descripcion-corta>
  ```

### Protección en GitHub

`main` está protegida en GitHub con el ruleset **«Proteger main»**, sin excepciones (ni siquiera para administradores):

- No se puede hacer push directo, push forzado ni borrar la rama.
- Solo se fusiona mediante pull request, con todas las conversaciones resueltas.
- El check **`Compilar`** (workflow `.github/workflows/build.yml`) tiene que pasar, y la rama tiene que estar al día con `main`.

No modificar ni desactivar este ruleset ni el workflow para saltarse estas reglas.

## Compilación obligatoria antes de cada commit

Antes de cada commit, la solución tiene que compilar sin errores:

```bash
dotnet build SGE.sln -c Release
```

- Solo se puede hacer el commit si la compilación termina con **0 errores** (código de salida 0). Si falla, no se hace el commit: primero se corrigen los errores y se vuelve a compilar.
- **No añadir advertencias.** La compilación limpia tiene 0 advertencias. `MAX_WARNINGS` en `.github/workflows/build.yml` está en 0 y el workflow falla si aparece cualquier advertencia: corregirla (no ocultarla) antes del commit.
- No se permite «arreglar» la compilación saltándose las comprobaciones: nada de desactivar `Nullable`, añadir `#pragma warning disable` o `<NoWarn>` para ocultar problemas, comentar código que no compila, ni usar `git commit --no-verify`.
- Si la compilación no se puede ejecutar (falta el SDK, no hay red para restaurar paquetes, etc.), no hacer el commit: avisar al usuario y explicar el motivo.

## Documentación de librerías: Context7 obligatorio

### Antes de cualquier cambio: comprobar que Context7 está instalado

Antes de hacer **ningún** cambio en el repositorio (editar archivos, commits, ramas, PR), el agente tiene que comprobar que tiene disponible el MCP de Context7, es decir, las herramientas `resolve-library-id` y `query-docs` del servidor `context7`. Un conector de Context7 de la cuenta del usuario no cuenta: tiene que estar el servidor MCP en el propio agente.

- **Si está disponible:** verificarlo con una consulta real (`resolve-library-id` de una librería del proyecto, por ejemplo Entity Framework Core, y luego `query-docs` con el ID obtenido) y seguir.
- **Si no está instalado:** no hacer ningún cambio. Leer https://context7.com/get-started.md y seguir sus pasos:
  1. Instalarlo (requiere Node.js 22.13 o superior), con el cliente que corresponda (`--claude`, `--cursor`, `--vscode`, `--codex`, `--copilot`, `--gemini`, etc.):

     ```sh
     npx ctx7@latest setup --<cliente> --mcp --oauth --yes
     ```

  2. Pedir al usuario que inicie sesión; el agente no lo hace por él ni le pide una API key. En Claude Code: reiniciar, ejecutar `/mcp`, elegir `context7` y `Authenticate`.
  3. Verificar con `resolve-library-id` y `query-docs`. Si el servidor todavía no está cargado, informar que queda pendiente y **no** empezar los cambios hasta que funcione.

### Uso durante el trabajo

- Antes de escribir o cambiar código que use una librería, framework, SDK o herramienta (.NET, ASP.NET Core, Blazor, Entity Framework Core, el proveedor de MySQL, ASP.NET Core Identity, GitHub Actions, etc.), consultar **siempre** su documentación actual con el MCP de **Context7** (https://context7.com/).
- Excepción: para **Ant Design Blazor** se usa primero su MCP oficial (ver la sección siguiente); Context7 solo como respaldo.
- Esto incluye actualizar o migrar versiones de paquetes, configurar librerías, usar APIs y resolver errores propios de una librería. No fiarse solo de lo que el agente «recuerda»: puede estar desactualizado.
- Flujo: primero `resolve-library-id` para obtener el ID de la librería y después `query-docs` con ese ID, indicando la versión que usa el proyecto (la de `SGE.csproj`) y `C#` como lenguaje.
- Si Context7 no tiene la librería o no responde, avisar al usuario e indicar qué otra fuente se usó (documentación oficial, repositorio, NuGet).

## Ant Design Blazor: MCP oficial obligatorio

El proyecto usa [Ant Design Blazor](https://antblazor.com) (paquete `AntDesign`) para la interfaz. Para esta librería, la fuente **preferida y obligatoria** es su MCP oficial, **AntDesign.Docs.MCP** (https://antblazor.com/en-US/docs/mcp), y no Context7. Context7 queda solo como respaldo si el MCP oficial no tiene la información.

### Instalación (ya incluida en el repositorio)

No hay que instalar nada a mano: el servidor está configurado en el repositorio y se descarga solo desde NuGet con `dnx` (incluido en el SDK de .NET 10, que el proyecto ya necesita).

| Cliente | Archivo |
|---|---|
| Claude Code | `.mcp.json` |
| VS Code (Copilot) y Visual Studio | `.vscode/mcp.json` |

- En Claude Code, al abrir el repositorio por primera vez hay que aprobar el servidor `antdesign-docs` (o revisarlo con `/mcp`).
- Otros clientes (Cursor, Codex, etc.): añadir un servidor `stdio` con el comando `dnx AntDesign.Docs.MCP@1.6.2 --yes`.
- Para actualizar la versión del MCP, cambiarla en los dos archivos a la vez.

### Antes de cualquier cambio: comprobar que está disponible

Igual que con Context7, antes de tocar el repositorio el agente comprueba que tiene las herramientas del servidor `antdesign-docs`: `list_components`, `get_components_by_category`, `search_components`, `list_all_demos`, `list_demos_for_component`, `search_component_demos` y `get_demo_source`.

- Si no están cargadas, revisar que el cliente haya leído la configuración del repositorio (aprobar el servidor, reiniciar o recargar) y avisar al usuario.
- Mientras tanto se puede consultar la misma documentación por línea de comandos:

  ```bash
  dnx AntDesign.Docs.MCP@1.6.2 --yes component search Button,Input   # documentación y API
  dnx AntDesign.Docs.MCP@1.6.2 --yes demo list Table                  # ejemplos disponibles
  dnx AntDesign.Docs.MCP@1.6.2 --yes demo source Table:Pagination     # código de un ejemplo
  ```

### Uso

- Antes de usar o cambiar cualquier componente de Ant Design Blazor (`Table`, `Form`, `Modal`, `Layout`, `Sider`, `Flex`, etc.), consultar su API con `search_components` y los ejemplos con `search_component_demos` o `get_demo_source` (formato `Componente:Escenario`).
- El MCP documenta la última versión de Ant Design Blazor. Comprobar la versión del paquete `AntDesign` en `SGE.csproj` y, si es distinta, tenerlo en cuenta (puede haber parámetros nuevos o marcados como obsoletos).

## Interfaz: todo entra en la ventana, sin scroll de página

SGE es un sistema de gestión: cada pantalla tiene que entrar completa en la ventana. **La pestaña (`html`/`body`) nunca hace scroll**; solo pueden hacer scroll los componentes de adentro (el contenido del layout, tablas, listas, tarjetas, el menú lateral, modales).

- El layout de gestión (`SGE/Components/Layout/SGELayout.razor`, clase `sge-shell`) ocupa `100vh` y bloquea el scroll de `html` y `body`. No quitar ni pisar esas reglas.
- Las pantallas se arman para ocupar el alto disponible: lo que pueda crecer (tablas, listados) lleva su propio scroll (`overflow: auto`, `Table` con `ScrollY`, etc.), nunca la página.
- Nada de alturas fijas que superen la ventana ni de `min-height: 100vh` dentro del contenido (el layout ya ocupa la ventana).
- Antes de dar por terminado un cambio de interfaz, comprobarlo en el navegador: `document.scrollingElement.scrollHeight <= window.innerHeight` y sin barra de scroll en la pestaña, también con la ventana más chica.

## Interfaz: paleta de colores

Los colores salen del azul marino del logo y están definidos una sola vez en `SGE/wwwroot/app.css`:

- Ant Design se carga con `ant-design-blazor.variable.css` y sus colores se cambian con las variables `--ant-*` de `:root` (primario, éxito, advertencia, error). No volver a cargar `ant-design-blazor.css`, que trae el celeste por defecto fijo.
- **El modo claro es el predeterminado.** Cada usuario puede elegir el modo oscuro desde el menú lateral: se guarda en la cookie `SGE.Theme` (`SGE/Shared/AppTheme.cs`) y `App.razor` carga entonces `ant-design-blazor.dark.css` y pone `data-theme="dark"` en `<html>`. Solo aplica a las pantallas de gestión; las de cuenta y las públicas son siempre claras.
- Por eso los estilos propios no usan colores fijos de fondo ni de texto (`#fff`, `#333`, ...): usan las variables, que `app.css` redefine en `html[data-theme="dark"]`.
- Los estilos propios usan las variables `--sge-*` (fondo, superficies, bordes, textos, azul marino del menú) o las `--ant-primary-*`. **No escribir colores sueltos** (`#1890ff`, `#096dd9`, etc.) en los componentes.
- Un solo color de acción (el primario): los botones `Primary` se reservan para la acción principal de cada pantalla, no para todos los botones.

## Interfaz: pantallas, tablas y acciones

- Las pantallas de gestión se arman con `SgePage` (`SGE/Components/Layout/SgePage.razor`): título, descripción opcional y acciones principales arriba; el cuerpo ocupa el resto de la ventana.
- Las tablas llevan `Class="sge-table"`: se estiran hasta abajo aunque no tengan datos, con el encabezado fijo, scroll propio y la paginación al pie. Los filtros y la búsqueda van en el `TitleTemplate` de la tabla.
- Las acciones de cada fila se hacen con `RowAction` dentro de `<div class="sge-row-actions">`, en una `ActionColumn` alineada a la derecha: botón de solo ícono con el nombre en un tooltip, `ConfirmTitle` para pedir confirmación y `Danger` para lo destructivo. Solo la acción principal de la fila (por ejemplo, «Entregar» o «Devolver») usa `ShowLabel`.
- Personas en tablas: una sola columna «Apellido y nombre» («Pérez, Juan»), no dos columnas separadas.

## Interfaz: saludos con el primer nombre

Cuando la interfaz se dirige a la persona (saludos, mensajes de bienvenida), usa **solo el primer nombre**: «Hola, Bernardo», no «Hola, Bernardo Andrés». El nombre completo se muestra solo donde se identifica a la persona (datos de la cuenta, listados).

## Interfaz: CSS propio siempre con `!important`

Ant Design Blazor carga sus estilos con prioridad y pisa los propios. Por eso **toda declaración de CSS propio lleva `!important`**: en `app.css`, en los `<style>` de los `.razor` y en los `.razor.css`, aunque la regla no toque una clase `ant-*`.

```css
.sge-tile {
    padding: 14px 16px !important;
    background: var(--sge-surface) !important;
}
```

## Capas de datos: entidades, DTOs y ViewModels

Cada capa usa su propio tipo de clase y los datos se entregan **solo lo necesario**:

| Capa | Usa | Carpeta |
|---|---|---|
| Base de datos (EF Core) | Entidades | `SGE/Data/Models` |
| Servicios (`SGE/Services`) | DTOs: reciben y devuelven solo DTOs | `SGE/Data/DTOs` |
| Pantallas (`SGE/Components`) | ViewModels: muestran y editan solo ViewModels | `SGE/Data/ViewModels` |

- **Las entidades nunca salen de los servicios.** Ninguna pantalla ni componente usa `SGE.Data.Models` (la única excepción es `ApplicationUser` en las páginas de cuenta, porque lo piden `UserManager` y `SignInManager` de Identity).
- **Un DTO por uso, con solo los campos que hacen falta**: listado (`ItemDto`), detalle (`LoanDetailsDto`), formulario (`AreaFormDto`). Nada de devolver la entidad «por si acaso»: por ejemplo, del profesor de un préstamo viaja el nombre, no la entidad con sus datos personales.
- **Los ViewModels son de la pantalla**: llevan las validaciones de formulario (`[Required]`, etc.) y los datos calculados de presentación (`ImageUrl`, `DisplayName`, `Logo`). Los DTOs no llevan presentación. Excepción: `UserFormDto` conserva las validaciones porque `UserAccountService` las vuelve a comprobar en el servidor.
- Los datos que no vienen del formulario los pone el servicio, no la pantalla: el usuario conectado (profesor de un préstamo o de una solicitud), la fecha, el estado inicial.
- Los resultados de operaciones (`OperationResult`, `AccountResult`) no son DTOs de entidades y se quedan en los servicios.

## Mapeos: Mapster

Las conversiones entre capas se hacen con [Mapster](https://github.com/MapsterMapper/Mapster) (paquetes `Mapster` y `Mapster.DependencyInjection`). No se escriben mapeos a mano con `new XDto { ... }` o `new XViewModel { ... }` (salvo DTOs que se arman a partir de varias consultas, como `UserDto`).

- **Dónde van las reglas:** en `SGE/Data/Mapping`, una clase por entidad que implementa `IRegister` (por ejemplo, `ItemMapping`), con todas las reglas de esa entidad: entidad → DTO, DTO ↔ ViewModel y DTO → entidad. `Program.cs` las carga solas con `TypeAdapterConfig.GlobalSettings.Scan(...)`; no hay que registrarlas a mano.
- **Qué se configura:** solo lo que no coincide por nombre. Mapster compara los nombres de forma exacta (`ID` no es `Id`), así que esas propiedades se mapean con `.Map(dest => ..., src => ...)`. Las propiedades calculadas (solo `get`) del ViewModel se ignoran solas. Al pasar de DTO a entidad, ignorar con `.Ignore(...)` el `Id` y las navegaciones que resuelve el servicio.
- **En los servicios** se inyecta `IMapper` (`MapsterMapper`):
  - Consultas a la base: `query.ProjectToType<XDto>(_mapper.Config)`. El mapeo se traduce a SQL y la consulta trae **solo las columnas del DTO**: no hace falta `Include` y no hay consultas extra por fila. Las expresiones de `.Map(...)` tienen que poder traducirse a SQL: navegaciones con `!= null ? ... : ...` en lugar de `?.`, y nada de métodos propios.
  - Herencia (TPH): los datos de un tipo derivado se leen con `src is X ? ((X)src).Campo : null`. Solo funciona con tipos mapeados en EF: `RequestComputer` no lo está, así que se pregunta por `FailureRequest` e `InstallationRequest`.
  - DTO → entidad: `_mapper.Map<Entidad>(dto)` para crear y `_mapper.Map(dto, entidad)` para actualizar una entidad ya cargada.
- **En las pantallas** se inyecta `IMapper` (`@inject IMapper Mapper`; `MapsterMapper` y `SGE.Data.DTOs` ya están en `Components/_Imports.razor`): `Mapper.Map<List<XViewModel>>(await Servicio.GetX())` para mostrar y `Mapper.Map<XDto>(viewModel)` para guardar.
- **Limitaciones de EF:** `Distinct` dentro de una colección proyectada no se traduce; se hace en memoria después de la consulta (ver `LoanService.GetLoanList`). Un `Where` sobre una propiedad calculada con `CASE` del DTO tampoco: filtrar sobre la entidad **antes** de `ProjectToType`.
- **Documentación:** consultar la de Mapster con Context7 (`/mapstermapper/mapster`) indicando la versión de `SGE.csproj`.

## Consultas: solo lo necesario

- Filtrar, ordenar y contar en la base (en la consulta), no en memoria después de un `ToListAsync()`.
- Lecturas con `AsNoTracking()` y proyección a DTO; no cargar entidades enteras para mostrarlas.
- Nada de consultas dentro de un bucle (N+1): traer todo en una consulta o agrupar antes (`ToLookup`, `ToDictionary`).
- Actualizaciones o borrados de muchas filas con `ExecuteUpdate` / `ExecuteDelete`, sin traerlas a memoria.
- Siempre la versión asíncrona (`ToListAsync`, `SaveChangesAsync`, ...) salvo en código que no puede ser asíncrono.

## Dependencias: Dependabot

Dependabot (`.github/dependabot.yml`) revisa cada lunes los paquetes NuGet y las acciones de GitHub, y abre PR con las actualizaciones. Además, el repositorio tiene activadas las alertas de Dependabot, las actualizaciones de seguridad automáticas, el escaneo de secretos con protección de push y CodeQL.

- Las PR de Dependabot se revisan como cualquier otra: tienen que pasar el check **`Compilar`**. Si una actualización trae advertencias nuevas (por ejemplo, APIs marcadas como obsoletas), se corrigen en la misma rama antes de fusionar.
- Las versiones mayores de EF Core, ASP.NET Core, el proveedor de MySQL y la generación de código no se proponen solas: van atadas a una versión nueva de .NET y esa migración se hace a mano, en su propia PR.
- Para cambiar qué se actualiza o cómo se agrupa, editar `.github/dependabot.yml` (consultar su documentación con Context7).

## Mensajes de commit: Conventional Commits en español

Formato:

```
<tipo>(<ámbito opcional>): <descripción>

<cuerpo opcional>

<pie opcional>
```

- **Tipos** (en inglés, como define la especificación): `feat`, `fix`, `docs`, `style`, `refactor`, `perf`, `test`, `build`, `ci`, `chore`, `revert`.
- **Ámbito**: en minúsculas, la parte del proyecto afectada; por ejemplo `layout`, `deps`, `sge`, `reservas`.
- **Descripción**: en español, en infinitivo, en minúscula y sin punto final. Breve (unos 72 caracteres como máximo).
- **Cuerpo**: en español; explica el qué y el porqué cuando no sea obvio.
- **Cambios incompatibles**: añadir `!` tras el tipo o ámbito (`feat(api)!: ...`) y un pie `BREAKING CHANGE: <explicación>`.
- Usar tildes y eñes correctamente.

Ejemplos:

```
feat(reservas): validar solapamiento de horarios al crear una reserva
fix(layout): corregir referencia al index, antes apuntaba a /SGE/index y ahora a /
chore(deps): degradar Entity Framework Core a .NET 9 para compatibilidad con Pomelo
docs: actualizar instrucciones de instalación en el README
```
