using AspNetExample.Domain.Models;
using AspNetExample.Domain.Repositories;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using AspNetExample.Service;

namespace AspNetExample.Domain.Test;

[TestFixture]
public class RepositoryTests
{
    private IRepository _repository;
    private Mock<IGuidProvider> _guidProviderMock;
    private Mock<IStorage> _storageMock;

    private readonly Guid _id = Guid.Parse("75D50016-466F-4030-9EAE-4D8D690C9957");
    private const string Data = "Test Data";

    [SetUp]
    public void SetUp()
    {
        var services = new ServiceCollection();
        services.RegisterDomain();

        _guidProviderMock = new Mock<IGuidProvider>();
        services.AddSingleton(_guidProviderMock.Object);

        _storageMock = new Mock<IStorage>();
        services.AddSingleton(_storageMock.Object);

        var provider = services.BuildServiceProvider();
        _repository = provider.GetRequiredService<IRepository>();
    }

    [Test]
    public void CreateModel_ShouldAddModelToStorage()
    {
        // Arrange
        var storageDict = new Dictionary<Guid, MyModel>();
        _storageMock.Setup(x => x.Models).Returns(storageDict);
        _guidProviderMock.Setup(x => x.GetGuid()).Returns(_id);

        // Act
        var result = _repository.CreateModel(Data);

        // Assert
        var expected = new MyModel(Data, _id);
        Assert.That(result, Is.EqualTo(expected));

        Assert.That(storageDict.ContainsKey(_id), Is.True, "Model was not added to storage");
        _guidProviderMock.Verify(x => x.GetGuid(), Times.Once);
    }

    [Test]
    public void CreateModel_ShouldReturnNull_WhenDataIsNull()
    {
        // Arrange
        var storageDict = new Dictionary<Guid, MyModel>();
        _storageMock.Setup(x => x.Models).Returns(storageDict);

        // Act
        var result = _repository.CreateModel(null);

        // Assert
        Assert.That(result, Is.Null);
        _guidProviderMock.Verify(x => x.GetGuid(), Times.Never);
        Assert.That(storageDict.Count, Is.EqualTo(0), "No model should be added when data is null");
    }

    [Test]
    public void GetModel_ShouldReturnModel_WhenExists()
    {
        // Arrange
        var model = new MyModel(Data, _id);
        var storageDict = new Dictionary<Guid, MyModel> { { _id, model } };
        _storageMock.Setup(x => x.Models).Returns(storageDict);

        // Act
        var result = _repository.GetModel(_id);

        // Assert
        Assert.That(result, Is.EqualTo(model));
    }

    [Test]
    public void UpdateModel_ShouldReplaceExistingModel()
    {
        // Arrange
        var existingModel = new MyModel("Old", _id);
        var updatedModel = new MyModel("Updated", _id);

        var storageDict = new Dictionary<Guid, MyModel> { { _id, existingModel } };
        _storageMock.Setup(x => x.Models).Returns(storageDict);

        // Act
        var result = _repository.UpdateModel(updatedModel);

        // Assert
        Assert.That(result, Is.EqualTo(updatedModel));
        Assert.That(storageDict[_id].Data, Is.EqualTo("Updated"));
    }

    [Test]
    public void DeleteModel_ShouldRemoveModelFromStorage()
    {
        // Arrange
        var model = new MyModel(Data, _id);
        var storageDict = new Dictionary<Guid, MyModel> { { _id, model } };
        _storageMock.Setup(x => x.Models).Returns(storageDict);

        // Act
        var result = _repository.DeleteModel(_id);

        // Assert
        Assert.That(result, Is.True);
        Assert.That(storageDict.ContainsKey(_id), Is.False, "Model should be removed from storage");
    }

    [Test]
    public void DeleteModel_ShouldReturnFalse_WhenModelNotFound()
    {
        // Arrange
        var storageDict = new Dictionary<Guid, MyModel>();
        _storageMock.Setup(x => x.Models).Returns(storageDict);

        // Act
        var result = _repository.DeleteModel(_id);

        // Assert
        Assert.That(result, Is.False);
    }
}
