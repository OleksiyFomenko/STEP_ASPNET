using AutoMapper;
using ClientManagementAPI.DTO.ClientDTO;
using ClientManagementAPI.Model;
using ClientManagementAPI.Repository.Interfaces;
using ClientManagementAPI.Services;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace ClientManagementAPI.Tests.Services
{
    public class ClientsServiceTests
    {
        private readonly Mock<IClientsRepository> _mockRepository;
        private readonly Mock<IMapper> _mockMapper;
        private readonly Mock<ILogger<ClientsService>> _mockLogger;

        private readonly ClientsService _service;

        public ClientsServiceTests()
        {
            _mockRepository = new Mock<IClientsRepository>();

            _mockMapper = new Mock<IMapper>();

            _service = new ClientsService(
                _mockRepository.Object,
                _mockMapper.Object,
                _mockLogger.Object
            );
        }

        [Fact]
        public async Task GetByIdAsync_WhenClientExists_ReturnsClient()
        {
            // Arrange
            var client = new Client
            {
                Id = 1,
                FullName = "Ivan Petrenko",
                Email = "ivan@example.com"
            };

            var expectedDto = new ClientResponseDto
            {
                FullName = "Ivan Petrenko",
                Email = "ivan@example.com"
            };

            _mockRepository
                .Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(client);

            _mockMapper
                .Setup(m => m.Map<ClientResponseDto>(client))
                .Returns(expectedDto);

            // Act
            var result = await _service.GetByIdAsync(1);

            // Assert
            Assert.NotNull(result);

            Assert.Equal("Ivan Petrenko", result.FullName);

            Assert.Equal("ivan@example.com", result.Email);

            _mockRepository.Verify(
                r => r.GetByIdAsync(1),
                Times.Once
            );
        }

        [Fact]
        public async Task GetByIdAsync_WhenClientDoesNotExist_ReturnsNull()
        {
            // Arrange
            _mockRepository
                .Setup(r => r.GetByIdAsync(100))
                .ReturnsAsync((Client?)null);

            // Act
            var result = await _service.GetByIdAsync(100);

            // Assert
            Assert.Null(result);

            _mockMapper.Verify(
                m => m.Map<ClientResponseDto>(
                    It.IsAny<Client>()
                ),
                Times.Never
            );
        }
        [Fact]
        public async Task CreateAsync_WhenDataIsValid_CreatesClient()
        {
            // Arrange
            var dto = new ClientCreateDto
            {
                FullName = "Ivan Petrenko",
                Email = "ivan@example.com",
                Phone = "123456789"
            };

            var client = new Client
            {
                FullName = dto.FullName,
                Email = dto.Email,
                Phone = dto.Phone
            };

            var expectedDto = new ClientResponseDto
            {
                FullName = dto.FullName,
                Email = dto.Email
            };

            _mockRepository
                .Setup(r => r.GetByEmailAsync(dto.Email))
                .ReturnsAsync((Client?)null);

            _mockMapper
                .Setup(m => m.Map<Client>(dto))
                .Returns(client);

            _mockRepository
                .Setup(r => r.AddAsync(client))
                .Returns(Task.CompletedTask);

            _mockRepository
                .Setup(r => r.SaveChangesAsync())
                .Returns(Task.CompletedTask);

            _mockMapper
                .Setup(m => m.Map<ClientResponseDto>(client))
                .Returns(expectedDto);

            // Act
            var result = await _service.CreateAsync(dto);

            // Assert
            Assert.NotNull(result);

            Assert.Equal(dto.FullName, result.FullName);

            Assert.Equal(dto.Email, result.Email);

            Assert.NotEqual(default, client.RegistrationDate);

            _mockRepository.Verify(
                r => r.GetByEmailAsync(dto.Email),
                Times.Once
            );

            _mockRepository.Verify(
                r => r.AddAsync(client),
                Times.Once
            );

            _mockRepository.Verify(
                r => r.SaveChangesAsync(),
                Times.Once
            );
        }

        [Fact]
        public async Task CreateAsync_WhenEmailAlreadyExists_ThrowsException()
        {
            // Arrange
            var dto = new ClientCreateDto
            {
                FullName = "Ivan Petrenko",
                Email = "ivan@example.com",
                Phone = "123456789"
            };

            var existingClient = new Client
            {
                Id = 1,
                Email = "ivan@example.com"
            };

            _mockRepository
                .Setup(r => r.GetByEmailAsync(dto.Email))
                .ReturnsAsync(existingClient);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.CreateAsync(dto)
            );

            _mockRepository.Verify(
                r => r.AddAsync(It.IsAny<Client>()),
                Times.Never
            );

            _mockRepository.Verify(
                r => r.SaveChangesAsync(),
                Times.Never
            );
        }

        [Fact]
        public async Task DeleteAsync_WhenClientExists_DeletesClient()
        {
            // Arrange
            var client = new Client
            {
                Id = 1,
                FullName = "Ivan Petrenko"
            };

            _mockRepository
                .Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(client);

            _mockRepository
                .Setup(r => r.DeleteAsync(client))
                .Returns(Task.CompletedTask);

            _mockRepository
                .Setup(r => r.SaveChangesAsync())
                .Returns(Task.CompletedTask);

            // Act
            await _service.DeleteAsync(1);

            // Assert
            _mockRepository.Verify(
                r => r.GetByIdAsync(1),
                Times.Once
            );

            _mockRepository.Verify(
                r => r.DeleteAsync(client),
                Times.Once
            );

            _mockRepository.Verify(
                r => r.SaveChangesAsync(),
                Times.Once
            );
        }

        [Fact]
        public async Task DeleteAsync_WhenClientDoesNotExist_ThrowsException()
        {
            // Arrange
            _mockRepository
                .Setup(r => r.GetByIdAsync(100))
                .ReturnsAsync((Client?)null);

            // Act & Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(
                () => _service.DeleteAsync(100)
            );

            _mockRepository.Verify(
                r => r.DeleteAsync(It.IsAny<Client>()),
                Times.Never
            );

            _mockRepository.Verify(
                r => r.SaveChangesAsync(),
                Times.Never
            );
        }
                
    }
}
