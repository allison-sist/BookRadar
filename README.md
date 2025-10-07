# 📚 BookRadar – Prueba Técnica Fullstack (.NET 8 / C#)

Aplicación ASP.NET Core MVC que permite **buscar libros por autor** usando la API pública de **Open Library** y guardar el historial en **SQL Server**.

---

## 🚀 Tecnologías

- .NET 8 / C# 12
- ASP.NET Core MVC (Razor Views fuertemente tipadas)
- Entity Framework Core
- SQL Server 2019+
- Bootstrap 5
- API REST: Open Library (`/search.json`)

---

## 🧠 Funcionalidades

- Buscar por **autor** contra la API pública de Open Library.
- Mostrar **Título**, **Año de publicación** y **Editorial (si existe)**.
- Guardar cada búsqueda en SQL Server.
- Ver **Historial** de búsquedas recientes (últimos 10 minutos).
- Evitar guardar el **mismo Autor/Título** si se consultó en **menos de 1 minuto**.
- Pantalla de historial **vacía** con instrucciones si no hay datos recientes.
- Maquetado con **Bootstrap** y validaciones **Razor + unobtrusive JS**.

---

## 🗂 Estructura

BookRadar/
├── Controllers/
│ └── HomeController.cs
├── Data/
│ └── AppDbContext.cs
├── Models/
│ ├── BookResult.cs
│ ├── ErrorViewModel.cs
│ ├── HistorialBusqueda.cs
│ └── OpenLibraryResponse.cs
├── Models/ViewModels/
│ └── SearchViewModel.cs
├── Views/
│ ├── Home/
│ │ ├── Index.cshtml
│ │ ├── Historial.cshtml
│ │ ├── HistorialVacio.cshtml
│ │ └── Privacy.cshtml
│ ├── Shared/
│ │ └── _ValidationScriptsPartial.cshtml
│ ├── _ViewImports.cshtml
│ └── _ViewStart.cshtml
├── Scripts/
│ ├── scripts1.sql # login, DB, usuario
│ ├── scripts2.sql # tabla + índices
│ └── scripts3.sql # stored procedure (opcional)
├── appsettings.json
└── Program.cs


---

## ⚙️ Requisitos

- .NET SDK 8
- SQL Server (local o remoto)
- SSMS (SQL Server Management Studio) o Azure Data Studio

---

## 🔌 Configuración de conexión

Editar `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "Default": "Server=localhost;Database=BookRadarDB;User Id=app_user;Password=TuPasswordFuerte123;TrustServerCertificate=True;"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}

Nota: El usuario app_user fue creado solo con fines de evaluación local.
No se usa autenticación de Windows para evitar dependencias del usuario.
El evaluador podrá usar estos scripts y credenciales sin problema en su entorno.
