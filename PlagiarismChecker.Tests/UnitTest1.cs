using Ardalis.Specification;
using Microsoft.Extensions.Caching.Memory;
using Moq;
using PlagiarismChecker.Application;
using Xunit;

namespace MyProject.Tests
{
    public class PlagiarismServiceTests
    {
        private readonly Mock<IPlagiarismRepository> _repoMock;
        private readonly PlagiarismService _service;
        private readonly MemoryCache cache ;

        public PlagiarismServiceTests()
        {
            _repoMock = new Mock<IPlagiarismRepository>();

            _service = new PlagiarismService(_repoMock.Object,cache);
        }

        [Fact]
        public void CalculateSimilarity_IdenticalFiles_Returns100Percent()
        {
            string originalCode = "public void Main() { Console.WriteLine(\"Hello World\"); }";
            string uploadedCode = "public void Main() { Console.WriteLine(\"Hello World\"); }";

            double result = _service.CalculateSimilarity(originalCode, uploadedCode);

            Assert.Equal(100.0, result);
        }

        [Fact]
        public void CalculateSimilarity_CompletelyDifferentFiles_ReturnsZeroPercent()
        {
            string file1 = "public class A { }";
            string file2 = "print('hello world')";

            var result = _service.CalculateSimilarity(file1, file2);

            Assert.Equal(0, result);
        }

        [Fact]
        public async Task CheckUserSubmissionAsync_ShouldCompareWithAllFilesFromRepo()
        {
            var mockRepo = new Mock<IPlagiarismRepository>();
            var cache = new MemoryCache(new MemoryCacheOptions());

            var existingLabs = new List<LabWork>
    {
        new LabWork { CodeContent = "string x = 10;"},
        new LabWork { CodeContent = "int y = 20;" }
    };

            mockRepo.Setup(repo => repo.ListAsync(It.IsAny<ISpecification<LabWork>>()))
                    .ReturnsAsync(existingLabs);

            var service = new PlagiarismService(mockRepo.Object,cache);
            var newUserCode = "string x = 10;";

            var result = await service.CheckUserSubmissionAsync(newUserCode);


            Assert.True(result > 0);
            mockRepo.Verify(repo => repo.ListAsync(It.IsAny<ISpecification<LabWork>>()), Times.Once);
        }
    }
}