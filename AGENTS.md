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
dotnet build PaginaEEST1.sln -c Release
```

- Solo se puede hacer el commit si la compilación termina con **0 errores** (código de salida 0). Si falla, no se hace el commit: primero se corrigen los errores y se vuelve a compilar.
- **No añadir advertencias nuevas.** El proyecto ya tiene advertencias, sobre todo de nulabilidad (`CS86xx`) y de APIs obsoletas de AntDesign (`CS0618`). El máximo permitido es `MAX_WARNINGS` en `.github/workflows/build.yml` (31 en una compilación limpia); el workflow falla si se supera. Si se corrigen advertencias, bajar ese número en la misma PR.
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

- Antes de escribir o cambiar código que use una librería, framework, SDK o herramienta (.NET, ASP.NET Core, Blazor, Entity Framework Core, el proveedor de MySQL, AntDesign Blazor, Microsoft.Identity.Web, GitHub Actions, etc.), consultar **siempre** su documentación actual con el MCP de **Context7** (https://context7.com/).
- Esto incluye actualizar o migrar versiones de paquetes, configurar librerías, usar APIs y resolver errores propios de una librería. No fiarse solo de lo que el agente «recuerda»: puede estar desactualizado.
- Flujo: primero `resolve-library-id` para obtener el ID de la librería y después `query-docs` con ese ID, indicando la versión que usa el proyecto (la de `PaginaEEST1.csproj`) y `C#` como lenguaje.
- Si Context7 no tiene la librería o no responde, avisar al usuario e indicar qué otra fuente se usó (documentación oficial, repositorio, NuGet).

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
