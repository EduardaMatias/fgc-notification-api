using Infrastructure.Services;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace Validators.Tests;

public class NotificationServiceTests
{
    [Fact]
    public async Task EnviarAsync_Deve_Logar_Notificacao()
    {
        // Arrange
        var loggerMock = new Mock<ILogger<NotificationService>>();
        var service = new NotificationService(loggerMock.Object);

        var userId = Guid.NewGuid();
        var mensagem = "Pagamento aprovado";

        // Act
        await service.EnviarAsync(userId, mensagem);

        // Assert
        loggerMock.Verify(
            x => x.Log(
                It.IsAny<LogLevel>(),
                It.IsAny<EventId>(),
                It.IsAny<It.IsAnyType>(),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception, string>>()),
            Times.Once);
    }
}