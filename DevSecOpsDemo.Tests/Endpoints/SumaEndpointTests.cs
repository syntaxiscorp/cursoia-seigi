using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using DevSecOpsDemo.Api.Models;
using DevSecOpsDemo.Tests.Infrastructure;

namespace DevSecOpsDemo.Tests.Endpoints;

/// <summary>
/// Pruebas de integración para el endpoint de Suma
/// </summary>
public class SumaEndpointTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;
    private readonly CustomWebApplicationFactory _factory;
    private const string Endpoint = "/api/suma";

    public SumaEndpointTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    #region Casos Exitosos

    [Fact]
    public async Task PostSuma_WithValidNumbers_ShouldReturnOk()
    {
        // Arrange
        var request = new SumaRequest(5, 3);

        // Act
        var response = await _client.PostAsJsonAsync(Endpoint, request);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task PostSuma_WithValidNumbers_ShouldReturnCorrectSum()
    {
        // Arrange
        var request = new SumaRequest(10, 15);
        var expectedResult = 25;

        // Act
        var response = await _client.PostAsJsonAsync(Endpoint, request);
        var content = await response.Content.ReadFromJsonAsync<SumaResponse>();

        // Assert
        Assert.NotNull(content);
        Assert.Equal(expectedResult, content.Resultado);
    }

    [Theory]
    [InlineData(0, 0, 0)]
    [InlineData(1, 1, 2)]
    [InlineData(-5, 5, 0)]
    [InlineData(-10, -20, -30)]
    [InlineData(100, 200, 300)]
    [InlineData(int.MaxValue, 0, int.MaxValue)]
    public async Task PostSuma_WithVariousValidNumbers_ShouldReturnCorrectSum(int a, int b, int expected)
    {
        // Arrange
        var request = new SumaRequest(a, b);

        // Act
        var response = await _client.PostAsJsonAsync(Endpoint, request);
        var content = await response.Content.ReadFromJsonAsync<SumaResponse>();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(content);
        Assert.Equal(expected, content.Resultado);
    }

    #endregion

    #region Casos Inválidos

    [Fact]
    public async Task PostSuma_WithNullBody_ShouldReturnBadRequest()
    {
        // Arrange
        StringContent? nullContent = null;

        // Act
        var response = await _client.PostAsync(Endpoint, nullContent!);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task PostSuma_WithEmptyBody_ShouldReturnBadRequest()
    {
        // Arrange
        var emptyContent = new StringContent(string.Empty, Encoding.UTF8, "application/json");

        // Act
        var response = await _client.PostAsync(Endpoint, emptyContent);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task PostSuma_WithInvalidJson_ShouldReturnBadRequest()
    {
        // Arrange
        var invalidJson = new StringContent("{invalid json}", Encoding.UTF8, "application/json");

        // Act
        var response = await _client.PostAsync(Endpoint, invalidJson);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task PostSuma_WithNullBody_ShouldReturnErrorMessage()
    {
        // Arrange
        StringContent? nullContent = null;

        // Act
        var response = await _client.PostAsync(Endpoint, nullContent!);
        var content = await response.Content.ReadFromJsonAsync<ErrorResponse>();

        // Assert
        Assert.NotNull(content);
        Assert.NotNull(content.Mensaje);
        Assert.NotEmpty(content.Mensaje);
        Assert.Contains("nulo", content.Mensaje);
    }

    #endregion

    #region Pruebas de Validación Adicionales

    [Fact]
    public async Task PostSuma_ShouldReturnJsonContentType()
    {
        // Arrange
        var request = new SumaRequest(1, 2);

        // Act
        var response = await _client.PostAsJsonAsync(Endpoint, request);

        // Assert
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task PostSuma_WithLargeNumbers_ShouldHandleOverflow()
    {
        // Arrange
        var request = new SumaRequest(int.MaxValue, 1);

        // Act
        var response = await _client.PostAsJsonAsync(Endpoint, request);
        var content = await response.Content.ReadFromJsonAsync<SumaResponse>();

        // Assert
        // En C#, el overflow de int resulta en un número negativo sin excepción (wrap-around)
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(content);
        // El resultado será int.MinValue debido al overflow
        Assert.Equal(int.MinValue, content.Resultado);
    }

    #endregion
}
