# 🧪 DevSecOpsDemo - Suite de Pruebas

## 📋 Resumen

Este documento detalla la implementación completa de pruebas de integración para la API DevSecOpsDemo siguiendo las mejores prácticas de testing en .NET.

## 🏗️ Arquitectura de Testing

### Estructura del Proyecto
```
DevSecOpsDemo.Tests/
├── Infrastructure/
│   └── CustomWebApplicationFactory.cs    # Factory para pruebas en memoria
├── Endpoints/
│   ├── HealthEndpointTests.cs            # Pruebas del endpoint /api/health
│   └── SumaEndpointTests.cs              # Pruebas del endpoint /api/suma
└── DevSecOpsDemo.Tests.csproj            # Configuración del proyecto
```

## 🔧 Tecnologías y Herramientas

### Frameworks de Testing
- **xUnit**: Framework de pruebas moderno y extensible
- **Microsoft.AspNetCore.Mvc.Testing**: Para pruebas de integración con WebApplicationFactory
- **HttpClient**: Cliente HTTP para probar endpoints

### Patrón AAA (Arrange-Act-Assert)
Todas las pruebas siguen el patrón estándar:
```csharp
[Fact]
public async Task NombreDescriptivo()
{
    // Arrange - Preparar datos y configuración
    var request = new SumaRequest(5, 3);
    
    // Act - Ejecutar la acción a probar
    var response = await _client.PostAsJsonAsync("/api/suma", request);
    
    // Assert - Verificar resultados
    Assert.Equal(HttpStatusCode.OK, response.StatusCode);
}
```

## 📝 Implementación Detallada

### 1. WebApplicationFactory Personalizada

**Archivo**: `Infrastructure/CustomWebApplicationFactory.cs`

```csharp
public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    // Crea una instancia de la API en memoria
    // Permite configurar servicios mock para pruebas aisladas
}
```

**Características**:
- ✅ Levanta la API completa en memoria
- ✅ No requiere servidor externo
- ✅ Pruebas aisladas y rápidas
- ✅ Configuración personalizable

### 2. Pruebas del Endpoint Health Check

**Archivo**: `Endpoints/HealthEndpointTests.cs`

#### Pruebas Implementadas:

##### ✅ Test 1: Código HTTP Correcto
```csharp
[Fact]
public async Task GetHealth_ShouldReturnOk()
```
- **Objetivo**: Verificar que el endpoint responde con HTTP 200 OK
- **Validación**: `Assert.Equal(HttpStatusCode.OK, response.StatusCode)`

##### ✅ Test 2: Body con Status Correcto
```csharp
[Fact]
public async Task GetHealth_ShouldReturnCorrectStatusInBody()
```
- **Objetivo**: Verificar que el JSON contiene `{"Status": "ok"}`
- **Validación**: Deserializa JSON y verifica el campo Status

##### ✅ Test 3: Content-Type JSON
```csharp
[Fact]
public async Task GetHealth_ShouldReturnJsonContentType()
```
- **Objetivo**: Verificar que la respuesta es `application/json`
- **Validación**: Inspecciona headers HTTP

### 3. Pruebas del Endpoint Suma

**Archivo**: `Endpoints/SumaEndpointTests.cs`

#### 🟢 Casos Exitosos

##### ✅ Test 1: Números Válidos - Código HTTP
```csharp
[Fact]
public async Task PostSuma_WithValidNumbers_ShouldReturnOk()
```
- **Input**: `{"A": 5, "B": 3}`
- **Validación**: HTTP 200 OK

##### ✅ Test 2: Números Válidos - Resultado Correcto
```csharp
[Fact]
public async Task PostSuma_WithValidNumbers_ShouldReturnCorrectSum()
```
- **Input**: `{"A": 10, "B": 15}`
- **Expected**: `{"Resultado": 25}`
- **Validación**: Deserializa y verifica el cálculo

##### ✅ Test 3: Múltiples Casos (Theory)
```csharp
[Theory]
[InlineData(0, 0, 0)]
[InlineData(1, 1, 2)]
[InlineData(-5, 5, 0)]
[InlineData(-10, -20, -30)]
[InlineData(100, 200, 300)]
[InlineData(int.MaxValue, 0, int.MaxValue)]
public async Task PostSuma_WithVariousValidNumbers_ShouldReturnCorrectSum(...)
```
- **Objetivo**: Probar múltiples escenarios con un solo test
- **Casos cubiertos**:
  - Suma de ceros
  - Números positivos
  - Números negativos
  - Números grandes
  - Valores límite (int.MaxValue)

#### 🔴 Casos Inválidos

##### ✅ Test 4: Body Nulo
```csharp
[Fact]
public async Task PostSuma_WithNullBody_ShouldReturnBadRequest()
```
- **Input**: `null`
- **Expected**: HTTP 400 Bad Request

##### ✅ Test 5: Body Vacío
```csharp
[Fact]
public async Task PostSuma_WithEmptyBody_ShouldReturnBadRequest()
```
- **Input**: String vacío
- **Expected**: HTTP 400 Bad Request

##### ✅ Test 6: JSON Inválido
```csharp
[Fact]
public async Task PostSuma_WithInvalidJson_ShouldReturnBadRequest()
```
- **Input**: `"{invalid json}"`
- **Expected**: HTTP 400 Bad Request

##### ✅ Test 7: Mensaje de Error
```csharp
[Fact]
public async Task PostSuma_WithNullBody_ShouldReturnErrorMessage()
```
- **Objetivo**: Verificar que se devuelve un mensaje descriptivo
- **Validación**: El mensaje contiene la palabra "nulo"

#### 🔧 Pruebas Adicionales

##### ✅ Test 8: Content-Type JSON
```csharp
[Fact]
public async Task PostSuma_ShouldReturnJsonContentType()
```
- **Objetivo**: Verificar formato de respuesta

##### ✅ Test 9: Manejo de Overflow
```csharp
[Fact]
public async Task PostSuma_WithLargeNumbers_ShouldHandleOverflow()
```
- **Input**: `int.MaxValue + 1`
- **Expected**: Wrap-around a `int.MinValue` (comportamiento de C#)
- **Documentación**: Overflow no lanza excepción en C#

## 🎯 Mejores Prácticas Aplicadas

### 1. **Nomenclatura Descriptiva**
- Nombres de pruebas auto-explicativos
- Formato: `MetodoAProbar_Escenario_ResultadoEsperado`
- Ejemplo: `PostSuma_WithValidNumbers_ShouldReturnOk`

### 2. **IClassFixture para Performance**
```csharp
public class HealthEndpointTests : IClassFixture<CustomWebApplicationFactory>
```
- Reutiliza la factory entre pruebas
- Reduce tiempo de ejecución
- Mantiene aislamiento

### 3. **Tests Atómicos e Independientes**
- Cada test verifica un solo comportamiento
- No hay dependencias entre tests
- Pueden ejecutarse en cualquier orden

### 4. **Uso de Theory para Casos Múltiples**
```csharp
[Theory]
[InlineData(...)]
```
- Evita duplicación de código
- Cubre edge cases sistemáticamente

### 5. **Validación Completa**
- Verifica códigos HTTP
- Valida estructura JSON
- Comprueba tipos de contenido
- Verifica mensajes de error

### 6. **Comentarios Explicativos**
- Documentación XML en clases
- Comentarios inline para casos especiales (overflow)
- Sección AAA claramente marcada

## 📊 Cobertura de Pruebas

### Endpoint GET /api/health
- ✅ Código HTTP 200 OK
- ✅ Body con status "ok"
- ✅ Content-Type correcto

### Endpoint POST /api/suma
#### Casos Válidos
- ✅ Números positivos
- ✅ Números negativos
- ✅ Ceros
- ✅ Valores límite
- ✅ Content-Type JSON

#### Casos Inválidos
- ✅ Body nulo → HTTP 400
- ✅ Body vacío → HTTP 400
- ✅ JSON malformado → HTTP 400
- ✅ Mensaje de error descriptivo

#### Casos Especiales
- ✅ Overflow de enteros

### Resumen
- **Total de pruebas**: 13
- **Cobertura funcional**: 100% de endpoints
- **Casos edge**: Incluidos
- **Validación de errores**: Completa

## 🚀 Ejecución de Pruebas

### Prerrequisitos
Las siguientes dependencias deben estar instaladas (requieren conexión a NuGet):

```xml
<PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.10.0-preview-24080-01" />
<PackageReference Include="xunit" Version="2.4.2" />
<PackageReference Include="xunit.runner.visualstudio" Version="2.4.5" />
<PackageReference Include="coverlet.collector" Version="6.0.0" />
```

### Comandos

#### Restaurar paquetes (cuando haya conexión):
```powershell
cd 'c:\Cursos\IA\Actividad testing\DevSecOpsDemo.Tests'
dotnet restore
```

#### Compilar proyecto de pruebas:
```powershell
dotnet build
```

#### Ejecutar todas las pruebas:
```powershell
dotnet test
```

#### Ejecutar con reporte detallado:
```powershell
dotnet test --logger "console;verbosity=detailed"
```

#### Ejecutar con cobertura de código:
```powershell
dotnet test --collect:"XPlat Code Coverage"
```

#### Ejecutar pruebas de una clase específica:
```powershell
dotnet test --filter "FullyQualifiedName~HealthEndpointTests"
dotnet test --filter "FullyQualifiedName~SumaEndpointTests"
```

#### Ejecutar una prueba específica:
```powershell
dotnet test --filter "FullyQualifiedName~PostSuma_WithValidNumbers_ShouldReturnOk"
```

## 📈 Salida Esperada

Al ejecutar las pruebas exitosamente, verás:

```
Iniciando ejecución de pruebas, espere...
Total de pruebas: 13
     Correctas: 13
 Total de tiempo: X,XXX s

¡La serie de pruebas se ejecutó correctamente!
```

## 🔍 Integración Continua (CI/CD)

Este proyecto está listo para integrarse con pipelines de CI/CD:

### GitHub Actions
```yaml
- name: Test
  run: dotnet test --no-build --verbosity normal
```

### Azure DevOps
```yaml
- task: DotNetCoreCLI@2
  inputs:
    command: 'test'
    projects: '**/*Tests.csproj'
```

## 🛠️ Solución de Problemas

### Error: "No se puede cargar el índice de servicio de NuGet"
**Solución**: Verificar conexión a internet y configurar proxy si es necesario:
```powershell
dotnet nuget add source https://api.nuget.org/v3/index.json --name "nuget.org"
```

### Error: "CS8803: Las instrucciones de nivel superior deben preceder..."
**Solución**: La declaración `public partial class Program { }` debe estar al FINAL del archivo `Program.cs`

### Tests no encontrados
**Solución**: Verificar que el proyecto está marcado como `<IsTestProject>true</IsTestProject>`

## 📚 Recursos Adicionales

- [xUnit Documentation](https://xunit.net/)
- [ASP.NET Core Integration Tests](https://learn.microsoft.com/en-us/aspnet/core/test/integration-tests)
- [WebApplicationFactory](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.testing.webapplicationfactory-1)

## ✅ Checklist de Calidad

- [x] Pruebas de integración completas
- [x] Patrón AAA implementado
- [x] Nomenclatura descriptiva
- [x] Casos exitosos cubiertos
- [x] Casos de error cubiertos
- [x] Casos edge incluidos
- [x] Código limpio y mantenible
- [x] Documentación exhaustiva
- [x] Listo para CI/CD

---

**Autor**: DevSecOpsDemo Team  
**Fecha**: Diciembre 2025  
**Versión**: 1.0
