using Microsoft.Extensions.Logging;
using NSubstitute;
using NSubstitute.ReturnsExtensions;
using Wojak.Application.Dtos.SignalR;
using Wojak.Application.Services.Messages;
using Wojak.Application.UserManagerWraper;
using Wojak.Application.UserState;
using Wojak.Infrastructure.Repositories.Messages;

namespace Application.Tests;

[TestClass]
public sealed class MessagesServiceTests
{
    private readonly MessagesService _messagesService;
    private readonly ILogger<MessagesService> _logger;
    private readonly IMessagesRepository _messageRepository;
    private readonly IUserContext _userContext;
    private readonly IUserManager _userManager;

    public MessagesServiceTests()
    {
        // DEPENDENCIES
        _logger = Substitute.For<ILogger<MessagesService>>();
        _messageRepository = Substitute.For<IMessagesRepository>();
        _userContext = Substitute.For<IUserContext>();
        _userManager = Substitute.For<IUserManager>();

        // SYSTEM UNDER TEST
        _messagesService = new(_logger, _messageRepository, _userContext, _userManager);
    }
    [TestMethod]
    public async Task AddAsync_ShouldThrowException_WhenUserNotAuthorized()
    {
        // ARRANGE
        _userContext.GetCurrentUser().Returns((CurrentUser?)null);
        var dto = new SendMessageToChatDto("Username", "Content", Guid.NewGuid().ToString());

        // ACT & ASSERT
        var ex = await Assert.ThrowsExceptionAsync<Exception>(async () => await _messagesService.AddAsync(dto));

        // ASSERT
        Assert.AreEqual(ex.Message, "User not authorized!");

    }
    [TestMethod]
    public async Task AddAsync_ShouldThrowException_WhenUserNotInDatabase()
    {
        // ARRANGE
        List<String> roles = [];
        _userManager.FindByIdAsync(Guid.NewGuid().ToString()).ReturnsNull();
        _userContext.GetCurrentUser().Returns(new CurrentUser(Guid.NewGuid().ToString(), "email", roles));
        var dto = new SendMessageToChatDto("Username", "Content", Guid.NewGuid().ToString());

        // ACT & ASSERT
        var ex = await Assert.ThrowsExceptionAsync<Exception>(async () => await _messagesService.AddAsync(dto));

        // ASSERT
        Assert.AreEqual(ex.Message, "User not in the database!");

    }
}
