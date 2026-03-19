using Moq;
using template_data_net9.Application;
using template_data_net9.Data.Contracts;
using template_data_net9.Models.Entities;

namespace unit_tests.Application
{
    public class HandlerTests
    {
        private readonly Mock<IRepository> _repositoryMock;
        private readonly Handler _handler;

        public HandlerTests()
        {
            _repositoryMock = new Mock<IRepository>();
            _handler = new Handler(_repositoryMock.Object);
        }

        [Fact]
        public async Task GetDataAsync_ReturnsSuccessResult_WhenDataExists()
        {
            // Arrange
            var data = new List<InfoTabla>
            {
                new InfoTabla { Id = 1, Nombre = "Nombre1", Apellidos = "Apellidos1", Telefono = "123456789" },
                new InfoTabla { Id = 2, Nombre = "Nombre2", Apellidos = "Apellidos2", Telefono = "987654321" }
            };

            _repositoryMock.Setup(repo => repo.GetDataAsync()).ReturnsAsync(data);

            // Act
            var result = await _handler.GetDataAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Succes", result.Message);
            Assert.Equal(data, result.Values);
        }

        [Fact]
        public async Task GetDataAsync_ReturnsEmptyList_WhenNoDataExists()
        {
            // Arrange
            var data = new List<InfoTabla>();

            _repositoryMock.Setup(repo => repo.GetDataAsync()).ReturnsAsync(data);

            // Act
            var result = await _handler.GetDataAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Succes", result.Message);
            Assert.Equal(data, result.Values);
        }

        [Fact]
        public async Task GetDataByIdAsync_ReturnsErrorResult_WhenIdIsInvalid()
        {
            // Act
            var result = await _handler.GetDataByIdAsync(0);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Id no valido", result.Message);
            Assert.Null(result.Values);
        }

        [Fact]
        public async Task GetDataByIdAsync_ReturnsErrorResult_WhenDataNotFound()
        {
            // Arrange
            _repositoryMock.Setup(repo => repo.GetDataByIdAsync(It.IsAny<int>())).ReturnsAsync((InfoTabla)null!);

            // Act
            var result = await _handler.GetDataByIdAsync(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("No se encontró información", result.Message);
            Assert.Null(result.Values);
        }

        [Fact]
        public async Task GetDataByIdAsync_ReturnsSuccessResult_WhenDataFound()
        {
            // Arrange
            var data = new InfoTabla { Id = 1, Nombre = "Nombre1", Apellidos = "Apellidos1", Telefono = "123456789" };
            _repositoryMock.Setup(repo => repo.GetDataByIdAsync(It.IsAny<int>())).ReturnsAsync(data);

            // Act
            var result = await _handler.GetDataByIdAsync(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Succes", result.Message);
            Assert.Equal(data, result.Values);
        }

        [Fact]
        public async Task AddDataAsync_ReturnsErrorResult_WhenDataNotSaved()
        {
            // Arrange
            var data = new InfoTabla { Id = 1, Nombre = "Nombre1", Apellidos = "Apellidos1", Telefono = "123456789" };
            _repositoryMock.Setup(repo => repo.AddDataAsync(data)).ReturnsAsync(false);

            // Act
            var result = await _handler.AddDataAsync(data);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("No se guardaron los datos", result.Message);
            Assert.False(result.Values);
        }

        [Fact]
        public async Task AddDataAsync_ReturnsSuccessResult_WhenDataSaved()
        {
            // Arrange
            var data = new InfoTabla { Id = 1, Nombre = "Nombre1", Apellidos = "Apellidos1", Telefono = "123456789" };
            _repositoryMock.Setup(repo => repo.AddDataAsync(data)).ReturnsAsync(true);

            // Act
            var result = await _handler.AddDataAsync(data);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Succes", result.Message);
            Assert.True(result.Values);
        }

        [Fact]
        public async Task UpdatetDataAsync_ReturnsErrorResult_WhenDataNotUpdated()
        {
            // Arrange
            var data = new InfoTabla { Id = 1, Nombre = "Nombre1", Apellidos = "Apellidos1", Telefono = "123456789" };
            _repositoryMock.Setup(repo => repo.UpdatetDataAsync(data)).ReturnsAsync(false);

            // Act
            var result = await _handler.UpdatetDataAsync(data);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("No se actualizaron los datos", result.Message);
            Assert.False(result.Values);
        }

        [Fact]
        public async Task UpdatetDataAsync_ReturnsSuccessResult_WhenDataUpdated()
        {
            // Arrange
            var data = new InfoTabla { Id = 1, Nombre = "Nombre1", Apellidos = "Apellidos1", Telefono = "123456789" };
            _repositoryMock.Setup(repo => repo.UpdatetDataAsync(data)).ReturnsAsync(true);

            // Act
            var result = await _handler.UpdatetDataAsync(data);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Succes", result.Message);
            Assert.True(result.Values);
        }

        [Fact]
        public async Task DeletetDataAsync_ReturnsErrorResult_WhenIdIsInvalid()
        {
            // Act
            var result = await _handler.DeletetDataAsync(0);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Id no valido", result.Message);
            Assert.False(result.Values);
        }

        [Fact]
        public async Task DeletetDataAsync_ReturnsErrorResult_WhenDataNotDeleted()
        {
            // Arrange
            _repositoryMock.Setup(repo => repo.DeletetDataAsync(It.IsAny<int>())).ReturnsAsync(false);

            // Act
            var result = await _handler.DeletetDataAsync(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("No se eliminaron los datos", result.Message);
            Assert.False(result.Values);
        }

        [Fact]
        public async Task DeletetDataAsync_ReturnsSuccessResult_WhenDataDeleted()
        {
            // Arrange
            _repositoryMock.Setup(repo => repo.DeletetDataAsync(It.IsAny<int>())).ReturnsAsync(true);

            // Act
            var result = await _handler.DeletetDataAsync(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Succes", result.Message);
            Assert.True(result.Values);
        }
    }
}
