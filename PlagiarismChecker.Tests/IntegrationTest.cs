using Ardalis.Specification;
using Moq;
using PlagiarismChecker.Application;

public class PlagiarismServiceTests
{
    private readonly Mock<IPlagiarismRepository> _repoMock;
    private readonly PlagiarismService _service;

    public PlagiarismServiceTests()
    {
        _repoMock = new Mock<IPlagiarismRepository>();

        _service = new PlagiarismService(_repoMock.Object);
    }

    [Fact]
    public async Task Check_ShouldWork_WhenRepoIsNotNull()
    {
        var mockRepo = new Mock<IPlagiarismRepository>();

        var fakeLabs = new List<LabWork>
    {
        new LabWork { CodeContent = "int x = 5;"}
    };

        mockRepo.Setup(repo => repo.ListAsync(It.IsAny<ISpecification<LabWork>>()))
                .ReturnsAsync(fakeLabs);

        var service = new PlagiarismService(mockRepo.Object);
        string testCode = "int x = 5;";

        var result = await service.CheckUserSubmissionAsync(testCode);

        Assert.NotNull(result);
        Assert.Equal(100, result);
    }
}