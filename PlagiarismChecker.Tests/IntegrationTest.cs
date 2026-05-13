using Microsoft.EntityFrameworkCore;
using Xunit;

public class IntegrationTest
{
    private ApplicationDbContext GetContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        return new ApplicationDbContext(options);
    }

    [Fact]
    public async Task Test_Database_Integration()
    {
        using var context = GetContext();
        var service = new PlagiarismService(context);

        var testLab = new LabWork
        {
            Id = Guid.NewGuid(),
            Title = "Test Lab",
            CodeContent = "int x = 10;",
            StudentId = "test-user-id",
            UploadDate = DateTime.UtcNow
        };
        context.LabWorks.Add(testLab);
        await context.SaveChangesAsync();

        var result = await service.CheckUserSubmissionAsync("int x = 10;");
        Assert.True(result > 0);
    }
}