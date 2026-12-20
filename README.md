# Osmioz Reto Eventos — Plataforma de Gestión y Venta de Entradas

Solución técnica en **.NET 8** para la gestión de eventos multitudinarios y la venta concurrente de entradas por múltiples vendedores, con control estricto de cupos en SQL Server, autenticación JWT con roles (`Admin` y `Vendedor`), API REST en Clean Architecture e interfaz web responsive en ASP.NET Core MVC.

---

## Arquitectura y Estructura del Repositorio

El repositorio mantiene dos soluciones separadas (Backend y Frontend) más la carpeta de scripts SQL:

```text
.
├── .gitignore
├── README.md
├── database/
│   ├── 01_create_schema.sql          # Creación de BD, tablas, restricciones e índices
│   ├── 02_stored_procedures.sql      # SPs sp_RegistrarVenta y sp_AnularVenta (sin SQL dinámico)
│   └── 03_seed_data.sql              # Usuarios de prueba (hashes BCrypt reales) y 4 eventos
├── OsmiozRetoEventos/                # Solución Backend (Clean Architecture)
│   ├── OsmiozRetoEventos.sln
│   ├── OsmiozRetoEventos.Domain/         # Entidades puras (Usuario, Evento, Venta), constantes y excepciones
│   ├── OsmiozRetoEventos.Application/    # DTOs, interfaces y casos de uso/servicios
│   ├── OsmiozRetoEventos.Infrastructure/ # EF Core, Dapper (SPs), BCrypt y generador JWT
│   ├── OsmiozRetoEventos/                # ASP.NET Core Web API (Controllers, Swagger, GlobalExceptionHandler)
│   └── OsmiozRetoEventos.Tests/          # Pruebas automatizadas (xUnit + Moq + EF InMemory)
└── OsmiozEventosWeb/                 # Solución Interfaz Web (ASP.NET Core MVC)
    ├── OsmiozEventosWeb.sln
    └── OsmiozEventosWeb/                 # ViewModels, HttpClient tipado, Cookie Auth + JwtBearerHandler, Vistas Bootstrap 5
```

---

## Requisitos Previos

- **.NET 8 SDK** (`8.0.x` o superior)
- **SQL Server** (instancia local como `localhost\MSSQLSERVER01`, SQL Express o Docker)
- **SQL Server Management Studio (SSMS)** o `sqlcmd` para ejecutar los scripts SQL
- Visual Studio 2022, Rider o VS Code (opcional)

---

## Cómo Levantar el Proyecto desde Cero

### 1. Crear la base de datos y cargar los datos de prueba

Ejecuta los scripts ubicados en la carpeta `database/` en el siguiente orden en tu instancia de SQL Server:

1. `database/01_create_schema.sql`
2. `database/02_stored_procedures.sql`
3. `database/03_seed_data.sql`

Con `sqlcmd` (ejemplo para instancia local `localhost\MSSQLSERVER01`):

```powershell
sqlcmd -S localhost\MSSQLSERVER01 -E -C -i database\01_create_schema.sql
sqlcmd -S localhost\MSSQLSERVER01 -E -C -i database\02_stored_procedures.sql
sqlcmd -S localhost\MSSQLSERVER01 -E -C -i database\03_seed_data.sql
```

### 2. Configurar la conexión y la clave JWT en la API

Por seguridad, `appsettings.Development.json` está excluido en `.gitignore`. Copia la plantilla `OsmiozRetoEventos/OsmiozRetoEventos/appsettings.Development.example.json` a `appsettings.Development.json` (o usa `dotnet user-secrets`) y coloca tu cadena de conexión y una clave JWT de al menos 32 caracteres:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=localhost\\MSSQLSERVER01;Initial Catalog=RetoEventosDb;Integrated Security=True;Persist Security Info=False;Encrypt=True;TrustServerCertificate=True;"
  },
  "Jwt": {
    "Key": "TU_CLAVE_SECRETA_LOCAL_DE_AL_MENOS_32_CARACTERES",
    "Issuer": "OsmiozRetoEventos.Api",
    "Audience": "OsmiozRetoEventos.Clients",
    "ExpirationMinutes": 120
  }
}
```

### 3. Ejecutar la Web API

```powershell
dotnet run --project OsmiozRetoEventos\OsmiozRetoEventos\OsmiozRetoEventos.Api.csproj --launch-profile https
```

- API HTTPS: `https://localhost:7077`
- Swagger UI: `https://localhost:7077/swagger`

### 4. Ejecutar la Interfaz Web MVC

En otra terminal (verifica en `OsmiozEventosWeb/OsmiozEventosWeb/appsettings.json` que `ApiSettings:BaseUrl` apunte a `https://localhost:7077`):

```powershell
dotnet run --project OsmiozEventosWeb\OsmiozEventosWeb\OsmiozEventosWeb.csproj --launch-profile https
```

- Interfaz Web HTTPS: `https://localhost:7078`

### 5. Ejecutar las pruebas automatizadas

```powershell
dotnet test OsmiozRetoEventos\OsmiozRetoEventos.sln
```

---

## Usuarios de Prueba

Cargados automáticamente por `database/03_seed_data.sql` con contraseñas hasheadas mediante BCrypt:

| Rol | Nombre | Email | Contraseña | Capacidades |
| --- | --- | --- | --- | --- |
| **Admin** | Administrador General | `admin@eventos.com` | `Admin123!` | Crear/editar/activar/desactivar eventos, ver **todas** las ventas y anular ventas |
| **Vendedor** | Carlos Vendedor | `vendedor1@eventos.com` | `Vendedor123!` | Consultar eventos, registrar ventas y ver **solo sus propias** ventas |
| **Vendedor** | Lucía Vendedora | `vendedor2@eventos.com` | `Vendedor123!` | Consultar eventos, registrar ventas y ver **solo sus propias** ventas |

### Eventos de prueba incluidos

1. **Concierto Rock Sinfónico (Cupo Limitado):** Activo, fecha futura (+30 días), capacidad **5**, precio `120.00`.
2. **Festival Electrónico (Suspendido):** **Inactivo**, fecha futura (+45 días), capacidad `100`, precio `95.50`.
3. **Feria Gastronómica (Evento Pasado):** Activo, **fecha ya pasada** (-15 días), capacidad `80`, precio `50.00`.
4. **Stand-Up Comedy Night:** Activo, fecha futura (+60 días), capacidad `50`, precio `65.00`.

---

## Cómo Obtener y Usar un Token JWT

### Mediante `curl`

```bash
curl -k -X POST "https://localhost:7077/api/auth/login" \
  -H "Content-Type: application/json" \
  -d "{\"email\":\"vendedor1@eventos.com\",\"password\":\"Vendedor123!\"}"
```

### Mediante PowerShell

```powershell
$body = @{ email = "vendedor1@eventos.com"; password = "Vendedor123!" } | ConvertTo-Json
$res = Invoke-RestMethod -Uri "https://localhost:7077/api/auth/login" -Method Post -ContentType "application/json" -Body $body
$res.token
```

### Uso en Swagger UI

1. Abre `https://localhost:7077/swagger`.
2. Ejecuta `POST /api/auth/login` con cualquiera de los usuarios de prueba y copia el valor de `token`.
3. Haz clic en el botón **Authorize** (arriba a la derecha), pega el token (sin duplicar la palabra `Bearer`) y confirma.

---

## Endpoints, Verbos y Códigos HTTP

### Mapa de Endpoints

| Recurso | Verbo | Ruta | Roles | Descripción |
| --- | --- | --- | --- | --- |
| Auth | `POST` | `/api/auth/login` | Público | Autentica usuario y devuelve JWT |
| Eventos | `GET` | `/api/eventos` | `Admin`, `Vendedor` | Lista eventos con cupo disponible, filtros (`nombre`, `fechaDesde`, `fechaHasta`, `estado`) y paginación en BD (`page`, `pageSize`) |
| Eventos | `GET` | `/api/eventos/{id}` | `Admin`, `Vendedor` | Obtiene el detalle de un evento por ID |
| Eventos | `POST` | `/api/eventos` | `Admin` | Crea un nuevo evento |
| Eventos | `PUT` | `/api/eventos/{id}` | `Admin` | Actualiza un evento existente |
| Eventos | `PATCH` | `/api/eventos/{id}/estado` | `Admin` | Cambia el estado (`Activo` / `Inactivo`) |
| Eventos | `PATCH` | `/api/eventos/{id}/desactivar` | `Admin` | Desactiva rápidamente un evento |
| Ventas | `POST` | `/api/ventas` | `Vendedor` | Registra venta vía `dbo.sp_RegistrarVenta` (`VendedorId` desde JWT, importe en servidor) |
| Ventas | `GET` | `/api/ventas` | `Admin`, `Vendedor` | Admin ve todas las ventas; Vendedor solo ve sus propias ventas |
| Ventas | `GET` | `/api/ventas/{id}` | `Admin`, `Vendedor` | Detalle de una venta (un Vendedor no puede consultar ventas ajenas) |
| Ventas | `PATCH` | `/api/ventas/{id}/anular` | `Admin` | Anulación lógica única vía `dbo.sp_AnularVenta`, devolviendo el cupo |

### Justificación de Códigos HTTP Elegidos

- **`200 OK`**: Consultas exitosas (`GET`), login exitoso (`POST /api/auth/login` sin creación de recurso persistente), actualizaciones completas (`PUT`) y cambios de estado / anulaciones (`PATCH`).
- **`201 Created`**: Creación efectiva de nuevos recursos (`POST /api/eventos` y `POST /api/ventas`), devolviendo además la cabecera `Location` mediante `CreatedAtAction`.
- **`400 Bad Request`**: Datos de entrada inválidos (validación de DTOs con DataAnnotations) o reglas de negocio de entrada incumplidas (cantidad `<= 0`, intentar vender en evento inactivo o de fecha pasada, rango de fechas invertido).
- **`401 Unauthorized`**: Credenciales incorrectas en login, token ausente, mal formado o expirado.
- **`403 Forbidden`**: Usuario autenticado pero sin permisos para la acción o recurso (por ejemplo, un `Vendedor` intentando crear un evento, anular una venta o consultar una venta de otro vendedor; o un `Admin` intentando registrar una venta).
- **`404 Not Found`**: El recurso solicitado (`Evento` o `Venta`) no existe en la base de datos.
- **`409 Conflict`**: La solicitud es sintácticamente válida, pero entra en conflicto con el estado actual del recurso: **cupo insuficiente** al registrar una venta, intento de **anular una venta que ya fue anulada**, o intentar reducir la capacidad de un evento por debajo de las entradas confirmadas ya vendidas.
- **`500 Internal Server Error`**: Error inesperado no controlado, capturado por el manejador global (`GlobalExceptionHandler`) devolviendo `ProblemDetails` con `traceId` sin exponer detalles sensibles.

---

## Llamada al Stored Procedure desde .NET (sin SQL Dinámico)

El registro y la anulación de ventas se realizan mediante **Dapper** sobre `Microsoft.Data.SqlClient` en `OsmiozRetoEventos.Infrastructure/Repositories/VentaRepository.cs`, usando `CommandType.StoredProcedure` y parámetros fuertemente tipados con `DynamicParameters` (100% asíncrono con `CancellationToken`, sin usar `.Result` ni `.Wait()`):

```csharp
var parameters = new DynamicParameters();
parameters.Add("@EventoId", eventoId, DbType.Int32, ParameterDirection.Input);
parameters.Add("@VendedorId", vendedorId, DbType.Int32, ParameterDirection.Input);
parameters.Add("@CantidadEntradas", cantidadEntradas, DbType.Int32, ParameterDirection.Input);

parameters.Add("@VentaId", dbType: DbType.Int32, direction: ParameterDirection.Output);
parameters.Add("@ImporteTotal", dbType: DbType.Decimal, direction: ParameterDirection.Output, precision: 12, scale: 2);
parameters.Add("@CupoRestante", dbType: DbType.Int32, direction: ParameterDirection.Output);
parameters.Add("@CodigoResultado", dbType: DbType.Int32, direction: ParameterDirection.Output);
parameters.Add("@Mensaje", dbType: DbType.String, direction: ParameterDirection.Output, size: 250);

await using var connection = _connectionFactory.CreateConnection();
await connection.OpenAsync(ct);

var command = new CommandDefinition(
    commandText: "dbo.sp_RegistrarVenta",
    parameters: parameters,
    commandType: CommandType.StoredProcedure,
    cancellationToken: ct);

await connection.ExecuteAsync(command);
```

### Control de concurrencia y reglas del servidor

- Dentro de `dbo.sp_RegistrarVenta`, se abre una transacción y se adquiere un bloqueo pesimista (`WITH (UPDLOCK, HOLDLOCK)`) sobre la fila del evento en `dbo.Eventos`. Esto serializa ventas simultáneas del mismo evento y evita la sobreventa cuando dos vendedores confirman al mismo instante.
- El precio y el importe total (`@PrecioEntrada * @CantidadEntradas`) se calculan exclusivamente dentro del Stored Procedure. El DTO `RegistrarVentaRequestDto` ni siquiera expone `ImporteTotal` ni `VendedorId`.
- El `VendedorId` (y `AdminId` al anular) se extrae únicamente de `ClaimTypes.NameIdentifier` del JWT validado.

---

## Decisiones Técnicas Tomadas

1. **Separación estricta entre Entidades y Modelos/DTOs:**
   - Las **Entities** (`Usuario`, `Evento`, `Venta`) viven en `Domain` sin acoplarse a transporte HTTP ni vistas.
   - Los **DTOs** viven en `Application/DTOs` para los contratos de la API.
   - Los **ViewModels/Models** de la interfaz viven en `OsmiozEventosWeb/Models`.
2. **Enfoque híbrido EF Core + Dapper:**
   - **EF Core** para consultas con filtrado dinámico tipado, paginación real en SQL (`OFFSET / FETCH`), proyecciones directas a DTOs y CRUD de eventos.
   - **Dapper** para la ejecución limpia y eficiente de `sp_RegistrarVenta` y `sp_AnularVenta` con parámetros `OUTPUT`.
3. **Autenticación MVC contra API JWT:**
   - `OsmiozEventosWeb` usa **Cookie Authentication** para manejar la sesión del navegador de forma segura (`HttpOnly`) y almacena el JWT como claim cifrado en la cookie, inyectándolo automáticamente en cada llamada saliente hacia la API mediante un `DelegatingHandler` (`JwtBearerHandler`).
4. **Manejo centralizado de errores y logs:**
   - Uso de `IExceptionHandler` de .NET 8 (`GlobalExceptionHandler`) devolviendo respuestas RFC 7807 (`ProblemDetails`) consistentes y registrando logs con `ILogger`.
5. **Seguridad de configuración:**
   - `.gitignore` excluye `bin/`, `obj/`, `.vs/`, archivos `.user` y `appsettings.Development.json` para evitar subir binarios o secretos al repositorio público.

---

## Qué Quedó Pendiente / Mejoras Futuras

- **Pruebas de integración automatizadas contra SQL Server real (Testcontainers):** validar pruebas de concurrencia multi-hilo sobre `dbo.sp_RegistrarVenta` directamente en un pipeline CI.
- **Docker Compose:** agregar `docker-compose.yml` para levantar SQL Server + API + MVC en un único comando.
- **Rate Limiting y CORS configurable:** restringir orígenes permitidos si se añade un cliente SPA en el futuro.
- **Logs estructurados en archivo/centralizados:** integrar Serilog u OpenTelemetry para entornos productivos.
- **Refresh tokens y gestión de usuarios:** fuera del alcance del enunciado actual, pero fácilmente extensibles sobre `AuthService`.
