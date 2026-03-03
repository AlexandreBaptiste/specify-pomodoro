using System.Security.Claims;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using PomodoroTimer.Api.Controllers;
using PomodoroTimer.Api.Interfaces;
using PomodoroTimer.Api.Requests;

namespace PomodoroTimer.Api.Tests.Controllers;

public class AuthControllerDeleteAccountTests
{
    private readonly Mock<IAuthService> _authServiceMock;
    private readonly AuthController _sut;

    private static readonly Guid TestUserId = Guid.NewGuid();

    public AuthControllerDeleteAccountTests()
    {
        _authServiceMock = new Mock<IAuthService>();
        _sut = new AuthController(_authServiceMock.Object);
    }

    /// <summary>
    /// Sets up the controller's User principal with the given userId claim.
    /// </summary>
    private void SetAuthenticatedUser(Guid userId)
    {
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, userId.ToString()) };
        var identity = new ClaimsIdentity(claims, "TestAuth");
        var principal = new ClaimsPrincipal(identity);

        _sut.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = principal }
        };
    }

    private void SetUnauthenticatedUser()
    {
        _sut.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal() }
        };
    }

    [Fact]
    public async Task DeleteAccount_ValidPinAndUser_ReturnsOk()
    {
        // Arrange
        SetAuthenticatedUser(TestUserId);
        _authServiceMock
            .Setup(s => s.DeleteAccountAsync(TestUserId, "123456"))
            .ReturnsAsync(DeleteAccountResult.Success);

        var request = new DeleteAccountRequest { Pin = "123456" };

        // Act
        var result = await _sut.DeleteAccount(request);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.StatusCode.Should().Be(200);
    }

    [Fact]
    public async Task DeleteAccount_InvalidPinFormat_ReturnsBadRequest()
    {
        // Arrange
        SetAuthenticatedUser(TestUserId);
        var request = new DeleteAccountRequest { Pin = "12345" }; // 5 digits

        // Act
        var result = await _sut.DeleteAccount(request);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
        _authServiceMock.Verify(s => s.DeleteAccountAsync(It.IsAny<Guid>(), It.IsAny<string>()), Times.Never);
    }

    [Theory]
    [InlineData("abcdef")]
    [InlineData("12 456")]
    [InlineData("1234567")]
    [InlineData("")]
    [InlineData(" ")]
    public async Task DeleteAccount_VariousInvalidPinFormats_ReturnsBadRequest(string invalidPin)
    {
        // Arrange
        SetAuthenticatedUser(TestUserId);
        var request = new DeleteAccountRequest { Pin = invalidPin };

        // Act
        var result = await _sut.DeleteAccount(request);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public async Task DeleteAccount_WrongPin_ReturnsUnauthorized()
    {
        // Arrange
        SetAuthenticatedUser(TestUserId);
        _authServiceMock
            .Setup(s => s.DeleteAccountAsync(TestUserId, "000000"))
            .ReturnsAsync(DeleteAccountResult.InvalidPin);

        var request = new DeleteAccountRequest { Pin = "000000" };

        // Act
        var result = await _sut.DeleteAccount(request);

        // Assert
        result.Should().BeOfType<UnauthorizedObjectResult>();
    }

    [Fact]
    public async Task DeleteAccount_UserNotFound_ReturnsNotFound()
    {
        // Arrange
        SetAuthenticatedUser(TestUserId);
        _authServiceMock
            .Setup(s => s.DeleteAccountAsync(TestUserId, "123456"))
            .ReturnsAsync(DeleteAccountResult.UserNotFound);

        var request = new DeleteAccountRequest { Pin = "123456" };

        // Act
        var result = await _sut.DeleteAccount(request);

        // Assert
        result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public async Task DeleteAccount_NoUserIdClaim_ReturnsUnauthorized()
    {
        // Arrange
        SetUnauthenticatedUser();
        var request = new DeleteAccountRequest { Pin = "123456" };

        // Act
        var result = await _sut.DeleteAccount(request);

        // Assert
        result.Should().BeOfType<UnauthorizedObjectResult>();
        _authServiceMock.Verify(s => s.DeleteAccountAsync(It.IsAny<Guid>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task DeleteAccount_InvalidGuidInClaim_ReturnsUnauthorized()
    {
        // Arrange — set a non-GUID value in the NameIdentifier claim
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, "not-a-guid") };
        var identity = new ClaimsIdentity(claims, "TestAuth");
        _sut.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(identity) }
        };

        var request = new DeleteAccountRequest { Pin = "123456" };

        // Act
        var result = await _sut.DeleteAccount(request);

        // Assert
        result.Should().BeOfType<UnauthorizedObjectResult>();
    }

    [Fact]
    public async Task DeleteAccount_CorrectUserIdPassedToService()
    {
        // Arrange
        SetAuthenticatedUser(TestUserId);
        _authServiceMock
            .Setup(s => s.DeleteAccountAsync(It.IsAny<Guid>(), It.IsAny<string>()))
            .ReturnsAsync(DeleteAccountResult.Success);

        var request = new DeleteAccountRequest { Pin = "123456" };

        // Act
        await _sut.DeleteAccount(request);

        // Assert — verify the exact userId from the claim was passed
        _authServiceMock.Verify(s => s.DeleteAccountAsync(TestUserId, "123456"), Times.Once);
    }
}
