using System.Data;
using Anopin.TelegramBot.Database.Context;
using Anopin.TelegramBot.Database.Interfaces;
using Anopin.TelegramBot.Database.Models;
using Anopin.TelegramBot.Database.Transactions;
using Anopin.TelegramBot.UseCases.Services;
using Anopin.TelegramBot.UseCases.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;
using Moq;

namespace Anopin.TelegramBot.Tests;

public class NotificationTests
{
    private NotificationService _service;
    private readonly Mock<ITransactionRepository> _transactionMock;
    private readonly Mock<INotificationRepository> _notificationRepositoryMock;
    private readonly Mock<INotificationContentRepository> _notificationContentRepositoryMock;
    private readonly Mock<INotificationElementRepository> _notificationElementRepositoryMock;
    private readonly Mock<IUserNotificationRepository> _userNotificationRepositoryMock;
    private readonly Mock<ILoggerFactory> _loggerFactoryMock;

    public NotificationTests()
    {
        var transactionMock = new Mock<IDbContextTransaction>();

        transactionMock.Setup(x => x.CommitAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        transactionMock.Setup(x => x.RollbackAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _transactionMock = new Mock<ITransactionRepository>();
        _transactionMock.Setup(x => x.BeginTransactionAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(transactionMock.Object);

        _transactionMock.Setup(x => x.SaveDatabaseAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _notificationRepositoryMock = new Mock<INotificationRepository>();
        _notificationRepositoryMock.Setup(x => x.AddAsync(It.IsAny<Notification>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Notification n, CancellationToken c) => new Notification()
                {Name = n.Name, Status = JobStatus.Created, NotificationType = n.NotificationType, Id = 123});

        _userNotificationRepositoryMock = new Mock<IUserNotificationRepository>();
        _userNotificationRepositoryMock.Setup(x =>
                x.AddRangeAsync(It.IsAny<IEnumerable<UserNotification>>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _notificationElementRepositoryMock = new Mock<INotificationElementRepository>();
        _notificationElementRepositoryMock.Setup(x =>
                x.AddRangeAsync(It.IsAny<IEnumerable<NotificationElement>>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _notificationContentRepositoryMock = new Mock<INotificationContentRepository>();
        _notificationContentRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<NotificationContent>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((NotificationContent c, CancellationToken ct) => c);

        _loggerFactoryMock = new Mock<ILoggerFactory>();
        _loggerFactoryMock.Setup(x => x.CreateLogger(It.IsAny<string>()))
            .Returns(new Mock<ILogger<INotificationBuilder>>().Object);

        _service = new NotificationService(
            _transactionMock.Object,
            _notificationRepositoryMock.Object,
            _notificationContentRepositoryMock.Object,
            _notificationElementRepositoryMock.Object,
            _userNotificationRepositoryMock.Object,
            _loggerFactoryMock.Object
        );
    }


    [Test]
    public async Task WhenCreateNotification_AndUseService_ThenJsonSerializeNormally()
    {
        // Arrange.
        var builder = _service.CreateBuilder("aaa", NotificationType.Video);

        // Act.
        builder.AddUser(1)
            .AddUser(2)
            .AddInlineButton("button1", "data1")
            .AddInlineButton("button2", "https://url-data.com")
            .ContentBuilder()
            .Append(@"C:\Users\vlad0\Downloads\ela011-70x37.doc")
            .Append(@"C:\Users\vlad0\Downloads\staticRoutes (2).bat");

        // Assert.
        try
        {
            Task<Notification?> task;
            var notificationTask = builder.CreateAsync(default)
                .ContinueWith(t =>
                {
                    if (t.IsFaulted)
                    {
                        
                    }

                    task = t;
                    Assert.That(t.Result, Is.Not.Null);
                });
        }
        catch (Exception ex)
        {
            
        }
    }
}