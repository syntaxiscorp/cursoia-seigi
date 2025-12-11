using Microsoft.AspNetCore.Mvc.Testing;

namespace DevSecOpsDemo.Tests.Infrastructure;

/// <summary>
/// Factory personalizada para crear instancias de la aplicación en memoria para pruebas
/// </summary>
public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    // Aquí se pueden configurar servicios personalizados para las pruebas
    // Por ahora, usamos la configuración por defecto
}
