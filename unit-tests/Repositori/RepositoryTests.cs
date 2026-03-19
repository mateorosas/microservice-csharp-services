using Microsoft.EntityFrameworkCore;
using Moq;
using Moq.EntityFrameworkCore;
using template_data_net9.Data;
using template_data_net9.Models.Entities;

namespace unit_tests.Repositori
{
    public class RepositoryTests
    {
        private readonly Mock<ContextMain> _mockContext;
        private readonly Repository _repository;

        public RepositoryTests()
        {
            _mockContext = new Mock<ContextMain>(new DbContextOptions<ContextMain>());
            _repository = new Repository(_mockContext.Object);
        }

        [Fact]
        public async Task GetDataAsync_ReturnsListOfInfoTabla()
        {
            // Arrange
            var data = new List<InfoTabla>
            {
                new InfoTabla { Id = 1, Nombre = "Nombre1", Apellidos = "Apellidos1", Telefono = "123456789" },
                new InfoTabla { Id = 2, Nombre = "Nombre2", Apellidos = "Apellidos2", Telefono = "987654321" }
            };

            _mockContext.Setup(c => c.InfoTablas).ReturnsDbSet(data);

            // Act
            var result = await _repository.GetDataAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
            Assert.Equal("Nombre1", result[0].Nombre);
            Assert.Equal("Nombre2", result[1].Nombre);
        }

        [Fact]
        public async Task GetDataByIdAsync_ReturnsInfoTabla_WhenIdExists()
        {
            // Arrange
            var data = new List<InfoTabla>
            {
                new InfoTabla { Id = 1, Nombre = "Nombre1", Apellidos = "Apellidos1", Telefono = "123456789" },
                new InfoTabla { Id = 2, Nombre = "Nombre2", Apellidos = "Apellidos2", Telefono = "987654321" }
            };

            _mockContext.Setup(c => c.InfoTablas).ReturnsDbSet(data);

            // Act
            var result = await _repository.GetDataByIdAsync(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("Nombre1", result.Nombre);
        }

        [Fact]
        public async Task GetDataByIdAsync_ReturnsNull_WhenIdDoesNotExist()
        {
            // Arrange
            var data = new List<InfoTabla>
            {
                new InfoTabla { Id = 1, Nombre = "Nombre1", Apellidos = "Apellidos1", Telefono = "123456789" },
                new InfoTabla { Id = 2, Nombre = "Nombre2", Apellidos = "Apellidos2", Telefono = "987654321" }
            };

            _mockContext.Setup(c => c.InfoTablas).ReturnsDbSet(data);

            // Act
            var result = await _repository.GetDataByIdAsync(3);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task AddDataAsync_ReturnsTrue_WhenDataIsAdded()
        {
            // Arrange
            var data = new InfoTabla { Id = 1, Nombre = "Nombre1", Apellidos = "Apellidos1", Telefono = "123456789" };

            _mockContext.Setup(c => c.InfoTablas.AddAsync(data, default)).ReturnsAsync(new Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<InfoTabla>(null!));
            _mockContext.Setup(c => c.SaveChangesAsync(default)).ReturnsAsync(1);

            // Act
            var result = await _repository.AddDataAsync(data);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task AddDataAsync_ReturnsFalse_WhenDataIsNotAdded()
        {
            // Arrange
            var data = new InfoTabla { Id = 1, Nombre = "Nombre1", Apellidos = "Apellidos1", Telefono = "123456789" };

            _mockContext.Setup(c => c.InfoTablas.AddAsync(data, default)).ReturnsAsync(new Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<InfoTabla>(null!));
            _mockContext.Setup(c => c.SaveChangesAsync(default)).ReturnsAsync(0);

            // Act
            var result = await _repository.AddDataAsync(data);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task UpdatetDataAsync_ReturnsTrue_WhenDataIsUpdated()
        {
            // Arrange
            var data = new List<InfoTabla>
            {
                new InfoTabla { Id = 1, Nombre = "Nombre1", Apellidos = "Apellidos1", Telefono = "123456789" }
            };

            var updatedData = new InfoTabla { Id = 1, Nombre = "NombreActualizado", Apellidos = "ApellidosActualizados", Telefono = "987654321" };

            _mockContext.Setup(c => c.InfoTablas).ReturnsDbSet(data);
            _mockContext.Setup(c => c.SaveChangesAsync(default)).ReturnsAsync(1);

            // Act
            var result = await _repository.UpdatetDataAsync(updatedData);

            // Assert
            Assert.True(result);
            Assert.Equal("NombreActualizado", data[0].Nombre);
            Assert.Equal("ApellidosActualizados", data[0].Apellidos);
            Assert.Equal("987654321", data[0].Telefono);
        }

        [Fact]
        public async Task UpdatetDataAsync_ReturnsFalse_WhenDataDoesNotExist()
        {
            // Arrange
            var data = new List<InfoTabla>
            {
                new InfoTabla { Id = 1, Nombre = "Nombre1", Apellidos = "Apellidos1", Telefono = "123456789" }
            };

            var updatedData = new InfoTabla { Id = 2, Nombre = "NombreActualizado", Apellidos = "ApellidosActualizados", Telefono = "987654321" };

            _mockContext.Setup(c => c.InfoTablas).ReturnsDbSet(data);
            _mockContext.Setup(c => c.SaveChangesAsync(default)).ReturnsAsync(0);

            // Act
            var result = await _repository.UpdatetDataAsync(updatedData);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task DeletetDataAsync_ReturnsTrue_WhenDataIsDeleted()
        {
            // Arrange
            var data = new List<InfoTabla>
            {
                new InfoTabla { Id = 1, Nombre = "Nombre1", Apellidos = "Apellidos1", Telefono = "123456789" }
            };

            _mockContext.Setup(c => c.InfoTablas).ReturnsDbSet(data);
            _mockContext.Setup(c => c.SaveChangesAsync(default)).ReturnsAsync(1);

            // Act
            var result = await _repository.DeletetDataAsync(1);

            // Assert
            Assert.True(result);
            _mockContext.Verify(c => c.InfoTablas.Remove(It.IsAny<InfoTabla>()), Times.Once);
        }

        [Fact]
        public async Task DeletetDataAsync_ReturnsFalse_WhenDataDoesNotExist()
        {
            // Arrange
            var data = new List<InfoTabla>
            {
                new InfoTabla { Id = 1, Nombre = "Nombre1", Apellidos = "Apellidos1", Telefono = "123456789" }
            };

            _mockContext.Setup(c => c.InfoTablas).ReturnsDbSet(data);
            _mockContext.Setup(c => c.SaveChangesAsync(default)).ReturnsAsync(0);

            // Act
            var result = await _repository.DeletetDataAsync(2);

            // Assert
            Assert.False(result);
            _mockContext.Verify(c => c.InfoTablas.Remove(It.IsAny<InfoTabla>()), Times.Never);
        }
    }
}