<p align="center">
  <img src="./SGE/wwwroot/Images/System_Logo.webp" alt="Sistema de Gestión Escolar" width="120" />
</p>

<h1 align="center">Sistema de Gestión Escolar</h1>

<p align="center"><strong>Préstamos, computadoras, depósito y peticiones de una escuela técnica, en un solo lugar.</strong></p>

<p align="center">
  <a href="https://github.com/Mate-Logic/SGE/actions/workflows/build.yml"><img src="https://github.com/Mate-Logic/SGE/actions/workflows/build.yml/badge.svg" alt="Compilación" /></a>
  <img src="https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white" alt=".NET 10" />
  <img src="https://img.shields.io/badge/Blazor-Server-512BD4?logo=blazor&logoColor=white" alt="Blazor Server" />
  <img src="https://img.shields.io/badge/MySQL-EF_Core_10-4479A1?logo=mysql&logoColor=white" alt="MySQL" />
  <img src="https://img.shields.io/badge/Ant_Design_Blazor-1.6-1677FF?logo=antdesign&logoColor=white" alt="Ant Design Blazor" />
  <a href="LICENSE"><img src="https://img.shields.io/badge/licencia-MIT-green" alt="Licencia MIT" /></a>
</p>

<p align="center">
  <a href="README.md">Español</a> · <a href="README-en.md">English</a>
</p>

---

## 🏫 ¿Qué es?

**SGE** es un sistema web para modernizar la gestión diaria de las escuelas de educación secundaria
técnica: el préstamo de netbooks y objetos del pañol, el inventario de computadoras, el depósito de
cada orientación, los pedidos de reparación o instalación de programas y la administración de
usuarios, salones e inscripciones.

No pertenece a ninguna escuela en particular: **cualquier escuela técnica lo puede usar sin tocar el
código**. El nombre, el logo y los datos de contacto se cargan en la configuración, y cada escuela
activa las funciones que quiere usar desde el propio sistema.

> 🔐 **Sin servicios externos para iniciar sesión:** los usuarios, las contraseñas (cifradas) y los
> roles viven en la propia base de datos. La escuela no necesita tener correo institucional.

## 👥 Roles

| Rol | Qué hace |
| --- | --- |
| 🛠️ **Administrador** | Crea y gestiona las cuentas, las orientaciones y la configuración del sistema. Se puede sumar a cualquier otro rol. |
| 🧭 **Equipo Directivo** | Gestiona los salones y espacios de la escuela y las inscripciones. |
| 🔧 **EMATP** | Cumple la función de pañol: maneja el depósito de su orientación (o todos, si no tiene una), entrega y recibe los préstamos y atiende las peticiones. Si es **responsable de computadoras**, además gestiona los equipos, las netbooks y las cuentas escolares. |
| 👩‍🏫 **Profesor** | Reserva netbooks y objetos para sus clases, y pide reparaciones o instalaciones de programas. |
| 📋 **Preceptor** | Busca a cualquier estudiante de la escuela (por DNI, nombre, apellido, año o división) y ve sus datos y responsables. En las divisiones de las que es **titular**, o **suplente** mientras dura la suplencia, carga los responsables de cada estudiante. |
| 🗂️ **Secretaría** | Accede a las funciones generales del sistema. |
| 🎓 **Estudiante** | Tiene cuenta propia; se guardan su **turno**, su **año** y, desde el año configurado, su **orientación**. |
| 👪 **Responsable** | Tiene cuenta propia. Con cada estudiante a cargo tiene un **nivel** (tutor legal, familiar o autorizado a retirar) y un **vínculo** (madre, padre, abuelo/a, etc.). |

Un usuario puede tener un rol de la escuela y, además, ser administrador.

## ✨ ¿Qué hace?

### 💻 Préstamos

- Reserva de **netbooks** y **objetos del depósito** por día y horario, con control de disponibilidad:
  no se puede reservar algo que ya está comprometido en ese horario.
- El EMATP entrega las reservas, presta en el momento sin reserva, **cambia** una netbook u objeto
  durante el préstamo (con su motivo) y registra las **devoluciones**, parciales o completas.
- Cada préstamo guarda su **historial**: reservado, entregado, cambios, devoluciones, cancelado o no
  retirado. También se puede ver por qué préstamos pasó cada netbook.

### 🖥️ Computadoras y peticiones

- Inventario de computadoras de escritorio y netbooks, con su estado y sus características.
- Cada equipo tiene un **código QR** que abre su ficha pública.
- Los profesores piden la **instalación de un programa** o **reportan una falla**, y siguen el estado
  de sus pedidos desde «Mis peticiones».
- Las peticiones terminadas se **archivan solas** a las dos semanas.

### 📦 Depósito

- Cada orientación tiene su propio depósito, con categorías, imágenes y stock.
- Los ítems sin orientación son de uso general y aparecen en todos los depósitos.
- Quien pide un préstamo puede elegir ítems de cualquier depósito.

### 🧭 Gestión de la escuela

- Salones y espacios de la escuela.
- Inscripciones, con fecha de inicio y de cierre.
- Orientaciones propias de cada escuela (Informática, Electromecánica, Electrónica, Química, etc.).
- **Correo educativo** opcional: si la escuela lo activa, los usuarios lo solicitan desde el sistema o
  escaneando un QR.

### 🎨 Interfaz

- Pantallas pensadas para entrar completas en la ventana, sin scroll de página.
- **Modo claro** por defecto y **modo oscuro** opcional, que cada usuario elige desde el menú lateral.

## 🚀 Primer inicio

1. Al abrir el sistema por primera vez, si no hay ningún usuario, aparece la pantalla **`/setup`** para
   crear el primer administrador. Después esa pantalla deja de estar disponible.
2. El administrador crea el resto de las cuentas en **Administración → Usuarios**: **DNI** (solo
   números), nombre, apellido, correo opcional y rol.
3. Cada persona inicia sesión con su **DNI como usuario y como contraseña**. La primera vez el sistema
   la obliga a elegir una contraseña nueva, que no puede ser ni contener el DNI. «Restablecer
   contraseña» la vuelve a dejar igual al DNI.

> 🔒 Las contraseñas deben tener al menos 8 caracteres, con un número y una letra minúscula. Tras 5
> intentos fallidos, la cuenta se bloquea 10 minutos.

## ⚙️ Configuración de la escuela

Todos los datos de la escuela se editan desde el sistema, en **Administración → Configuración**:
nombre, sigla, descripción, contacto, redes sociales, años de la secundaria, año de inicio de la
orientación y logo. Se guardan en la base de datos y no hace falta tocar archivos ni reiniciar.

La sección `School` de `SGE/appsettings.json` (o *user secrets* o variables de entorno, por ejemplo
`School__Name`) solo da los **valores iniciales**: se usan hasta que el administrador guarda los datos
desde Configuración, y vuelven a usarse si elige «Restablecer valores iniciales».

```json
"School": {
  "Name": "Escuela de Educación Secundaria Técnica Nº X",
  "ShortName": "EEST Nº X",
  "Description": "Texto breve para el pie de página",
  "Location": "Ciudad, Provincia",
  "Phone": "",
  "Email": "",
  "FacebookUrl": "",
  "InstagramUrl": "",
  "SchoolYears": 7,
  "OrientationStartYear": 4,
  "LogoUrl": "Images/System_Logo.webp"
}
```

| Campo | Qué es |
| --- | --- |
| `Name` / `ShortName` | Nombre completo y abreviado de la escuela. |
| `Description`, `Location`, `Phone`, `Email` | Datos del pie de página. Los vacíos no se muestran. |
| `FacebookUrl`, `InstagramUrl` | Redes sociales de la escuela (opcionales). |
| `SchoolYears` | Cantidad de años de la secundaria técnica (por ejemplo, 6 o 7). |
| `OrientationStartYear` | Año desde el que los estudiantes tienen orientación (antes es ciclo básico). |
| `LogoUrl` | Logo predeterminado (ruta dentro de `SGE/wwwroot/`). Desde Configuración se puede usar uno por URL HTTPS. |

Las **orientaciones** se cargan en **Administración → Orientaciones**: se pueden renombrar y
desactivar, y solo se pueden eliminar si ningún salón ni estudiante las usa. Las funciones opcionales,
como la solicitud de correo educativo, también se activan en **Administración → Configuración**.

## 🧩 Tecnologías

- [ASP.NET Core 10](https://learn.microsoft.com/aspnet/core) + [Blazor Server](https://learn.microsoft.com/aspnet/core/blazor) — la aplicación y la interfaz.
- [Ant Design Blazor](https://antblazor.com) — los componentes de la interfaz.
- [Entity Framework Core 10](https://learn.microsoft.com/ef/core) + [MySQL](https://www.mysql.com) — la base de datos.
- [ASP.NET Core Identity](https://learn.microsoft.com/aspnet/core/security/authentication/identity) — usuarios, contraseñas y roles.
- [Mapster](https://github.com/MapsterMapper/Mapster) — los mapeos entre entidades, DTOs y ViewModels.
- [QRCoder](https://github.com/codebude/QRCoder) — los códigos QR.

## 🛠️ Desarrollo local

Requisitos: el [SDK de .NET 10](https://dotnet.microsoft.com/download) y un servidor
[MySQL](https://www.mysql.com).

```bash
dotnet user-secrets set "ConnectionString" "Server=localhost;Database=sge;User=root;Password=..." --project SGE
dotnet run --project SGE      # http://localhost:5108
```

Al iniciar, el sistema **aplica solo las migraciones** pendientes y crea los roles que falten: no hace
falta correr nada a mano. Después, entrá a `/setup` para crear el primer administrador.

| Comando | Para qué sirve |
| --- | --- |
| `dotnet build SGE.sln -c Release` | Compila la solución (tiene que terminar con 0 errores y 0 advertencias). |
| `dotnet run --project SGE` | Levanta el sistema en modo desarrollo. |
| `dotnet ef migrations add <Nombre> --project SGE` | Crea una migración nueva después de cambiar las entidades. |

> ⚠️ Nunca subas la cadena de conexión ni contraseñas al repositorio: usá *user secrets* o variables de
> entorno.

## 🗂️ Estructura del proyecto

```
.
├─ .github/
│  ├─ workflows/            # Check «Compilar» en cada pull request
│  └─ dependabot.yml        # Actualizaciones de paquetes y acciones
├─ SGE/
│  ├─ Components/
│  │  ├─ Account/           # Login, primer inicio y cambio de contraseña
│  │  ├─ Layout/            # Layout de gestión, SgePage y acciones de fila
│  │  └─ Pages/             # Pantallas de gestión, modales y vista pública del QR
│  ├─ Controllers/          # Autenticación e imágenes
│  ├─ Data/
│  │  ├─ Models/            # Entidades (EF Core)
│  │  ├─ DTOs/              # Lo que reciben y devuelven los servicios
│  │  ├─ ViewModels/        # Lo que muestran y editan las pantallas
│  │  ├─ Mapping/           # Reglas de Mapster, una clase por entidad
│  │  └─ Migrations/        # Migraciones de la base
│  ├─ Services/             # Lógica: préstamos, computadoras, depósito, usuarios...
│  ├─ Shared/               # Configuración de la escuela, roles y tema
│  ├─ wwwroot/              # Estilos (paleta y modo oscuro), imágenes y scripts
│  └─ Program.cs
├─ AGENTS.md                # Reglas del proyecto (también para agentes de IA)
├─ LICENSE                  # Licencia MIT
└─ SGE.sln
```

## 🤝 ¿Cómo colaborar?

1. Leé [`AGENTS.md`](AGENTS.md): ahí están las reglas del proyecto (capas de datos, interfaz, consultas
   y ramas).
2. Trabajá en una **rama nueva** creada desde `main`; nunca se hacen commits directos en `main`.
3. Escribí los commits con **Conventional Commits en español** (`feat(prestamos): ...`,
   `fix(layout): ...`).
4. Compilá con `dotnet build SGE.sln -c Release`: **0 errores y 0 advertencias**.
5. Abrí una pull request hacia `main`: el check **Compilar** tiene que pasar para poder fusionarla. 🎉

## 🌱 Origen del proyecto

SGE es la continuación del proyecto que [Bernardo Gonzalez Erramuspe](https://github.com/Bernard2806) e
[Ignacio Gómez](https://github.com/IgnGom06) desarrollaron en la escuela secundaria. Esta versión lo
amplía para que pueda usarlo cualquier escuela técnica.

### 🙏 Agradecimientos

- Al profesor [José Luis Orihuela Conde](https://github.com/OrihuelaConde), por acompañar y guiar el
  desarrollo del proyecto original en la secundaria.
- A mi compañero [Ignacio Gómez](https://github.com/IgnGom06), coautor del proyecto original.

## 👨‍💻 Equipo

<a href="https://github.com/Mate-Logic/SGE/graphs/contributors">
  <img src="https://contrib.rocks/image?repo=Mate-Logic/SGE" alt="Colaboradores" />
</a>

## 📄 Licencia

Distribuido bajo la [licencia MIT](LICENSE): se puede usar, copiar, modificar y distribuir libremente,
siempre que se conserve el aviso de copyright.

---

<p align="center">Hecho con ❤️ para las escuelas técnicas.</p>
