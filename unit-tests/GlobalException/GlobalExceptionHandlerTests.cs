using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using template_data_net9.Middlewares;

namespace unit_tests.GlobalException
{
    public class GlobalExceptionHandlerTests
    {
        private readonly Mock<IHostEnvironment> _envMock;
        private readonly GlobalExceptionHandler _exceptionHandler;

        public GlobalExceptionHandlerTests()
        {
            _envMock = new Mock<IHostEnvironment>();
            _exceptionHandler = new GlobalExceptionHandler(_envMock.Object);
        }

        [Fact]
        public async Task TryHandleAsync_ReturnsProblemDetails_WhenExceptionOccurs()
        {
            // Arrange
            var context = new DefaultHttpContext();
            context.Response.Body = new MemoryStream();
            var exception = new Exception("Test exception");
            var cancellationToken = CancellationToken.None;

            // Act
            var result = await _exceptionHandler.TryHandleAsync(context, exception, cancellationToken);

            // Assert
            Assert.True(result);
            context.Response.Body.Seek(0, SeekOrigin.Begin);
            var responseBody = await new StreamReader(context.Response.Body).ReadToEndAsync();
            var problemDetails = JsonSerializer.Deserialize<ProblemDetails>(responseBody, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            Assert.NotNull(problemDetails);
            Assert.Equal((int)HttpStatusCode.InternalServerError, problemDetails.Status);
            Assert.Equal("Exception", problemDetails.Type);
            Assert.Equal("A problem has ocurred while your request is being processed", problemDetails.Title);
        }

        [Fact]
        public void CreateProblemDetails_ReturnsProblemDetails_WithDevelopmentDetails()
        {
            // Arrange
            _envMock.Setup(env => env.EnvironmentName).Returns(Environments.Development);
            var context = new DefaultHttpContext();
            var exception = new Exception("Test exception");

            // Act
            var problemDetails = _exceptionHandler.CreateProblemDetails(context, exception);

            // Assert
            Assert.NotNull(problemDetails);
            Assert.Equal((int)HttpStatusCode.InternalServerError, problemDetails.Status);
            Assert.Equal("Exception", problemDetails.Type);
            Assert.Equal("A problem has ocurred while your request is being processed", problemDetails.Title);
            Assert.Equal("Test exception", problemDetails.Detail);
            Assert.NotNull(problemDetails.Extensions["CorrelationId"]);
            Assert.NotNull(problemDetails.Extensions["Date"]);
            Assert.Equal(context.Request.Path, problemDetails.Instance);
        }

        [Fact]
        public void CreateProblemDetails_ReturnsProblemDetails_WithoutDevelopmentDetails()
        {
            // Arrange
            _envMock.Setup(env => env.EnvironmentName).Returns("Production");
            var context = new DefaultHttpContext();
            var exception = new Exception("Test exception");

            // Act
            var problemDetails = _exceptionHandler.CreateProblemDetails(context, exception);

            // Assert
            Assert.NotNull(problemDetails);
            Assert.Equal((int)HttpStatusCode.InternalServerError, problemDetails.Status);
            Assert.Equal("Exception", problemDetails.Type);
            Assert.Equal("A problem has ocurred while your request is being processed", problemDetails.Title);
            Assert.Null(problemDetails.Detail);
            Assert.False(problemDetails.Extensions.ContainsKey("CorrelationId"));
            Assert.False(problemDetails.Extensions.ContainsKey("Date"));
        }
    }
}
