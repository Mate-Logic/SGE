<p align="center">
  <img src="./SGE/wwwroot/Images/System_Logo.webp" alt="School Management System" width="120" />
</p>

<h1 align="center">School Management System</h1>

<p align="center"><strong>Loans, computers, storeroom and requests of a technical school, all in one place.</strong></p>

<p align="center">
  <a href="https://github.com/Mate-Logic/SGE/actions/workflows/build.yml"><img src="https://github.com/Mate-Logic/SGE/actions/workflows/build.yml/badge.svg" alt="Build" /></a>
  <img src="https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white" alt=".NET 10" />
  <img src="https://img.shields.io/badge/Blazor-Server-512BD4?logo=blazor&logoColor=white" alt="Blazor Server" />
  <img src="https://img.shields.io/badge/MySQL-EF_Core_10-4479A1?logo=mysql&logoColor=white" alt="MySQL" />
  <img src="https://img.shields.io/badge/Ant_Design_Blazor-1.6-1677FF?logo=antdesign&logoColor=white" alt="Ant Design Blazor" />
  <a href="LICENSE"><img src="https://img.shields.io/badge/license-MIT-green" alt="MIT License" /></a>
</p>

<p align="center">
  <a href="README.md">Español</a> · <a href="README-en.md">English</a>
</p>

---

## 🏫 What is it?

**SGE** (*Sistema de Gestión Escolar*) is a web system that modernizes the day-to-day management of
technical secondary schools: lending netbooks and storeroom items, the computer inventory, the depot of
each orientation, repair and software installation requests, and the management of users, classrooms
and enrollment.

It doesn't belong to any particular school: **any technical school can use it without touching the
code**. The school's name, logo and contact details are set in the configuration, and each school turns
on the features it wants from within the system.

> 🔐 **No external services to sign in:** users, passwords (hashed) and roles live in the system's own
> database. The school doesn't need institutional e-mail accounts.

## 👥 Roles

The interface is in Spanish, so role and menu names are shown as they appear in the app.

| Role | What it does |
| --- | --- |
| 🛠️ **Administrador** (administrator) | Creates and manages accounts, orientations and system settings. Can be combined with any other role. |
| 🧭 **Equipo Directivo** (school management) | Manages the school's classrooms and spaces, and enrollment. |
| 🔧 **EMATP** (workshop staff) | Runs the storeroom (*pañol*): manages the depot of their orientation (or all of them, if they have none), hands out and receives loans, and handles requests. If they are **in charge of computers**, they also manage computers, netbooks and school accounts. |
| 👩‍🏫 **Profesor** (teacher) | Books netbooks and items for their classes, and requests repairs or software installations. |
| 📋 **Preceptor** (supervisor) | Searches any student in the school (by ID number, name, surname, year or division) and sees their details and responsible adults. In the divisions where they are the **titular** preceptor, or the **substitute** while the substitution lasts, they register each student's responsible adults. |
| 🗂️ **Secretaría** (office staff) | Accesses the general features of the system. |
| 🎓 **Estudiante** (student) | Has their own account, with a **shift**, a **school year** and, from the configured year on, an **orientation**. |
| 👪 **Responsable** (responsible adult) | Has their own account. For each student in their care they have a **level** (legal guardian, family member or authorized to pick up) and a **relationship** (mother, father, grandparent, etc.). |

A user can have one school role and also be an administrator.

## ✨ What does it do?

### 💻 Loans

- Booking of **netbooks** and **depot items** by day and time slot, with availability checks: nothing
  already committed in that slot can be booked again.
- The EMATP hands out bookings, lends on the spot without a booking, **swaps** a netbook or item during
  the loan (with a reason) and records **returns**, partial or complete.
- Every loan keeps its **history**: booked, handed out, swaps, returns, cancelled or not picked up. You
  can also see which loans each netbook has gone through.

### 🖥️ Computers and requests

- Inventory of desktop computers and netbooks, with their status and specifications.
- Each computer has a **QR code** that opens its public page.
- Teachers request a **software installation** or **report a failure**, and track their requests from
  «Mis peticiones» (my requests).
- Completed requests are **archived automatically** after two weeks.

### 📦 Depot

- Each orientation has its own depot, with categories, images and stock.
- Items without an orientation are for general use and appear in every depot.
- Borrowers can pick items from any depot.

### 🧭 School management

- The school's classrooms and spaces.
- Enrollment, with an opening and a closing date.
- Each school's own orientations (Computing, Electromechanics, Electronics, Chemistry, etc.).
- Optional **educational e-mail**: if the school turns it on, users request it from the system or by
  scanning a QR code.

### 🎨 Interface

- Screens are designed to fit entirely in the window, with no page scrolling.
- **Light mode** by default and an optional **dark mode**, which each user picks from the side menu.

## 🚀 First run

1. The first time the system is opened, if there are no users, the **`/setup`** page lets you create the
   first administrator. After that, the page is disabled.
2. The administrator creates the remaining accounts in **Administración → Usuarios**: **DNI** (national
   ID number, digits only), first name, last name, optional e-mail and role.
3. Everyone signs in with their **DNI as both user name and password**. On first sign-in the system
   forces them to choose a new password, which cannot be or contain the DNI. «Restablecer contraseña»
   (reset password) sets it back to the DNI.

> 🔒 Passwords must be at least 8 characters long and include a digit and a lowercase letter. After 5
> failed attempts, the account is locked for 10 minutes.

## ⚙️ School configuration

All of the school's details are edited from the system, in **Administración → Configuración**:
name, short name, description, contact details, social networks, years of secondary school, the year
orientations start and the logo. They are stored in the database, with no files to edit or restarts.

The `School` section of `SGE/appsettings.json` (or user secrets or environment variables, e.g.
`School__Name`) only provides the **initial values**: they are used until the administrator saves the
details in Configuración, and again if they choose «Restablecer valores iniciales».

```json
"School": {
  "Name": "Technical Secondary School No. X",
  "ShortName": "School No. X",
  "Description": "Short text for the footer",
  "Location": "City, Province",
  "Phone": "",
  "Email": "",
  "FacebookUrl": "",
  "InstagramUrl": "",
  "SchoolYears": 7,
  "OrientationStartYear": 4,
  "LogoUrl": "Images/System_Logo.webp"
}
```

| Field | What it is |
| --- | --- |
| `Name` / `ShortName` | Full and short name of the school. |
| `Description`, `Location`, `Phone`, `Email` | Footer details. Empty fields are hidden. |
| `FacebookUrl`, `InstagramUrl` | The school's social networks (optional). |
| `SchoolYears` | Number of years of technical secondary school (for example, 6 or 7). |
| `OrientationStartYear` | Year from which students have an orientation (earlier years are the basic cycle). |
| `LogoUrl` | Default logo (a path inside `SGE/wwwroot/`). Configuración can switch it to an HTTPS URL. |

**Orientations** are added in **Administración → Orientaciones**: they can be renamed and deactivated,
and can only be deleted if no classroom or student uses them. Optional features, such as the
educational e-mail request, are turned on in **Administración → Configuración**.

## 🧩 Technologies

- [ASP.NET Core 10](https://learn.microsoft.com/aspnet/core) + [Blazor Server](https://learn.microsoft.com/aspnet/core/blazor) — the application and the interface.
- [Ant Design Blazor](https://antblazor.com) — the interface components.
- [Entity Framework Core 10](https://learn.microsoft.com/ef/core) + [MySQL](https://www.mysql.com) — the database.
- [ASP.NET Core Identity](https://learn.microsoft.com/aspnet/core/security/authentication/identity) — users, passwords and roles.
- [Mapster](https://github.com/MapsterMapper/Mapster) — mapping between entities, DTOs and ViewModels.
- [QRCoder](https://github.com/codebude/QRCoder) — the QR codes.

## 🛠️ Local development

Requirements: the [.NET 10 SDK](https://dotnet.microsoft.com/download) and a
[MySQL](https://www.mysql.com) server.

```bash
dotnet user-secrets set "ConnectionString" "Server=localhost;Database=sge;User=root;Password=..." --project SGE
dotnet run --project SGE      # http://localhost:5108
```

On startup, the system **applies pending migrations automatically** and creates any missing roles:
nothing has to be run by hand. Then open `/setup` to create the first administrator.

| Command | What it does |
| --- | --- |
| `dotnet build SGE.sln -c Release` | Builds the solution (must finish with 0 errors and 0 warnings). |
| `dotnet run --project SGE` | Runs the system in development mode. |
| `dotnet ef migrations add <Name> --project SGE` | Creates a new migration after changing the entities. |

> ⚠️ Never commit the connection string or passwords to the repository: use user secrets or environment
> variables.

## 🗂️ Project structure

```
.
├─ .github/
│  ├─ workflows/            # «Compilar» (build) check on every pull request
│  └─ dependabot.yml        # Package and action updates
├─ SGE/
│  ├─ Components/
│  │  ├─ Account/           # Sign-in, first run and password change
│  │  ├─ Layout/            # Management layout, SgePage and row actions
│  │  └─ Pages/             # Management screens, modals and public QR page
│  ├─ Controllers/          # Authentication and images
│  ├─ Data/
│  │  ├─ Models/            # Entities (EF Core)
│  │  ├─ DTOs/              # What services receive and return
│  │  ├─ ViewModels/        # What screens show and edit
│  │  ├─ Mapping/           # Mapster rules, one class per entity
│  │  └─ Migrations/        # Database migrations
│  ├─ Services/             # Logic: loans, computers, depot, users...
│  ├─ Shared/               # School configuration, roles and theme
│  ├─ wwwroot/              # Styles (palette and dark mode), images and scripts
│  └─ Program.cs
├─ AGENTS.md                # Project rules (also for AI agents), in Spanish
├─ LICENSE                  # MIT License
└─ SGE.sln
```

## 🤝 How to contribute

1. Read [`AGENTS.md`](AGENTS.md) (in Spanish): it holds the project rules (data layers, interface,
   queries and branches).
2. Work on a **new branch** created from `main`; nothing is ever committed directly to `main`.
3. Write commits following **Conventional Commits in Spanish** (`feat(prestamos): ...`,
   `fix(layout): ...`).
4. Build with `dotnet build SGE.sln -c Release`: **0 errors and 0 warnings**.
5. Open a pull request to `main`: the **Compilar** check must pass before it can be merged. 🎉

## 🌱 Project origin

SGE is the continuation of the project that [Bernardo Gonzalez Erramuspe](https://github.com/Bernard2806)
and [Ignacio Gómez](https://github.com/IgnGom06) developed in secondary school. This version extends it
so that any technical school can use it.

### 🙏 Acknowledgements

- To professor [José Luis Orihuela Conde](https://github.com/OrihuelaConde), for supporting and guiding
  the development of the original project in secondary school.
- To my classmate [Ignacio Gómez](https://github.com/IgnGom06), co-author of the original project.

## 👨‍💻 Team

<a href="https://github.com/Mate-Logic/SGE/graphs/contributors">
  <img src="https://contrib.rocks/image?repo=Mate-Logic/SGE" alt="Contributors" />
</a>

## 📄 License

Distributed under the [MIT License](LICENSE): it can be freely used, copied, modified and distributed,
as long as the copyright notice is kept.

---

<p align="center">Made with ❤️ for technical schools.</p>
