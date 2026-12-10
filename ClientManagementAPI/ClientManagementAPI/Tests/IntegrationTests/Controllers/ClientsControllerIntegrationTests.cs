using ClientManagementAPI.Data;
using ClientManagementAPI.DTO.ClientDTO;
using ClientManagementAPI.Model;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using System.Net;
using Xunit;

public class ClientsControllerIntegrationTests :
  IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public ClientsControllerIntegrationTests(
        CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();

        using var scope = _factory.Services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        context.Database.EnsureCreated();
    }

private async Task SeedDatabase()
    {
        using var scope = _factory.Services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        context.Clients.AddRange(
            new Client
            {
                Id = 1,
                FullName = "Ivan Petrenko",
                Email = "ivan@gmail.com",
                Phone = "123456789"
            },
            new Client
            {
                Id = 2,
                FullName = "Anna Kovalenko",
                Email = "anna@gmail.com",
                Phone = "987654321"
            }
        );

        await context.SaveChangesAsync();
    }

    private async Task ResetDatabase()
    {
        using var scope = _factory.Services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        await context.Database.EnsureDeletedAsync(); 
        await context.Database.MigrateAsync();
    }

    [Fact]
    public async Task Database_Migrations_AreApplied()
    {
        // Arrange
        await _factory.InitializeDatabaseAsync();

        // Act
        using var scope = _factory.Services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        var migrations = await context.Database
            .GetAppliedMigrationsAsync();

        // Assert
        Assert.NotEmpty(migrations);
    }
     

    [Fact]
    public async Task GetClients_ReturnsClientList()
    {
        // Arrange
        await ResetDatabase();
        await SeedDatabase();

        // Act
        var response = await _client.GetAsync("/api/clients");

        var clients = await response.Content
            .ReadFromJsonAsync<List<ClientResponseDto>>();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        Assert.NotNull(clients);

        Assert.Equal(2, clients.Count);
    }

    [Fact]
    public async Task GetClient_ExistingId_ReturnsClient()
    {
        // Arrange
        await ResetDatabase();
        await SeedDatabase();

        // Act
        var response = await _client.GetAsync("/api/clients/1");

        var client = await response.Content
            .ReadFromJsonAsync<ClientResponseDto>();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        Assert.NotNull(client);

        Assert.Equal("Ivan Petrenko", client.FullName);

        Assert.Equal("ivan@gmail.com", client.Email);
    }

    [Fact]
    public async Task GetClient_NonExistingId_ReturnsNotFound()
    {
        // Arrange
        await ResetDatabase();

        // Act
        var response = await _client.GetAsync("/api/clients/999");

        // Assert
        Assert.Equal(
            HttpStatusCode.NotFound,
            response.StatusCode
        );
    }

    [Fact]
    public async Task CreateClient_ValidData_ReturnsCreated()
    {
        // Arrange
        await ResetDatabase();

        var newClient = new ClientCreateDto
        {
            FullName = "Petro Ivanov",
            Email = "petro@gmail.com",
            Phone = "111222333"
        };

        // Act
        var response = await _client.PostAsJsonAsync(
            "/api/clients",
            newClient
        );

        var createdClient = await response.Content
            .ReadFromJsonAsync<ClientResponseDto>();

        // Assert
        Assert.Equal(
            HttpStatusCode.Created,
            response.StatusCode
        );

        Assert.NotNull(createdClient);

        Assert.Equal("Petro Ivanov", createdClient.FullName);

        Assert.Equal("petro@gmail.com", createdClient.Email);
    }

    [Fact]
    public async Task UpdateClient_ExistingId_ReturnsNoContent()
    {
        // Arrange
        await ResetDatabase();
        await SeedDatabase();

        var updateDto = new ClientUpdateDto
        {
            FullName = "Ivan Petrenko Updated",
            Email = "ivan.updated@gmail.com",
            Phone = "555666777"
        };

        // Act
        var response = await _client.PutAsJsonAsync(
            "/api/clients/1",
            updateDto
        );

        // Assert
        Assert.Equal(
            HttpStatusCode.NoContent,
            response.StatusCode
        );

        using var scope = _factory.Services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        var updatedClient = await context.Clients
            .FirstOrDefaultAsync(c => c.Id == 1);

        Assert.NotNull(updatedClient);

        Assert.Equal(
            "Ivan Petrenko Updated",
            updatedClient.FullName
        );
    }

    [Fact]
    public async Task DeleteClient_ExistingId_ReturnsNoContent()
    {
        // Arrange
        await ResetDatabase();
        await SeedDatabase();

        // Act
        var response = await _client.DeleteAsync("/api/clients/1");

        // Assert
        Assert.Equal(
            HttpStatusCode.NoContent,
            response.StatusCode
        );

        using var scope = _factory.Services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        var deletedClient = await context.Clients
            .FindAsync(1);

        Assert.Null(deletedClient);
    }

    [Fact]
    public async Task DeleteClient_NonExistingId_ReturnsNotFound()
    {
        // Arrange
        await ResetDatabase();

        // Act
        var response = await _client.DeleteAsync("/api/clients/999");

        // Assert
        Assert.Equal(
            HttpStatusCode.NotFound,
            response.StatusCode
        );
    }


}

