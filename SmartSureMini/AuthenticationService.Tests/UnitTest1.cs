using AuthenticationService.DTOs;
using AuthenticationService.Exceptions;
using AuthenticationService.Helpers;
using AuthenticationService.Models;
using AuthenticationService.Repositories;
using AuthenticationService.Services;
using Moq;

namespace AuthenticationService.Tests;

public class AuthServiceTests
{
    private Mock<IUserRepository> _userRepositoryMock = null!;
    private Mock<IJwtService> _jwtServiceMock = null!;
    private AuthService _service = null!;

    [SetUp]
    public void Setup()
    {
        _userRepositoryMock = new Mock<IUserRepository>();
        _jwtServiceMock = new Mock<IJwtService>();
        _service = new AuthService(_userRepositoryMock.Object, _jwtServiceMock.Object);
    }

    [Test]
    public async Task RegisterAsync_ShouldCreateUser_WhenEmailIsUnique()
    {
        var request = new RegisterRequest
        {
            FirstName = "John",
            LastName = "Doe",
            Email = "john@example.com",
            Password = "Pass123!"
        };

        _userRepositoryMock
            .Setup(x => x.GetByEmailAsync("john@example.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        _userRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var response = await _service.RegisterAsync(request);

        Assert.That(response.Email, Is.EqualTo("john@example.com"));
        Assert.That(response.Role, Is.EqualTo(UserRole.Customer));
        _userRepositoryMock.Verify(x => x.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Once);
        _userRepositoryMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public void RegisterAsync_ShouldThrow_WhenEmailAlreadyExists()
    {
        var request = new RegisterRequest
        {
            FirstName = "John",
            LastName = "Doe",
            Email = "john@example.com",
            Password = "Pass123!"
        };

        _userRepositoryMock
            .Setup(x => x.GetByEmailAsync("john@example.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new User { Email = "john@example.com" });

        Assert.ThrowsAsync<DuplicateEmailException>(async () => await _service.RegisterAsync(request));
    }

    [Test]
    public async Task LoginAsync_ShouldReturnTokens_WhenCredentialsAreValid()
    {
        PasswordHasher.HashPassword("Pass123!", out var hash, out var salt);

        var user = new User
        {
            Id = 10,
            Email = "john@example.com",
            PasswordHash = hash,
            PasswordSalt = salt,
            Role = UserRole.Customer
        };

        _userRepositoryMock
            .Setup(x => x.GetByEmailAsync("john@example.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _jwtServiceMock.Setup(x => x.GenerateRefreshToken()).Returns("refresh-token");
        _jwtServiceMock.Setup(x => x.GenerateAccessToken(user)).Returns("access-token");
        _jwtServiceMock.Setup(x => x.GetAccessTokenExpirySeconds()).Returns(1800);

        var result = await _service.LoginAsync(new LoginRequest { Email = "john@example.com", Password = "Pass123!" });

        Assert.That(result.AccessToken, Is.EqualTo("access-token"));
        Assert.That(result.RefreshToken, Is.EqualTo("refresh-token"));
        Assert.That(result.ExpiresIn, Is.EqualTo(1800));
        _userRepositoryMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public void LoginAsync_ShouldThrow_WhenPasswordIsInvalid()
    {
        PasswordHasher.HashPassword("Correct123!", out var hash, out var salt);

        var user = new User
        {
            Email = "john@example.com",
            PasswordHash = hash,
            PasswordSalt = salt
        };

        _userRepositoryMock
            .Setup(x => x.GetByEmailAsync("john@example.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        Assert.ThrowsAsync<InvalidCredentialsException>(async () =>
            await _service.LoginAsync(new LoginRequest { Email = "john@example.com", Password = "Wrong123!" }));
    }

    [Test]
    public void RefreshTokenAsync_ShouldThrow_WhenRefreshTokenExpired()
    {
        var user = new User
        {
            RefreshToken = "old-refresh-token",
            RefreshTokenExpiry = DateTime.UtcNow.AddMinutes(-5)
        };

        _userRepositoryMock
            .Setup(x => x.GetByRefreshTokenAsync("old-refresh-token", It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        Assert.ThrowsAsync<InvalidCredentialsException>(async () =>
            await _service.RefreshTokenAsync("old-refresh-token"));
    }

    [Test]
    public async Task UpdateRoleAsync_ShouldUpdateRole_WhenUserExists()
    {
        var user = new User
        {
            Id = 7,
            FirstName = "Jane",
            LastName = "Smith",
            Email = "jane@example.com",
            Role = UserRole.Customer,
            CreatedAt = DateTime.UtcNow
        };

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(7, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        var response = await _service.UpdateRoleAsync(7, UserRole.Admin);

        Assert.That(response.Role, Is.EqualTo(UserRole.Admin));
        _userRepositoryMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
