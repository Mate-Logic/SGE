<img align="right" width="100" height="100" src="https://i.imgur.com/3Rpkk1F.jpeg">

### School Management System (SGE) 🏫
###### Adaptable to technical secondary schools

---

[![es](https://img.shields.io/badge/lang-es-red)](README.md)
[![en](https://img.shields.io/badge/lang-en-red.svg)](README-en.md)

---

> ***This project aims to modernize and automate school management in technical schools. It offers a comprehensive system for managing school information, including the management of tools, computers, and other resources. Additionally, it allows teachers to report issues with computers and request program installations. The solution facilitates better organization and efficiency in school management, thereby improving the educational environment.***

---

### Project origin

SGE is the continuation of the project that [Bernardo Gonzalez Erramuspe](https://github.com/Bernard2806) and [Ignacio Gómez](https://github.com/IgnGom06) developed in secondary school. This version extends it so that any technical school can use it.

It is distributed under the [MIT license](LICENSE).

---

### Acknowledgements

- To professor [José Luis Orihuela Conde](https://github.com/OrihuelaConde), for supporting and guiding the development of the original project in secondary school.
- To my classmate [Ignacio Gómez](https://github.com/IgnGom06), co-author of the original project.

---

### Users and first run

SGE does not rely on external services to sign in: users, passwords (stored hashed) and roles live in the application's own database, using [ASP.NET Core Identity](https://learn.microsoft.com/aspnet/core/security/authentication/identity). Schools don't need institutional e-mail accounts.

1. The first time the system is opened, if there are no users, the **`/setup`** page lets you create the first administrator. After that, the page is disabled.
2. The administrator creates the remaining accounts in **Administración → Usuarios**: **DNI** (national ID number, digits only), first name, last name, optional e-mail and role.
3. Everyone signs in with their **DNI as both user name and password**. On first sign-in the system forces them to choose a new password, which cannot be or contain the DNI. "Restablecer contraseña" sets it back to the DNI.

Roles: **Administrador** (manages users), **Equipo Directivo**, **EMATP**, **Profesor**, **Preceptor**, **Secretaría**, **Estudiante** (student) and **Tutor** (parent or guardian). A user can have one school role and also be an administrator. Students also have a **shift**, a **school year** and, from the configured year on, an **orientation**.

The **EMATP** role also covers the storeroom (*pañol*). Each orientation has its own depot: an EMATP assigned to an orientation (for example, Electromecánica) manages that depot and its loans; without an orientation, they manage every depot. Items without an orientation are for general use and appear in every depot. Borrowers can pick items from any depot. If **Responsable de computadoras** (in charge of computers) is checked on their profile, they also manage computers, requests, school accounts and netbook loans.

Chosen passwords must be at least 8 characters long and include a digit and a lowercase letter. After 5 failed attempts the account is locked for 10 minutes.

---

### School configuration

The system is not tied to any particular school: its name, logo and contact details are set in the `School` section of `SGE/appsettings.json` (or through user secrets / environment variables, e.g. `School__Name`).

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

Empty fields are hidden. To use the school's own logo, copy it to `SGE/wwwroot/Images/` and change `LogoUrl`.

`SchoolYears` is the number of years of technical secondary school (for example 6 or 7) and `OrientationStartYear` is the year from which students have an orientation (earlier years are the basic cycle, without orientation).

**Orientations:** each school adds its own (Computing, Electromechanics, Electronics, Chemistry, etc.) in **Administración → Orientaciones**. They can be renamed and deactivated; they can only be deleted if no classroom or student uses them.

---

### Project Status
![Issue Open](https://img.shields.io/github/issues/Mate-Logic/SGE.svg)

---

### Project Team

<a href="https://github.com/Mate-Logic/SGE/graphs/contributors">
  <img src="https://contrib.rocks/image?repo=Mate-Logic/SGE" />
</a>

---

***Technologies Used:*** 
- ![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-%23006B75.svg?style=for-the-badge&logo=aspnetcore&logoColor=white)
- ![MySQL](https://img.shields.io/badge/mysql-4479A1.svg?style=for-the-badge&logo=mysql&logoColor=white)

***Frameworks Used:***
- ![Blazor](https://img.shields.io/badge/blazor-%235C2D91.svg?style=for-the-badge&logo=blazor&logoColor=white) (Web Server)
- ![Entity Framework](https://img.shields.io/badge/Entity%20Framework-%23076D57.svg?style=for-the-badge&logo=entity-framework&logoColor=white)
- ![Ant-Design](https://img.shields.io/badge/-AntDesign-%230170FE?style=for-the-badge&logo=ant-design&logoColor=white)
- ![Mapster](https://img.shields.io/badge/Mapster-%23512BD4.svg?style=for-the-badge&logo=dotnet&logoColor=white) (entity to view model mapping)

***Code Editors and Database Visualization Tools***
- ![Visual Studio](https://img.shields.io/badge/Visual_Studio-5C2D91?style=for-the-badge&logo=visual%20studio&logoColor=white)
- ![DBeaver](https://img.shields.io/badge/DBeaver-1f425f?style=for-the-badge&logo=dbeaver&logoColor=white)

---
