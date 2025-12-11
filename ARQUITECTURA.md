# 📐 DevSecOpsDemo - Documentación de Arquitectura Técnica

## 📋 Índice

1. [Información General](#información-general)
2. [Arquitectura del Sistema](#arquitectura-del-sistema)
3. [Patrones y Principios Aplicados](#patrones-y-principios-aplicados)
4. [Estructura del Proyecto](#estructura-del-proyecto)
5. [Endpoints de la API](#endpoints-de-la-api)
6. [Modelos de Datos](#modelos-de-datos)
7. [Estrategia de Pruebas](#estrategia-de-pruebas)
8. [Documentación de la API](#documentación-de-la-api)
9. [Configuración y Deployment](#configuración-y-deployment)
10. [Mejores Prácticas](#mejores-prácticas)
11. [Seguridad](#seguridad)
12. [Escalabilidad y Rendimiento](#escalabilidad-y-rendimiento)
13. [Monitoreo y Observabilidad](#monitoreo-y-observabilidad)
14. [Roadmap Futuro](#roadmap-futuro)

---

## 📝 Información General

### Descripción del Proyecto

**DevSecOpsDemo** es una API RESTful minimalista construida con .NET 10 que demuestra las mejores prácticas de desarrollo, seguridad y operaciones (DevSecOps). El proyecto implementa endpoints básicos de salud y operaciones matemáticas con documentación completa, pruebas de integración exhaustivas y estándares de industria.

### Tecnologías Principales

| Tecnología | Versión | Propósito |
|------------|---------|-----------|
| .NET | 10.0 | Framework principal |
| ASP.NET Core Minimal APIs | 10.0 | Definición de endpoints |
| Swashbuckle.AspNetCore | 7.2.0 | Documentación OpenAPI/Swagger |
| xUnit | 2.9.3 | Framework de pruebas |
| Microsoft.AspNetCore.Mvc.Testing | - | Pruebas de integración |
| coverlet.collector | 6.0.4 | Cobertura de código |

### Características Clave

✅ **Minimal API**: Arquitectura ligera y performante  
✅ **OpenAPI/Swagger**: Documentación estandarizada e interactiva  
✅ **Testing Integral**: Pruebas de integración con WebApplicationFactory  
✅ **Diseño RESTful**: Siguiendo estándares HTTP y convenciones  
✅ **Clean Architecture**: Separación clara de responsabilidades  
✅ **Type-Safe**: Uso de records y nullable reference types  
✅ **Producción Ready**: Configuración para desarrollo y producción

---

## 🏗️ Arquitectura del Sistema

### Diagrama de Arquitectura General

```mermaid
graph TB
    subgraph "Cliente"
        Browser[Navegador Web]
        PostmanApp[Postman/Insomnia]
        Frontend[Frontend App]
    end

    subgraph "API Layer"
        Swagger[Swagger UI<br/>/swagger]
        Endpoints[Minimal API Endpoints<br/>Program.cs]
    end

    subgraph "Business Logic"
        HealthLogic[Health Check Logic]
        SumaLogic[Suma Logic]
    end

    subgraph "Models"
        HealthReq[HealthResponse]
        SumaReq[SumaRequest]
        SumaRes[SumaResponse]
        ErrorRes[ErrorResponse]
    end

    subgraph "Testing Infrastructure"
        xUnitTests[xUnit Test Classes]
        WebAppFactory[CustomWebApplicationFactory]
        HttpClient[Test HttpClient]
    end

    Browser --> Swagger
    PostmanApp --> Endpoints
    Frontend --> Endpoints
    Swagger --> Endpoints
    
    Endpoints --> HealthLogic
    Endpoints --> SumaLogic
    
    HealthLogic --> HealthReq
    SumaLogic --> SumaReq
    SumaLogic --> SumaRes
    SumaLogic --> ErrorRes
    
    xUnitTests --> WebAppFactory
    WebAppFactory --> HttpClient
    HttpClient --> Endpoints
```

### Flujo de Request/Response

```mermaid
sequenceDiagram
    participant Cliente
    participant API
    participant Endpoint
    participant Logic
    participant Model

    Cliente->>API: HTTP Request
    API->>Endpoint: Route matching
    Endpoint->>Logic: Execute business logic
    Logic->>Model: Create response model
    Model-->>Logic: Return model instance
    Logic-->>Endpoint: Return result
    Endpoint-->>API: IResult (Ok/BadRequest)
    API-->>Cliente: HTTP Response (JSON)
```

### Capas de la Aplicación

```mermaid
graph LR
    A[Presentation Layer<br/>Endpoints] --> B[Business Logic Layer<br/>Handlers]
    B --> C[Data Layer<br/>Models]
    D[Cross-Cutting<br/>Swagger, Testing] -.-> A
```

---

## 🎯 Patrones y Principios Aplicados

### 1. **Minimal API Pattern**

**Descripción**: Enfoque simplificado de ASP.NET Core que elimina la necesidad de controladores tradicionales.

**Ventajas**:
- Menor overhead y mejor rendimiento
- Código más conciso y legible
- Ideal para microservicios y APIs pequeñas
- Arranque más rápido de la aplicación

**Implementación**:
```csharp
app.MapGet("/api/health", () => Results.Ok(new HealthResponse("ok")))
    .WithName("GetHealth");
```

### 2. **Repository Pattern (Implícito)**

Aunque no hay base de datos, la lógica está separada de los endpoints, preparando el terreno para implementar repositorios en el futuro.

### 3. **Factory Pattern**

**Implementación**: `CustomWebApplicationFactory`

```csharp
public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    // Factory para crear instancias de la API en memoria
}
```

**Propósito**: Crear instancias configurables de la aplicación para pruebas de integración.

### 4. **Result Pattern**

**Implementación**: Uso de `IResult` para respuestas tipadas.

```csharp
return Results.Ok(new SumaResponse(resultado));
return Results.BadRequest(new ErrorResponse("mensaje"));
```

**Ventajas**:
- Type-safe responses
- Códigos de estado HTTP claros
- Facilita testing

### 5. **Record Pattern (Immutable DTOs)**

```csharp
public record SumaRequest(int A, int B);
public record SumaResponse(int Resultado);
```

**Ventajas**:
- Inmutabilidad por defecto
- Value-based equality
- Código más conciso
- Thread-safe

### 6. **AAA Pattern en Testing**

**Arrange-Act-Assert** en todas las pruebas:

```csharp
[Fact]
public async Task PostSuma_WithValidNumbers_ShouldReturnCorrectSum()
{
    // Arrange
    var request = new SumaRequest(10, 15);
    
    // Act
    var response = await _client.PostAsJsonAsync(Endpoint, request);
    
    // Assert
    Assert.Equal(HttpStatusCode.OK, response.StatusCode);
}
```

### 7. **SOLID Principles**

| Principio | Aplicación |
|-----------|------------|
| **S**RP | Cada endpoint tiene una única responsabilidad |
| **O**CP | Abierto a extensión con nuevos endpoints |
| **L**SP | Records cumplen contratos de sus interfaces |
| **I**SP | Interfaces específicas (IResult) en lugar de genéricas |
| **D**IP | Dependemos de abstracciones (HttpClient en tests) |

### 8. **OpenAPI/Swagger Pattern**

Documentación como código que se genera automáticamente.

```csharp
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
```

---

## 📁 Estructura del Proyecto

### Árbol de Directorios

```
DevSecOpsDemo/
├── DevSecOpsDemo.Api/                      # Proyecto principal de la API
│   ├── Models/                             # Modelos de datos (DTOs)
│   │   ├── HealthResponse.cs               # Respuesta de health check
│   │   ├── SumaRequest.cs                  # Request para suma
│   │   ├── SumaResponse.cs                 # Respuesta de suma
│   │   └── ErrorResponse.cs                # Respuesta de error
│   ├── Program.cs                          # Punto de entrada y configuración
│   ├── appsettings.json                    # Configuración de producción
│   ├── appsettings.Development.json        # Configuración de desarrollo
│   └── DevSecOpsDemo.Api.csproj           # Archivo de proyecto
│
├── DevSecOpsDemo.Tests/                    # Proyecto de pruebas
│   ├── Endpoints/                          # Pruebas de endpoints
│   │   ├── HealthEndpointTests.cs          # Tests del endpoint /health
│   │   └── SumaEndpointTests.cs            # Tests del endpoint /suma
│   ├── Infrastructure/                     # Infraestructura de testing
│   │   └── CustomWebApplicationFactory.cs  # Factory para tests
│   └── DevSecOpsDemo.Tests.csproj         # Archivo de proyecto de tests
│
├── DevSecOpsDemo.sln                       # Solución de Visual Studio
└── ARQUITECTURA.md                         # Este documento
```

### Responsabilidades por Capa

#### **DevSecOpsDemo.Api/Models/**
- Definición de contratos (DTOs)
- Records inmutables
- Documentación XML

#### **DevSecOpsDemo.Api/Program.cs**
- Configuración del WebApplicationBuilder
- Registro de servicios (Swagger, etc.)
- Definición de endpoints
- Configuración de middleware

#### **DevSecOpsDemo.Tests/Endpoints/**
- Pruebas de integración end-to-end
- Validación de contratos HTTP
- Casos de éxito y error

#### **DevSecOpsDemo.Tests/Infrastructure/**
- Utilidades de testing
- Configuración de test server

---

## 🌐 Endpoints de la API

### Resumen de Endpoints

| Método | Ruta | Descripción | Auth |
|--------|------|-------------|------|
| GET | `/api/health` | Health check del servicio | No |
| POST | `/api/suma` | Suma de dos números enteros | No |
| GET | `/` | Documentación HTML | No |
| GET | `/swagger` | Swagger UI | No |
| GET | `/swagger/v1/swagger.json` | Especificación OpenAPI | No |

---

### 1. Health Check Endpoint

#### `GET /api/health`

**Propósito**: Verificar el estado de salud del servicio.

**Request**:
```http
GET /api/health HTTP/1.1
Host: localhost:5003
```

**Response Exitoso** (200 OK):
```json
{
  "status": "ok"
}
```

**Características**:
- ✅ No requiere autenticación
- ✅ Útil para load balancers y health probes
- ✅ Tiempo de respuesta < 100ms
- ✅ Stateless

**Uso en Producción**:
```yaml
# Kubernetes Liveness Probe
livenessProbe:
  httpGet:
    path: /api/health
    port: 5003
  initialDelaySeconds: 10
  periodSeconds: 30
```

**Tags Swagger**: `Health`

---

### 2. Suma Endpoint

#### `POST /api/suma`

**Propósito**: Realizar la suma de dos números enteros.

**Request**:
```http
POST /api/suma HTTP/1.1
Host: localhost:5003
Content-Type: application/json

{
  "a": 5,
  "b": 3
}
```

**Response Exitoso** (200 OK):
```json
{
  "resultado": 8
}
```

**Response Error - Body Nulo** (400 Bad Request):
```json
{
  "mensaje": "El body de la solicitud no puede ser nulo."
}
```

**Response Error - JSON Inválido** (400 Bad Request):
```json
{
  "mensaje": "El body de la solicitud no puede ser nulo."
}
```

**Validaciones**:
- ✅ Body no puede ser nulo
- ✅ JSON debe ser válido
- ✅ Content-Type debe ser `application/json`

**Casos Edge**:
- Números negativos: ✅ Soportado
- Ceros: ✅ Soportado
- Integer overflow: ⚠️ Wrap-around (comportamiento de C#)

**Tags Swagger**: `Operaciones Matemáticas`

---

### 3. Documentación Endpoints

#### `GET /`

Landing page con documentación HTML estilizada.

#### `GET /swagger`

Swagger UI interactivo para probar endpoints.

#### `GET /swagger/v1/swagger.json`

Especificación OpenAPI en formato JSON.

---

## 📦 Modelos de Datos

### 1. HealthResponse

```csharp
namespace DevSecOpsDemo.Api.Models;

/// <summary>
/// Respuesta del endpoint de salud
/// </summary>
public record HealthResponse(string Status);
```

**Propiedades**:
- `Status` (string): Estado del servicio ("ok")

**Ejemplo**:
```json
{ "status": "ok" }
```

---

### 2. SumaRequest

```csharp
namespace DevSecOpsDemo.Api.Models;

/// <summary>
/// Solicitud para el endpoint de suma
/// </summary>
public record SumaRequest(int A, int B);
```

**Propiedades**:
- `A` (int): Primer número
- `B` (int): Segundo número

**Ejemplo**:
```json
{ "a": 10, "b": 15 }
```

**Validaciones**:
- Ambos campos son requeridos
- Deben ser enteros válidos

---

### 3. SumaResponse

```csharp
namespace DevSecOpsDemo.Api.Models;

/// <summary>
/// Respuesta del endpoint de suma
/// </summary>
public record SumaResponse(int Resultado);
```

**Propiedades**:
- `Resultado` (int): Resultado de la suma A + B

**Ejemplo**:
```json
{ "resultado": 25 }
```

---

### 4. ErrorResponse

```csharp
namespace DevSecOpsDemo.Api.Models;

/// <summary>
/// Respuesta de error
/// </summary>
public record ErrorResponse(string Mensaje);
```

**Propiedades**:
- `Mensaje` (string): Descripción del error

**Ejemplo**:
```json
{ "mensaje": "El body de la solicitud no puede ser nulo." }
```

---

## 🧪 Estrategia de Pruebas

### Pirámide de Testing

```mermaid
graph TD
    A[E2E Tests<br/>Browser Tests] --> B[Integration Tests<br/>xUnit + WebApplicationFactory]
    B --> C[Unit Tests<br/>Business Logic]
    C --> D[Static Analysis<br/>Linters, Code Coverage]
    
    style A fill:#ff6b6b
    style B fill:#4ecdc4
    style C fill:#95e1d3
    style D fill:#f9ca24
```

**Estado Actual**: Enfoque en **Integration Tests** ✅

### Cobertura de Pruebas

#### **Proyecto**: DevSecOpsDemo.Tests

Utilizamos **xUnit** como framework de testing por sus ventajas:
- Inyección de dependencias nativa
- Paralelización de tests
- Extensibilidad
- Amplia adopción en .NET

### CustomWebApplicationFactory

**Archivo**: [CustomWebApplicationFactory.cs](file:///c:/Cursos/IA/Actividad%20testing/DevSecOpsDemo.Tests/Infrastructure/CustomWebApplicationFactory.cs)

```csharp
public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    // Factory para crear instancias en memoria de la API
}
```

**Ventajas**:
- ✅ API en memoria (sin overhead de red)
- ✅ Aislamiento de tests
- ✅ Configuración personalizable
- ✅ Rápida ejecución

---

### Health Endpoint Tests

**Archivo**: [HealthEndpointTests.cs](file:///c:/Cursos/IA/Actividad%20testing/DevSecOpsDemo.Tests/Endpoints/HealthEndpointTests.cs)

**Total de Tests**: 3

#### Test 1: `GetHealth_ShouldReturnOk`
```csharp
[Fact]
public async Task GetHealth_ShouldReturnOk()
```
**Propósito**: Verificar que el endpoint retorna código HTTP 200.

#### Test 2: `GetHealth_ShouldReturnCorrectStatusInBody`
```csharp
[Fact]
public async Task GetHealth_ShouldReturnCorrectStatusInBody()
```
**Propósito**: Verificar que el cuerpo contiene `"status": "ok"`.

#### Test 3: `GetHealth_ShouldReturnJsonContentType`
```csharp
[Fact]
public async Task GetHealth_ShouldReturnJsonContentType()
```
**Propósito**: Verificar que el Content-Type es `application/json`.

---

### Suma Endpoint Tests

**Archivo**: [SumaEndpointTests.cs](file:///c:/Cursos/IA/Actividad%20testing/DevSecOpsDemo.Tests/Endpoints/SumaEndpointTests.cs)

**Total de Tests**: 11

#### Casos Exitosos (4 tests)

##### Test 1: `PostSuma_WithValidNumbers_ShouldReturnOk`
Verifica código HTTP 200 con números válidos.

##### Test 2: `PostSuma_WithValidNumbers_ShouldReturnCorrectSum`
Verifica que el resultado de la suma es correcto.

##### Test 3: `PostSuma_WithVariousValidNumbers_ShouldReturnCorrectSum`
**Theory con múltiples casos**:
```csharp
[Theory]
[InlineData(0, 0, 0)]
[InlineData(1, 1, 2)]
[InlineData(-5, 5, 0)]
[InlineData(-10, -20, -30)]
[InlineData(100, 200, 300)]
[InlineData(int.MaxValue, 0, int.MaxValue)]
```
Prueba con 6 combinaciones diferentes de números.

##### Test 4: `PostSuma_ShouldReturnJsonContentType`
Verifica Content-Type correcto.

#### Casos Inválidos (5 tests)

##### Test 5: `PostSuma_WithNullBody_ShouldReturnBadRequest`
```csharp
StringContent? nullContent = null;
var response = await _client.PostAsync(Endpoint, nullContent!);
Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
```

##### Test 6: `PostSuma_WithEmptyBody_ShouldReturnBadRequest`
Envía string vacío.

##### Test 7: `PostSuma_WithInvalidJson_ShouldReturnBadRequest`
Envía JSON malformado: `"{invalid json}"`.

##### Test 8: `PostSuma_WithNullBody_ShouldReturnErrorMessage`
Verifica que el mensaje de error contiene "nulo".

#### Validaciones Adicionales (2 tests)

##### Test 9: `PostSuma_WithLargeNumbers_ShouldHandleOverflow`
```csharp
var request = new SumaRequest(int.MaxValue, 1);
// Resultado: int.MinValue (wrap-around)
```
Documenta comportamiento de overflow de C#.

---

### Matriz de Cobertura

| Endpoint | Funcionalidad | Estado HTTP | Body | Content-Type | Edge Cases |
|----------|---------------|-------------|------|--------------|------------|
| GET /api/health | ✅ | ✅ 200 | ✅ | ✅ | N/A |
| POST /api/suma | ✅ | ✅ 200, 400 | ✅ | ✅ | ✅ Overflow |

**Cobertura Estimada**: ~90%

---

### Ejecución de Pruebas

#### Comandos

```powershell
# Ejecutar todas las pruebas
dotnet test

# Ejecutar con información detallada
dotnet test --verbosity detailed

# Ejecutar solo tests de Health
dotnet test --filter "FullyQualifiedName~HealthEndpointTests"

# Ejecutar con reporte de cobertura
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=cobertura
```

#### Resultados Esperados

```
Pasado!  - Con error:     0, Correctas: 14, Omitidas: 0, Total: 14
```

**Tiempo de ejecución**: < 5 segundos

---

## 📖 Documentación de la API

### OpenAPI/Swagger

#### Configuración

```csharp
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "DevSecOpsDemo API",
        Version = "v1",
        Description = "API Minimal de demostración",
        Contact = new OpenApiContact
        {
            Name = "DevSecOps Team",
            Email = "team@devsecops.demo"
        }
    });
});
```

#### Metadata de Endpoints

```csharp
.WithName("GetHealth")
.WithDescription("Verifica el estado de salud del servicio")
.WithSummary("Health Check")
.WithTags("Health")
.Produces<HealthResponse>(StatusCodes.Status200OK);
```

**Ventajas**:
- ✅ Documentación autogenerada
- ✅ Interfaz interactiva para testing
- ✅ Exportable a Postman, Insomnia
- ✅ Generación de clientes automática

---

### Acceso a Documentación

| Recurso | URL | Descripción |
|---------|-----|-------------|
| Swagger UI | http://localhost:5003/swagger | Interfaz interactiva |
| OpenAPI JSON | http://localhost:5003/swagger/v1/swagger.json | Especificación |
| HTML Docs | http://localhost:5003/ | Documentación personalizada |

---

## ⚙️ Configuración y Deployment

### Variables de Entorno

#### appsettings.json (Producción)

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

#### appsettings.Development.json

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

### Compilación

```powershell
# Restaurar dependencias
dotnet restore

# Compilar proyecto
dotnet build

# Publicar para producción
dotnet publish -c Release -o ./publish
```

### Ejecución

```powershell
# Desarrollo
dotnet run --project DevSecOpsDemo.Api

# Producción
dotnet DevSecOpsDemo.Api.dll
```

### Docker (Futuro)

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["DevSecOpsDemo.Api/DevSecOpsDemo.Api.csproj", "DevSecOpsDemo.Api/"]
RUN dotnet restore "DevSecOpsDemo.Api/DevSecOpsDemo.Api.csproj"
COPY . .
WORKDIR "/src/DevSecOpsDemo.Api"
RUN dotnet build "DevSecOpsDemo.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "DevSecOpsDemo.Api.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "DevSecOpsDemo.Api.dll"]
```

---

## ✅ Mejores Prácticas

### 1. Código Limpio

- ✅ **Nombres descriptivos**: `PostSuma_WithValidNumbers_ShouldReturnOk`
- ✅ **Comentarios XML**: Documentación en modelos
- ✅ **Separación de responsabilidades**: Modelos separados del logic
- ✅ **DRY**: Constantes para endpoints en tests

### 2. Testing

- ✅ **AAA Pattern**: Arrange-Act-Assert consistente
- ✅ **Tests aislados**: Cada test es independiente
- ✅ **Nombres descriptivos**: Indican qué, cómo y resultado esperado
- ✅ **Theory para casos múltiples**: InlineData para parametrización

### 3. API Design

- ✅ **RESTful**: Verbos HTTP apropiados
- ✅ **Códigos de estado semánticos**: 200, 400
- ✅ **JSON como estándar**: Content-Type consistente
- ✅ **Versionado en URL**: Preparado para `/api/v1/`

### 4. Documentación

- ✅ **OpenAPI/Swagger**: Documentación viva
- ✅ **Comentarios XML**: Metadata en código
- ✅ **README/ARQUITECTURA**: Documentación externa
- ✅ **Ejemplos de uso**: En Swagger

### 5. Performance

- ✅ **Minimal API**: Menor overhead
- ✅ **Records**: Estructuras eficientes
- ✅ **Async/Await**: Operaciones no bloqueantes
- ✅ **Stateless**: Sin estado en servidor

---

## 🔒 Seguridad

### Estado Actual

> [!WARNING]
> La API actual **NO tiene autenticación ni autorización**. Es solo para propósitos demostrativos.

### Implementaciones Futuras Recomendadas

#### 1. Autenticación JWT

```csharp
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true
        };
    });
```

#### 2. Rate Limiting

```csharp
builder.Services.AddRateLimiter(options =>
{
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: context.User.Identity?.Name ?? context.Request.Headers.Host.ToString(),
            factory: partition => new FixedWindowRateLimiterOptions
            {
                AutoReplenishment = true,
                PermitLimit = 100,
                QueueLimit = 0,
                Window = TimeSpan.FromMinutes(1)
            }));
});
```

#### 3. CORS

```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        builder => builder
            .WithOrigins("https://example.com")
            .AllowAnyMethod()
            .AllowAnyHeader());
});
```

#### 4. HTTPS Redirection

```csharp
app.UseHttpsRedirection();
app.UseHsts(); // Para producción
```

#### 5. Validación de Input

```csharp
// Usar FluentValidation o Data Annotations
public record SumaRequest(
    [Range(-1000000, 1000000)] int A,
    [Range(-1000000, 1000000)] int B
);
```

---

## 📊 Escalabilidad y Rendimiento

### Análisis de Performance

#### Benchmarks Estimados (Hardware típico)

| Endpoint | Requests/seg | Latencia P50 | Latencia P99 |
|----------|--------------|--------------|--------------|
| GET /api/health | ~50,000 | 2ms | 10ms |
| POST /api/suma | ~30,000 | 3ms | 15ms |

### Estrategias de Escalabilidad

#### Horizontal Scaling

```yaml
# Kubernetes Deployment
apiVersion: apps/v1
kind: Deployment
metadata:
  name: devsecops-api
spec:
  replicas: 3  # Múltiples instancias
  selector:
    matchLabels:
      app: devsecops-api
  template:
    spec:
      containers:
      - name: api
        image: devsecops-api:latest
        resources:
          requests:
            memory: "128Mi"
            cpu: "100m"
          limits:
            memory: "256Mi"
            cpu: "500m"
```

#### Caching

```csharp
// Para endpoints con datos más estáticos
builder.Services.AddResponseCaching();
app.UseResponseCaching();

app.MapGet("/api/health", () => Results.Ok(new HealthResponse("ok")))
    .CacheOutput(policy => policy.Expire(TimeSpan.FromMinutes(5)));
```

#### Load Balancing

```nginx
upstream api_backend {
    server api1.example.com:5003;
    server api2.example.com:5003;
    server api3.example.com:5003;
}

server {
    location /api/ {
        proxy_pass http://api_backend;
    }
}
```

---

## 📈 Monitoreo y Observabilidad

### Logging Estructurado

#### Implementación con Serilog

```csharp
builder.Host.UseSerilog((context, configuration) =>
    configuration
        .ReadFrom.Configuration(context.Configuration)
        .Enrich.FromLogContext()
        .WriteTo.Console()
        .WriteTo.File("logs/api-.txt", rollingInterval: RollingInterval.Day));
```

### Health Checks Avanzados

```csharp
builder.Services.AddHealthChecks()
    .AddCheck("self", () => HealthCheckResult.Healthy())
    .AddCheck("database", () => 
        // Verificar conexión a DB
        HealthCheckResult.Healthy())
    .AddCheck("external_api", () => 
        // Verificar servicios externos
        HealthCheckResult.Healthy());

app.MapHealthChecks("/health/ready");
app.MapHealthChecks("/health/live");
```

### Métricas con OpenTelemetry

```csharp
builder.Services.AddOpenTelemetry()
    .WithMetrics(metrics => metrics
        .AddAspNetCoreInstrumentation()
        .AddHttpClientInstrumentation()
        .AddPrometheusExporter());
```

### Distributed Tracing

```csharp
builder.Services.AddOpenTelemetry()
    .WithTracing(tracing => tracing
        .AddAspNetCoreInstrumentation()
        .AddHttpClientInstrumentation()
        .AddJaegerExporter());
```

---

## 🚀 Roadmap Futuro

### Fase 1: Seguridad y Validación (Próxima)

- [ ] Implementar autenticación JWT
- [ ] Agregar validación con FluentValidation
- [ ] Implementar rate limiting
- [ ] Configurar CORS
- [ ] HTTPS obligatorio

### Fase 2: Persistencia de Datos

- [ ] Integrar Entity Framework Core
- [ ] Agregar base de datos (PostgreSQL/SQL Server)
- [ ] Implementar Repository Pattern
- [ ] Agregar migraciones

### Fase 3: Microservicios

- [ ] Separar en múltiples microservicios
- [ ] Implementar API Gateway
- [ ] Service discovery con Consul
- [ ] Message broker (RabbitMQ/Kafka)

### Fase 4: DevOps Completo

- [ ] CI/CD con GitHub Actions
- [ ] Dockerización
- [ ] Deployment a Kubernetes
- [ ] Infrastructure as Code (Terraform)
- [ ] Monitoreo con Prometheus/Grafana

### Fase 5: Observabilidad Avanzada

- [ ] APM con Application Insights
- [ ] Log aggregation con ELK Stack
- [ ] Distributed tracing con Jaeger
- [ ] Alerting con PagerDuty

### Fase 6: Funcionalidades Adicionales

- [ ] Más operaciones matemáticas (resta, multiplicación, división)
- [ ] Webhooks
- [ ] GraphQL endpoint
- [ ] WebSocket para real-time
- [ ] Bulk operations

---

## 📚 Referencias y Recursos

### Documentación Oficial

- [ASP.NET Core Minimal APIs](https://docs.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis)
- [Swagger/OpenAPI](https://swagger.io/specification/)
- [xUnit Documentation](https://xunit.net/)
- [WebApplicationFactory](https://docs.microsoft.com/en-us/aspnet/core/test/integration-tests)

### Best Practices

- [Microsoft REST API Guidelines](https://github.com/microsoft/api-guidelines)
- [.NET Microservices Architecture](https://docs.microsoft.com/en-us/dotnet/architecture/microservices/)
- [12-Factor App](https://12factor.net/)

### Testing

- [Test-Driven Development](https://martinfowler.com/bliki/TestDrivenDevelopment.html)
- [Testing Pyramid](https://martinfowler.com/articles/practical-test-pyramid.html)

---

## 👥 Contribución y Mantenimiento

### Cómo Contribuir

1. Fork el repositorio
2. Crear una rama: `git checkout -b feature/nueva-funcionalidad`
3. Commit cambios: `git commit -am 'Agregar nueva funcionalidad'`
4. Push a la rama: `git push origin feature/nueva-funcionalidad`
5. Crear Pull Request

### Estándares de Código

- Seguir [Microsoft C# Coding Conventions](https://docs.microsoft.com/en-us/dotnet/csharp/fundamentals/coding-style/coding-conventions)
- Mantener cobertura de tests > 80%
- Documentar todas las APIs públicas con XML comments
- Actualizar ARQUITECTURA.md con cambios significativos

---

## 📄 Licencia

Este proyecto es de código abierto para propósitos educativos y demostrativos.

---

## 📞 Contacto

**Equipo DevSecOps**  
Email: team@devsecops.demo  
Documentación: http://localhost:5003/swagger

---

**Versión del Documento**: 1.0  
**Última Actualización**: 2025-12-11  
**Autor**: DevSecOps Team  
**Estado**: ✅ Actualizado
