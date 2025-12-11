using System.Net;
using System.Net.Http.Json;
using DevSecOpsDemo.Api.Models;
using DevSecOpsDemo.Tests.Infrastructure;

namespace DevSecOpsDemo.Tests.Endpoints;

/// <summary>
/// Pruebas de integración para el endpoint de Health Check
/// </summary>
public class HealthEndpointTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;
    private readonly CustomWebApplicationFactory _factory;

    public HealthEndpointTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetHealth_ShouldReturnOk()
    {
        // Arrange
        var endpoint = "/api/health";

        // Act
        var response = await _client.GetAsync(endpoint);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetHealth_ShouldReturnCorrectStatusInBody()
    {
        // Arrange
        var endpoint = "/api/health";

        // Act
        var response = await _client.GetAsync(endpoint);
        var content = await response.Content.ReadFromJsonAsync<HealthResponse>();

        // Assert
        Assert.NotNull(content);
        Assert.Equal("ok", content.Status);
    }

    [Fact]
    public async Task GetHealth_ShouldReturnJsonContentType()
    {
        // Arrange
        var endpoint = "/api/health";

        // Act
        var response = await _client.GetAsync(endpoint);

        // Assert
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
    }
}
