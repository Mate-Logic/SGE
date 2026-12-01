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
  "LogoUrl": "Images/System_Logo.webp"
}
```

Empty fields are hidden. To use the school's own logo, copy it to `SGE/wwwroot/Images/` and change `LogoUrl`.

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

***Code Editors and Database Visualization Tools***
- ![Visual Studio](https://img.shields.io/badge/Visual_Studio-5C2D91?style=for-the-badge&logo=visual%20studio&logoColor=white)
- ![DBeaver](https://img.shields.io/badge/DBeaver-1f425f?style=for-the-badge&logo=dbeaver&logoColor=white)

---
