using ClientManagementAPI.Controllers;
using ClientManagementAPI.DTO.ClientDTO;
using ClientManagementAPI.Services;
using ClientManagementAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace ClientManagementAPI.Tests.Controllers
{
    public class ClientsControllerTests
    {
        private readonly Mock<IClientsService> _mockService;
        private readonly Mock<ILogger<ClientsController>> _mockLogger;

        private readonly ClientsController _controller;
        public ClientsControllerTests()
        {
            _mockService = new Mock<IClientsService>();

            _controller = new ClientsController(
                _mockService.Object,
                _mockLogger.Object
            );
        }

        [Fact]
        public async Task GetById_WhenClientExists_ReturnsOk()
        {
            // Arrange
            var client = new ClientResponseDto
            {
                Id = 1,
                FullName = "Ivan Petrenko",
                Email = "ivan@example.com"
            };

            _mockService
                .Setup(s => s.GetByIdAsync(1))
                .ReturnsAsync(client);

            // Act
            var result = await _controller.GetById(1);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);

            var returnedClient = Assert.IsType<ClientResponseDto>(
                okResult.Value
            );

            Assert.Equal(200, okResult.StatusCode);
        }

        [Fact]
        public async Task GetById_WhenClientDoesNotExist_ReturnsNotFound()
        {
            // Arrange
            _mockService
                .Setup(s => s.GetByIdAsync(100))
                .ReturnsAsync((ClientResponseDto?)null);

            // Act
            var result = await _controller.GetById(100);

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Create_WhenDataIsValid_ReturnsCreated()
        {
            // Arrange
            var dto = new ClientCreateDto
            {
                FullName = "Ivan Petrenko",
                Email = "ivan@example.com",
                Phone = "123456789"
            };

            var createdClient = new ClientResponseDto
            {
                Id = 1,
                FullName = dto.FullName,
                Email = dto.Email
            };

            _mockService
                .Setup(s => s.CreateAsync(dto))
                .ReturnsAsync(createdClient);

            // Act
            var result = await _controller.Create(dto);

            // Assert
            var createdResult = Assert.IsType<CreatedAtActionResult>(result);

            Assert.Equal(nameof(ClientsController.GetById), createdResult.ActionName);

            Assert.Equal(201, createdResult.StatusCode);

            Assert.Equal(1, createdResult.RouteValues!["id"]);
        }

        [Fact]
        public async Task Delete_WhenClientExists_ReturnsNoContent()
        {
            // Arrange
            _mockService
                .Setup(s => s.DeleteAsync(1))
                .Returns(Task.CompletedTask);

            // Act
            var result = await _controller.Delete(1);

            // Assert
            Assert.IsType<NoContentResult>(result);

            _mockService.Verify(
                s => s.DeleteAsync(1),
                Times.Once
            );
        }
    }
}