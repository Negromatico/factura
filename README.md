# 📊 Sistema de Facturación - .NET 8

Sistema completo de gestión de facturación desarrollado con **ASP.NET Core Web API** y **Blazor WebAssembly**.

## ✨ Características

- 👥 **Gestión de Clientes** - CRUD completo con validaciones
- 📦 **Gestión de Productos** - Control de inventario y stock
- 🧾 **Gestión de Facturas** - Creación y administración de facturas
- 📊 **Estadísticas** - Dashboard con métricas del negocio
- 🎨 **Diseño Moderno** - Interfaz atractiva y responsive
- 🔄 **API RESTful** - Backend con documentación Swagger

## 🛠️ Tecnologías

### Backend
- **.NET 8.0**
- **ASP.NET Core Web API**
- **Entity Framework Core 8.0**
- **SQL Server LocalDB**
- **Swagger/OpenAPI**

### Frontend
- **Blazor WebAssembly**
- **Bootstrap 5**
- **Bootstrap Icons**

## 📋 Requisitos Previos

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [SQL Server LocalDB](https://learn.microsoft.com/en-us/sql/database-engine/configure-windows/sql-server-express-localdb)
- Visual Studio 2022 o VS Code

## 🚀 Instalación y Ejecución

### 1. Clonar el repositorio

```bash
git clone https://github.com/tu-usuario/factura-csharp.git
cd factura-csharp
```

### 2. Configurar la Base de Datos

Navegar al proyecto Backend:

```bash
cd Factura_Csharp/Factura.Csharp/Factura.Backend
```

Aplicar las migraciones:

```bash
dotnet ef database update
```

### 3. Ejecutar el Backend

```bash
dotnet run
```

El API estará disponible en: `http://localhost:5037`
Swagger UI: `http://localhost:5037/swagger`

### 4. Ejecutar el Frontend

En otra terminal, navegar al proyecto Frontend:

```bash
cd Factura_Csharp/Factura.Csharp/Factura.Frontend
dotnet run
```

La aplicación estará disponible en: `http://localhost:5000`

## 📁 Estructura del Proyecto

```
Factura_Csharp/
├── Factura.Backend/          # API REST
│   ├── Controllers/           # Controladores de la API
│   ├── Data/                  # DbContext y configuración
│   ├── Models/                # Modelos de datos
│   ├── Migrations/            # Migraciones de EF Core
│   └── Program.cs
│
├── Factura.Frontend/          # Aplicación Blazor WASM
│   ├── Pages/                 # Páginas de la aplicación
│   │   ├── Clientes/
│   │   ├── Productos/
│   │   └── Facturas/
│   ├── Services/              # Servicios HTTP
│   ├── Layout/                # Componentes de layout
│   └── wwwroot/               # Archivos estáticos
│
└── docker-compose.yml         # Configuración Docker
```

## 🗄️ Modelo de Datos

### Clientes
- Id, Nombre, Email, Teléfono, Dirección, Ciudad, País, FechaRegistro

### Productos
- Id, Nombre, Descripción, Precio, Stock, Categoría, Activo, FechaCreación

### Facturas
- Id, NumeroFactura, ClienteId, Fecha, Subtotal, Impuesto, Total, Estado

### DetallesFactura
- Id, FacturaId, ProductoId, Cantidad, PrecioUnitario, Subtotal, Total

## 🔧 Configuración

### Cadena de Conexión

Editar `appsettings.json` en el proyecto Backend:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=FacturaDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

### CORS

El backend está configurado para permitir peticiones desde cualquier origen en desarrollo. Para producción, ajustar en `Program.cs`:

```csharp
policy.WithOrigins("https://tu-dominio.com")
```

## 📊 Funcionalidades Principales

### Clientes
- ✅ Crear, editar y eliminar clientes
- ✅ Búsqueda por nombre o email
- ✅ Validación de email único

### Productos
- ✅ Gestión completa de inventario
- ✅ Control de stock automático
- ✅ Categorización de productos

### Facturas
- ✅ Generación automática de número de factura
- ✅ Cálculo automático de IVA (19%)
- ✅ Estados: Pendiente, Pagada, Anulada
- ✅ Devolución de stock al anular
- ✅ Validación de stock disponible

## 🎨 Características de UI

- 🌈 Diseño moderno con gradientes
- 📱 Totalmente responsive
- ⚡ Animaciones suaves
- 🎯 Interfaz intuitiva
- 🔍 Búsqueda y filtros

## 🔐 Seguridad

- Validaciones en cliente y servidor
- Manejo de errores robusto
- Transacciones de base de datos
- Prevención de inyección SQL (EF Core)

## 📝 API Endpoints

### Clientes
- `GET /api/Clientes` - Listar todos
- `GET /api/Clientes/{id}` - Obtener por ID
- `POST /api/Clientes` - Crear
- `PUT /api/Clientes/{id}` - Actualizar
- `DELETE /api/Clientes/{id}` - Eliminar
- `GET /api/Clientes/search` - Buscar

### Productos
- `GET /api/Productos` - Listar todos
- `GET /api/Productos/{id}` - Obtener por ID
- `POST /api/Productos` - Crear
- `PUT /api/Productos/{id}` - Actualizar
- `DELETE /api/Productos/{id}` - Eliminar

### Facturas
- `GET /api/Facturas` - Listar todas
- `GET /api/Facturas/{id}` - Obtener por ID
- `GET /api/Facturas/cliente/{clienteId}` - Por cliente
- `POST /api/Facturas` - Crear
- `PUT /api/Facturas/{id}/estado` - Cambiar estado
- `DELETE /api/Facturas/{id}` - Eliminar
- `GET /api/Facturas/estadisticas` - Estadísticas

## 🐛 Solución de Problemas

### Error de conexión a la base de datos
Verificar que SQL Server LocalDB esté instalado y ejecutándose.

### Error de CORS
Verificar que el Backend esté corriendo y la configuración de CORS sea correcta.

### Cambios CSS no se reflejan
Hacer un hard refresh en el navegador: `Ctrl + Shift + R`

## 🤝 Contribuciones

Las contribuciones son bienvenidas. Por favor:

1. Fork el proyecto
2. Crea una rama para tu feature (`git checkout -b feature/AmazingFeature`)
3. Commit tus cambios (`git commit -m 'Add some AmazingFeature'`)
4. Push a la rama (`git push origin feature/AmazingFeature`)
5. Abre un Pull Request

## 📄 Licencia

Este proyecto está bajo la Licencia MIT.

## 👤 Autor

Tu Nombre - [@tu_usuario](https://github.com/tu-usuario)

## 🙏 Agradecimientos

- Bootstrap por los componentes UI
- Microsoft por .NET y Entity Framework
- Comunidad de desarrolladores .NET

---

⭐ Si te gusta este proyecto, dale una estrella en GitHub!
