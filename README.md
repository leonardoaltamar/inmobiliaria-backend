# Inmobiliaria Backend - Clean Architecture

## Descripción
API REST para gestión de propiedades inmobiliarias construida con .NET 9 siguiendo los principios de Clean Architecture y el modelo de base de datos específico de la prueba técnica.

## Características
- ✅ CRUD completo según modelo de base de datos específico
- ✅ Gestión de propietarios (Owner)
- ✅ Gestión de propiedades (Property) 
- ✅ Gestión de imágenes de propiedades (PropertyImage)
- ✅ Gestión de trazabilidad de propiedades (PropertyTrace)
- ✅ Clean Architecture con separación de capas
- ✅ Documentación automática con Swagger
- ✅ Entity Framework Core con SQLite
- ✅ AutoMapper para mapeo de objetos
- ✅ Validaciones con Data Annotations

## Modelo de Base de Datos

### Owner (Propietario)
- **IdOwner** (PK): Identificador único
- **Name**: Nombre del propietario
- **Address**: Dirección del propietario
- **Photo**: URL de la foto (opcional)
- **Birthday**: Fecha de nacimiento

### Property (Propiedad)
- **IdProperty** (PK): Identificador único
- **Name**: Nombre de la propiedad
- **Address**: Dirección de la propiedad
- **Price**: Precio de la propiedad
- **CodeInternal**: Código interno
- **Year**: Año de construcción
- **IdOwner** (FK): Referencia al propietario

### PropertyImage (Imagen de Propiedad)
- **IdPropertyImage** (PK): Identificador único
- **IdProperty** (FK): Referencia a la propiedad
- **File**: Ruta del archivo de imagen
- **Enabled**: Estado habilitado/deshabilitado

### PropertyTrace (Trazabilidad de Propiedad)
- **IdPropertyTrace** (PK): Identificador único
- **DateSale**: Fecha de venta
- **Name**: Nombre del trace
- **Value**: Valor de la transacción
- **Tax**: Impuesto aplicado
- **IdProperty** (FK): Referencia a la propiedad

## Arquitectura del Proyecto

### Capas
- **Domain**: Entidades del negocio (Owner, Property, PropertyImage, PropertyTrace)
- **Application**: Interfaces, DTOs y mapeos
- **Infrastructure**: Implementación de repositorios y servicios
- **Presentation**: Controllers y configuración de API

### Estructura de Carpetas
```
├── Domain/
│   └── Entities/           # Owner, Property, PropertyImage, PropertyTrace
├── Application/
│   ├── Interfaces/         # IOwnerRepository, IPropertyRepository, etc.
│   ├── DTOs/              # DTOs para todas las entidades
│   └── Mappings/          # AutoMapper profiles
├── Infrastructure/
│   ├── Data/              # ApplicationDbContext
│   ├── Repositories/      # Implementaciones de repositorios
│   └── Services/          # ImageService
└── Presentation/
    └── Controllers/       # Controllers para todas las entidades
```

## Endpoints API

### Owners (Propietarios)
- `GET /api/owners` - Obtener todos los propietarios
- `GET /api/owners/{id}` - Obtener propietario por ID
- `POST /api/owners` - Crear nuevo propietario
- `PUT /api/owners/{id}` - Actualizar propietario
- `DELETE /api/owners/{id}` - Eliminar propietario

### Properties (Propiedades)
- `GET /api/properties` - Obtener todas las propiedades con filtros opcionales
- `GET /api/properties/{id}` - Obtener propiedad por ID
- `GET /api/properties/owner/{ownerId}` - Obtener propiedades por propietario
- `POST /api/properties` - Crear nueva propiedad
- `PUT /api/properties/{id}` - Actualizar propiedad
- `DELETE /api/properties/{id}` - Eliminar propiedad

### PropertyImages (Imágenes de Propiedades)
- `GET /api/propertyimages/property/{propertyId}` - Obtener imágenes por propiedad
- `GET /api/propertyimages/{id}` - Obtener imagen por ID
- `POST /api/propertyimages/property/{propertyId}` - Subir imagen a propiedad
- `PUT /api/propertyimages/{id}` - Actualizar estado de imagen
- `DELETE /api/propertyimages/{id}` - Eliminar imagen

### PropertyTraces (Trazabilidad de Propiedades)
- `GET /api/propertytraces/property/{propertyId}` - Obtener traces por propiedad
- `GET /api/propertytraces/{id}` - Obtener trace por ID
- `POST /api/propertytraces` - Crear nuevo trace
- `PUT /api/propertytraces/{id}` - Actualizar trace
- `DELETE /api/propertytraces/{id}` - Eliminar trace

### Filtros Disponibles (Properties)
- idOwner: Filtrar por propietario
- minPrice/maxPrice: Rango de precios
- year: Año de construcción
- name: Búsqueda por nombre

## Configuración

### Base de Datos
La aplicación usa SQLite por defecto. La cadena de conexión está en `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=inmobiliaria.db"
  }
}
```

### Dependencias
- Microsoft.EntityFrameworkCore 9.0.0
- Microsoft.EntityFrameworkCore.Sqlite 9.0.0
- AutoMapper 12.0.1
- FluentValidation 11.10.0
- Swashbuckle.AspNetCore 6.8.1

## Cómo ejecutar

1. **Clonar el repositorio**
   ```bash
   git clone <repository-url>
   cd inmobiliaria-backend
   ```

2. **Restaurar dependencias**
   ```bash
   dotnet restore
   ```

3. **Ejecutar la aplicación**
   ```bash
   dotnet run
   ```

4. **Acceder a Swagger UI**
   Abrir navegador en: `https://localhost:5001` o `http://localhost:5000`

## Relaciones del Modelo

```
Owner (1) ----< Property (N)
    |               |
    |               |----< PropertyImage (N)
    |               |
    |               |----< PropertyTrace (N)
```

- Un **Owner** puede tener múltiples **Properties**
- Una **Property** puede tener múltiples **PropertyImages**
- Una **Property** puede tener múltiples **PropertyTraces**

## Gestión de Imágenes

Las imágenes se almacenan en el directorio `wwwroot/uploads/properties/` y se generan URLs relativas para servir las imágenes estáticamente.

### Formatos soportados
- .jpg, .jpeg, .png, .gif, .webp

### Funcionalidades
- Subida de imágenes por propiedad
- Validación de tipos de archivo
- Generación de nombres únicos
- Control de estado (Enabled/Disabled)
- Eliminación automática de archivos físicos

## Patrones y Principios Implementados

- **Clean Architecture**: Separación clara de responsabilidades
- **Repository Pattern**: Abstracción de acceso a datos
- **Dependency Injection**: Inversión de dependencias
- **Single Responsibility**: Cada clase tiene una responsabilidad específica
- **Open/Closed**: Abierto para extensión, cerrado para modificación

## Estructura de Base de Datos Creada

La aplicación crea automáticamente las siguientes tablas:

- **Owners**: Tabla de propietarios
- **Properties**: Tabla de propiedades con FK a Owners
- **PropertyImages**: Tabla de imágenes con FK a Properties
- **PropertyTraces**: Tabla de trazabilidad con FK a Properties

Todas con sus respectivos índices y restricciones de integridad referencial.

## Próximas Mejoras
- [ ] Autenticación y autorización
- [ ] Paginación en endpoints
- [ ] Cache con Redis
- [ ] Logs estructurados
- [ ] Docker containerization

## 🧪 Pruebas con Postman

### Guía Completa
Consulta el archivo [`POSTMAN_GUIDE.md`](./POSTMAN_GUIDE.md) para una guía detallada paso a paso de cómo probar todos los endpoints de la API.

### Colección de Postman
Importa el archivo [`Inmobiliaria_API.postman_collection.json`](./Inmobiliaria_API.postman_collection.json) directamente en Postman para tener todos los requests preconfigurados.

### Configuración rápida
1. **Importar colección** en Postman
2. **Crear Environment** con variable:
   - `base_url`: `http://localhost:5249`
3. **Ejecutar aplicación**: `dotnet run`
4. **Probar endpoints** siguiendo el orden de la guía

### Endpoints principales
- ✅ **GET** `/api/properties` - Lista con imágenes y traces
- ✅ **GET** `/api/properties/search?query=casa` - Búsqueda inteligente
- ✅ **POST** `/api/owners` - Crear propietarios
- ✅ **POST** `/api/properties` - Crear propiedades
- ✅ **POST** `/api/propertyimages` - Agregar imágenes
- ✅ **POST** `/api/propertytraces` - Agregar historial

### Datos de prueba incluidos
La guía incluye JSONs listos para usar con:
- 👤 2 propietarios de ejemplo
- 🏠 3 propiedades variadas
- 🖼️ Imágenes de Unsplash
- 📊 Historial de transacciones

¡Todo listo para probar la API completa! 🚀
- [ ] Paginación en consultas
- [ ] Caché con Redis
- [ ] Logging estructurado
- [ ] Tests unitarios e integración
- [ ] Docker containerization
- [ ] CI/CD pipeline