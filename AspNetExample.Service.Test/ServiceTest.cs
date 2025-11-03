using AspNetExample.Domain.Repositories;
using AspNetExample.Service.Models;
using AspNetExample.Service.Services;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using DomainModel = AspNetExample.Domain.Models.MyModel;

namespace AspNetExample.Service.Test;

[TestFixture]
public class ServiceTests
{
    private Mock<IRepository> _repositoryMock;
    private Mock<IModelDescriptionProvider> _descriptionProviderMock;
    private IService _service;

    private readonly Guid _id = Guid.Parse("75D50016-466F-4030-9EAE-4D8D690C9957");
    private const string Data = "Test Data";

    [SetUp]
    public void SetUp()
    {
        var services = new ServiceCollection();
        services.RegisterService();

        _repositoryMock = new Mock<IRepository>();
        services.AddSingleton(_repositoryMock.Object);

        _descriptionProviderMock = new Mock<IModelDescriptionProvider>();
        services.AddSingleton(_descriptionProviderMock.Object);

        var provider = services.BuildServiceProvider();
        _service = provider.GetRequiredService<IService>();
    }

    [Test]
    public void CreateModel_ShouldReturnModel_WhenDataIsValid()
    {
        // Arrange
        var domainModel = new DomainModel(Data, _id);
        _repositoryMock.Setup(r => r.CreateModel(Data)).Returns(domainModel);

        // Act
        var result = _service.CreateModel(Data);

        // Assert
        var expected = new MyModel(Data, _id);
        Assert.That(result, Is.EqualTo(expected));
        _repositoryMock.Verify(r => r.CreateModel(Data), Times.Once);
    }

    [Test]
    public void GetModel_ShouldReturnModelWithDescription()
    {
        var domainModel = new DomainModel(Data, _id);
        const string description = "Sample description";

        _repositoryMock.Setup(r => r.GetModel(_id)).Returns(domainModel);
        _descriptionProviderMock.Setup(d => d.GetDescription(_id)).Returns(description);

        var result = _service.GetModel(_id);

        var expected = new MyModel(Data, _id) { Description = description };
        Assert.That(result, Is.EqualTo(expected));

        _repositoryMock.Verify(r => r.GetModel(_id), Times.Once);
        _descriptionProviderMock.Verify(d => d.GetDescription(_id), Times.Once);
    }

    [Test]
    public void UpdateModel_ShouldReturnUpdatedModel()
    {
        const string updatedData = "Updated Data";
        var inputModel = new MyModel(updatedData, _id);
        var domainModel = new DomainModel(updatedData, _id);

        _repositoryMock
            .Setup(r => r.UpdateModel(It.IsAny<DomainModel>()))
            .Returns(domainModel);

        var result = _service.UpdateModel(inputModel);

        var expected = new MyModel(updatedData, _id);
        Assert.That(result, Is.EqualTo(expected));

        _repositoryMock.Verify(r =>
            r.UpdateModel(It.Is<DomainModel>(m => m.Id == _id && m.Data == updatedData)),
            Times.Once);
    }

    [TestCase(true, Description = "Returns true if model deleted")]
    [TestCase(false, Description = "Returns false if model not found")]
    public void DeleteModel_ShouldReturnExpectedResult(bool deleted)
    {
        _repositoryMock.Setup(r => r.DeleteModel(_id)).Returns(deleted);

        var result = _service.DeleteModel(_id);

        Assert.That(result, Is.EqualTo(deleted));
        _repositoryMock.Verify(r => r.DeleteModel(_id), Times.Once);
    }
}
