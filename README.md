<img align="right" width="100" height="100" src="https://i.imgur.com/3Rpkk1F.jpeg">

### Sistema de Gestión Escolar (SGE) 🏫
###### Sistema adaptable a escuelas de educación secundaria técnica

---

[![es](https://img.shields.io/badge/lang-es-red)](README.md)
[![en](https://img.shields.io/badge/lang-en-red.svg)](README-en.md)

---

> ***Este proyecto está orientado a modernizar y automatizar la gestión escolar en escuelas técnicas. Ofrece un sistema integral para la administración de la información de la escuela, incluyendo la gestión de herramientas, computadoras y otros recursos. Además, permite a los profesores informar sobre problemas con computadoras y solicitar la instalación de programas. La solución facilita una mejor organización y eficiencia en la gestión escolar, mejorando así el entorno educativo.***

---

### Origen del proyecto

SGE es la continuación del proyecto que [Bernardo Gonzalez Erramuspe](https://github.com/Bernard2806) e [Ignacio Gómez](https://github.com/IgnGom06) desarrollaron en la escuela secundaria. Esta versión lo amplía para que pueda usarlo cualquier escuela técnica.

Se distribuye bajo la [licencia MIT](LICENSE).

---

### Agradecimientos

- Al profesor [José Luis Orihuela Conde](https://github.com/OrihuelaConde), por acompañar y guiar el desarrollo del proyecto original en la secundaria.
- A mi compañero [Ignacio Gómez](https://github.com/IgnGom06), coautor del proyecto original.

---

### Usuarios y primer inicio

SGE no depende de servicios externos para iniciar sesión: los usuarios, las contraseñas (guardadas cifradas) y los roles están en la propia base de datos, con [ASP.NET Core Identity](https://learn.microsoft.com/aspnet/core/security/authentication/identity). No hace falta que la escuela tenga correo institucional.

1. La primera vez que se abre el sistema, si no hay ningún usuario, aparece la pantalla **`/setup`** para crear el primer administrador. Después esa pantalla deja de estar disponible.
2. El administrador crea el resto de las cuentas en **Administración → Usuarios**: **DNI** (solo números), nombre, apellido, correo opcional y rol.
3. Cada persona inicia sesión con su **DNI como usuario y como contraseña**. La primera vez el sistema la obliga a elegir una contraseña nueva, que no puede ser ni contener el DNI. «Restablecer contraseña» la vuelve a dejar igual al DNI.

Roles: **Administrador** (gestiona usuarios), **Equipo Directivo**, **EMATP**, **Profesor**, **Preceptor**, **Secretaría**, **Estudiante** y **Tutor**. Un usuario puede tener un rol de la escuela y, además, ser administrador. Para los estudiantes se cargan además el **turno**, el **año** y, desde el año configurado, la **orientación**.

El **EMATP** también cumple la función de pañol. Cada orientación tiene su propio depósito: el EMATP con una orientación asignada (por ejemplo, Electromecánica) maneja el depósito de esa orientación y sus préstamos. Si no tiene orientación, maneja todos los depósitos. Los ítems sin orientación son de uso general y aparecen en todos los depósitos. Quien pide un préstamo puede elegir ítems de cualquier depósito. Si en la ficha del EMATP se marca **Responsable de computadoras**, además gestiona los ordenadores, las peticiones, las cuentas escolares y los préstamos de netbooks.

Las contraseñas elegidas deben tener al menos 8 caracteres, con un número y una letra minúscula. Tras 5 intentos fallidos la cuenta se bloquea 10 minutos.

---

### Configuración de la escuela

El sistema no está atado a ninguna escuela: el nombre, el logo y los datos de contacto se configuran en la sección `School` de `SGE/appsettings.json` (o con *user secrets* / variables de entorno, por ejemplo `School__Name`).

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

Los campos vacíos no se muestran. Para usar el logo propio de la escuela, copiarlo a `SGE/wwwroot/Images/` y cambiar `LogoUrl`.

`SchoolYears` es la cantidad de años de la secundaria técnica (por ejemplo 6 o 7) y `OrientationStartYear`, el año desde el que los estudiantes tienen orientación (antes es ciclo básico, sin orientación).

**Orientaciones:** cada escuela carga las suyas (Informática, Electromecánica, Electrónica, Química, etc.) en **Administración → Orientaciones**. Se pueden renombrar y desactivar; solo se pueden eliminar si ningún salón ni estudiante las usa.

---

### Estado del Proyecto

![Issue Open](https://img.shields.io/github/issues/Mate-Logic/SGE.svg)

---

### Equipo del Proyecto

<a href="https://github.com/Mate-Logic/SGE/graphs/contributors">
  <img src="https://contrib.rocks/image?repo=Mate-Logic/SGE" />
</a>

---

***Tecnologias Usadas:*** 
- ![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-%23006B75.svg?style=for-the-badge&logo=aspnetcore&logoColor=white)
- ![MySQL](https://img.shields.io/badge/mysql-4479A1.svg?style=for-the-badge&logo=mysql&logoColor=white)

***Framework utilizados:***
- ![Blazor](https://img.shields.io/badge/blazor-%235C2D91.svg?style=for-the-badge&logo=blazor&logoColor=white) (Web Server)
- ![Entity Framework](https://img.shields.io/badge/Entity%20Framework-%23076D57.svg?style=for-the-badge&logo=entity-framework&logoColor=white)
- ![Ant-Design](https://img.shields.io/badge/-AntDesign-%230170FE?style=for-the-badge&logo=ant-design&logoColor=white)
- ![Mapster](https://img.shields.io/badge/Mapster-%23512BD4.svg?style=for-the-badge&logo=dotnet&logoColor=white) (mapeo de entidades a view models)

***Editores de Codigo y Visualizacion de Base de datos***
- ![Visual Studio](https://img.shields.io/badge/Visual_Studio-5C2D91?style=for-the-badge&logo=visual%20studio&logoColor=white)
- ![DBeaver](https://img.shields.io/badge/DBeaver-1f425f?style=for-the-badge&logo=dbeaver&logoColor=white)

---
