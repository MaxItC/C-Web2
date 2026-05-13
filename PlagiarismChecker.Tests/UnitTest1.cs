using Microsoft.EntityFrameworkCore;
using Xunit;

namespace MyProject.Tests
{
    public class PlagiarismServiceTests
    {
        private ApplicationDbContext GetInMemoryContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            return new ApplicationDbContext(options);
        }

        [Fact]
        public void CheckPlagiarism_IdenticalFiles_Returns100Percent()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
     .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
     .Options;
            var context = new ApplicationDbContext(options);

            var service = new PlagiarismService(context);
            string originalCode = "public void Main() { Console.WriteLine(\"Hello World\"); }";
            string uploadedCode = "public void Main() { Console.WriteLine(\"Hello World\"); }";

            double result = service.CalculateSimilarity(originalCode, uploadedCode);

            Assert.Equal(100.0, result);
        }

        [Fact]
        public void CheckPlagiarism_CompletelyDifferentFiles_ReturnsZeroPercent()
        {
            // Arrange
            using var context = GetInMemoryContext();
            var service = new PlagiarismService(context);

            string file1 = "public class A { }";
            string file2 = "print('hello world')";

            // Act
            var result = service.CalculateSimilarity(file1, file2);

            // Assert
            Assert.Equal(0, result);
        }
    }
}