# AutoCare AD02

## Sistema web de gestión de mantenimientos vehiculares

AutoCare AD02 es una aplicación web desarrollada como proyecto académico para gestionar vehículos y sus respectivos mantenimientos.

### Tecnologías utilizadas

- C#
- ASP.NET Core MVC
- SQL Server
- ADO.NET
- HTML5
- CSS3
- JavaScript
- Bootstrap

### Arquitectura del proyecto

El sistema utiliza una arquitectura organizada en capas:

- **Models:** contiene los modelos de datos.
- **Data:** administra la conexión con la base de datos.
- **Repositories:** realiza las operaciones de acceso a datos.
- **Services:** contiene la lógica de negocio.
- **Controllers:** gestiona las solicitudes de la aplicación.
- **Views:** contiene las interfaces de usuario.
- **wwwroot:** almacena los archivos CSS, JavaScript y recursos estáticos.

### Funcionalidades

- Gestión de vehículos.
- Registro de mantenimientos.
- Consulta de mantenimientos.
- Edición de registros.
- Eliminación de registros.
- Validación de datos.
- Almacenamiento mediante SQL Server.

### Requisitos para ejecutar el proyecto

- Visual Studio.
- SDK de .NET compatible con el proyecto.
- SQL Server o SQL Server LocalDB.
- Base de datos AutoCare_AD02 configurada.

### Ejecución

1. Clonar o descargar este repositorio.
2. Abrir `AutoCare_AD02.csproj` en Visual Studio.
3. Configurar la cadena de conexión en `appsettings.json`.
4. Crear y configurar la base de datos.
5. Ejecutar el proyecto desde Visual Studio.

### Proyecto académico

**Nombre:** AutoCare AD02  
**Tipo:** Aplicación web MVC  
**Repositorio:** GitHub
