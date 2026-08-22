using Moq;
using PolicyService.DTOs;
using PolicyService.Exceptions;
using PolicyService.Models;
using PolicyService.Repositories;
using PolicyService.Services;

namespace PolicyService.Tests;

public class PolicyServiceTests
{
    private Mock<IPolicyRepository> _repositoryMock = null!;
    private PolicyService.Services.PolicyService _service = null!;

    [SetUp]
    public void Setup()
    {
        _repositoryMock = new Mock<IPolicyRepository>();
        _service = new PolicyService.Services.PolicyService(_repositoryMock.Object);
    }

    [Test]
    public async Task CreateAsync_ShouldCreatePolicy_WhenRequestIsValid()
    {
        var request = new CreatePolicyRequest
        {
            PolicyNumber = "POL1001",
            PolicyType = "Health",
            Premium = 1000,
            CoverageAmount = 100000,
            StartDate = new DateOnly(2026, 1, 1),
            EndDate = new DateOnly(2027, 1, 1)
        };

        _repositoryMock
            .Setup(x => x.GetByPolicyNumberAsync("POL1001", It.IsAny<CancellationToken>()))
            .ReturnsAsync((Policy?)null);

        var response = await _service.CreateAsync(5, request);

        Assert.That(response.UserId, Is.EqualTo(5));
        Assert.That(response.PolicyType, Is.EqualTo(PolicyType.Health));
        Assert.That(response.Status, Is.EqualTo(PolicyStatus.Active));
        _repositoryMock.Verify(x => x.AddAsync(It.IsAny<Policy>(), It.IsAny<CancellationToken>()), Times.Once);
        _repositoryMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public void CreateAsync_ShouldThrow_WhenPolicyNumberAlreadyExists()
    {
        _repositoryMock
            .Setup(x => x.GetByPolicyNumberAsync("POL1001", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Policy { PolicyNumber = "POL1001" });

        var request = new CreatePolicyRequest
        {
            PolicyNumber = "POL1001",
            PolicyType = "Health",
            Premium = 1000,
            CoverageAmount = 100000,
            StartDate = new DateOnly(2026, 1, 1),
            EndDate = new DateOnly(2027, 1, 1)
        };

        Assert.ThrowsAsync<DuplicatePolicyNumberException>(async () => await _service.CreateAsync(5, request));
    }

    [Test]
    public async Task GetByIdAsync_ShouldReturnPolicy_WhenAdminAccessesAnyPolicy()
    {
        var policy = new Policy { Id = 11, UserId = 25, PolicyNumber = "POL111" };

        _repositoryMock
            .Setup(x => x.GetByIdAsync(11, It.IsAny<CancellationToken>()))
            .ReturnsAsync(policy);

        var response = await _service.GetByIdAsync(11, 1, true);

        Assert.That(response.Id, Is.EqualTo(11));
        Assert.That(response.UserId, Is.EqualTo(25));
    }

    [Test]
    public void GetByIdAsync_ShouldThrow_WhenNonOwnerAndNotAdmin()
    {
        var policy = new Policy { Id = 11, UserId = 25, PolicyNumber = "POL111" };

        _repositoryMock
            .Setup(x => x.GetByIdAsync(11, It.IsAny<CancellationToken>()))
            .ReturnsAsync(policy);

        Assert.ThrowsAsync<UnauthorizedPolicyAccessException>(async () =>
            await _service.GetByIdAsync(11, currentUserId: 12, isAdmin: false));
    }

    [Test]
    public void UpdateAsync_ShouldThrow_WhenPolicyTypeIsInvalid()
    {
        var policy = new Policy { Id = 9, UserId = 12, PolicyNumber = "POL009" };

        _repositoryMock
            .Setup(x => x.GetByIdAsync(9, It.IsAny<CancellationToken>()))
            .ReturnsAsync(policy);

        var request = new UpdatePolicyRequest
        {
            PolicyType = "InvalidType",
            Premium = 500,
            CoverageAmount = 50000,
            StartDate = new DateOnly(2026, 1, 1),
            EndDate = new DateOnly(2027, 1, 1)
        };

        Assert.ThrowsAsync<InvalidPolicyTypeException>(async () =>
            await _service.UpdateAsync(9, 12, false, request));
    }

    [Test]
    public async Task DeleteAsync_ShouldRemovePolicy_WhenAuthorized()
    {
        var policy = new Policy { Id = 3, UserId = 12, PolicyNumber = "POL003" };

        _repositoryMock
            .Setup(x => x.GetByIdAsync(3, It.IsAny<CancellationToken>()))
            .ReturnsAsync(policy);

        await _service.DeleteAsync(3, 12, false);

        _repositoryMock.Verify(x => x.Remove(policy), Times.Once);
        _repositoryMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task ChangeStatusAsync_ShouldUpdateStatus_WhenAuthorized()
    {
        var policy = new Policy
        {
            Id = 4,
            UserId = 12,
            PolicyNumber = "POL004",
            Status = PolicyStatus.Active
        };

        _repositoryMock
            .Setup(x => x.GetByIdAsync(4, It.IsAny<CancellationToken>()))
            .ReturnsAsync(policy);

        var response = await _service.ChangeStatusAsync(4, 12, false, PolicyStatus.Cancelled);

        Assert.That(response.Status, Is.EqualTo(PolicyStatus.Cancelled));
        _repositoryMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
