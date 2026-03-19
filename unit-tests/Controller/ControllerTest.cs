using Microsoft.AspNetCore.Mvc;
using Moq;
using template_data_net9.Application.Contracts;
using template_data_net9.Business.Contracts;
using template_data_net9.Controllers;
using template_data_net9.Models.Entities;
using template_data_net9.Utilities;

namespace unit_tests.Controller
{
    public class ControllerTest
    {
        private readonly Mock<IHandler> _handlerMock;
        private readonly LogicController _controller;
        private readonly Mock<IBusinessLogic> _BusinessLogic;

        public ControllerTest()
        {
            _handlerMock = new Mock<IHandler>();
            _BusinessLogic = new Mock<IBusinessLogic>();
            _controller = new LogicController(_handlerMock.Object, _BusinessLogic.Object);
        }

        [Fact]
        public async Task GetDataAsync_ReturnsOkResult_WhenDataIsRetrieved()
        {
            // Arrange
            var data = new List<InfoTabla> { new InfoTabla { Id = 1, Nombre = "Nombre1", Apellidos = "Apellidos1", Telefono = "123456789" } };
            var resultData = new Result<List<InfoTabla>> { Values = data, Error = 0, Message = "Succes" };
            _handlerMock.Setup(handler => handler.GetDataAsync()).ReturnsAsync(resultData);

            // Act
            var result = await _controller.GetDataAsync();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<Result<List<InfoTabla>>>(okResult.Value);
            Assert.Equal(resultData, returnValue);
        }

        [Fact]
        public async Task GetDataAsync_ReturnsBadRequest_WhenErrorOccurs()
        {
            // Arrange
            var resultData = new Result<List<InfoTabla>> { Values = null, Error = 2, Message = "Error" };
            _handlerMock.Setup(handler => handler.GetDataAsync()).ReturnsAsync(resultData);

            // Act
            var result = await _controller.GetDataAsync();

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var returnValue = Assert.IsType<Result<List<InfoTabla>>>(badRequestResult.Value);
            Assert.Equal(resultData, returnValue);
        }

        [Fact]
        public async Task GetDataByIdAsync_ReturnsOkResult_WhenDataIsRetrieved()
        {
            // Arrange
            var data = new InfoTabla { Id = 1, Nombre = "Nombre1", Apellidos = "Apellidos1", Telefono = "123456789" };
            var resultData = new Result<InfoTabla> { Values = data, Error = 0, Message = "Succes" };
            _handlerMock.Setup(handler => handler.GetDataByIdAsync(It.IsAny<int>())).ReturnsAsync(resultData);

            // Act
            var result = await _controller.GetDataByIdAsync(1);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<Result<InfoTabla>>(okResult.Value);
            Assert.Equal(resultData, returnValue);
        }

        [Fact]
        public async Task GetDataByIdAsync_ReturnsBadRequest_WhenErrorOccurs()
        {
            // Arrange
            var resultData = new Result<InfoTabla> { Values = null, Error = 2, Message = "Error" };
            _handlerMock.Setup(handler => handler.GetDataByIdAsync(It.IsAny<int>())).ReturnsAsync(resultData);

            // Act
            var result = await _controller.GetDataByIdAsync(1);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var returnValue = Assert.IsType<Result<InfoTabla>>(badRequestResult.Value);
            Assert.Equal(resultData, returnValue);
        }

        [Fact]
        public async Task AddDataAsync_ReturnsOkResult_WhenDataIsAdded()
        {
            // Arrange
            var data = new InfoTabla { Id = 1, Nombre = "Nombre1", Apellidos = "Apellidos1", Telefono = "123456789" };
            var resultData = new Result<bool> { Values = true, Error = 0, Message = "Succes" };
            _handlerMock.Setup(handler => handler.AddDataAsync(It.IsAny<InfoTabla>())).ReturnsAsync(resultData);

            // Act
            var result = await _controller.AddDataAsync(data);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<Result<bool>>(okResult.Value);
            Assert.Equal(resultData, returnValue);
        }

        [Fact]
        public async Task AddDataAsync_ReturnsBadRequest_WhenErrorOccurs()
        {
            // Arrange
            var data = new InfoTabla { Id = 1, Nombre = "Nombre1", Apellidos = "Apellidos1", Telefono = "123456789" };
            var resultData = new Result<bool> { Values = false, Error = 2, Message = "Error" };
            _handlerMock.Setup(handler => handler.AddDataAsync(It.IsAny<InfoTabla>())).ReturnsAsync(resultData);

            // Act
            var result = await _controller.AddDataAsync(data);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var returnValue = Assert.IsType<Result<bool>>(badRequestResult.Value);
            Assert.Equal(resultData, returnValue);
        }

        [Fact]
        public async Task UpdatetDataAsync_ReturnsOkResult_WhenDataIsUpdated()
        {
            // Arrange
            var data = new InfoTabla { Id = 1, Nombre = "Nombre1", Apellidos = "Apellidos1", Telefono = "123456789" };
            var resultData = new Result<bool> { Values = true, Error = 0, Message = "Succes" };
            _handlerMock.Setup(handler => handler.UpdatetDataAsync(It.IsAny<InfoTabla>())).ReturnsAsync(resultData);

            // Act
            var result = await _controller.UpdatetDataAsync(data);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<Result<bool>>(okResult.Value);
            Assert.Equal(resultData, returnValue);
        }

        [Fact]
        public async Task UpdatetDataAsync_ReturnsBadRequest_WhenErrorOccurs()
        {
            // Arrange
            var data = new InfoTabla { Id = 1, Nombre = "Nombre1", Apellidos = "Apellidos1", Telefono = "123456789" };
            var resultData = new Result<bool> { Values = false, Error = 2, Message = "Error" };
            _handlerMock.Setup(handler => handler.UpdatetDataAsync(It.IsAny<InfoTabla>())).ReturnsAsync(resultData);

            // Act
            var result = await _controller.UpdatetDataAsync(data);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var returnValue = Assert.IsType<Result<bool>>(badRequestResult.Value);
            Assert.Equal(resultData, returnValue);
        }

        [Fact]
        public async Task DeletetDataAsync_ReturnsOkResult_WhenDataIsDeleted()
        {
            // Arrange
            var resultData = new Result<bool> { Values = true, Error = 0, Message = "Success" };
            _handlerMock.Setup(handler => handler.DeletetDataAsync(It.IsAny<int>())).ReturnsAsync(resultData);

            // Act
            var result = await _controller.DeletetDataAsync(1);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<Result<bool>>(okResult.Value);
            Assert.Equal(resultData, returnValue);
        }

        [Fact]
        public async Task DeletetDataAsync_ReturnsBadRequest_WhenErrorOccurs()
        {
            // Arrange
            var resultData = new Result<bool> { Values = false, Error = 2, Message = "Error" };
            _handlerMock.Setup(handler => handler.DeletetDataAsync(It.IsAny<int>())).ReturnsAsync(resultData);

            // Act
            var result = await _controller.DeletetDataAsync(1);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var returnValue = Assert.IsType<Result<bool>>(badRequestResult.Value);
            Assert.Equal(resultData, returnValue);
        }
    }
}
