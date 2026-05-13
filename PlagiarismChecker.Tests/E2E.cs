using Laba1_Plagiat;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.VisualStudio.TestPlatform.TestHost;
using System.Net;
using System.Net.Http.Json;
using Xunit;

public class LabsE2ETests : IClassFixture<TestingWebAppFactory<Program>>
{
    private readonly HttpClient _client;

    public LabsE2ETests(TestingWebAppFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task FullCycle_UploadLab()
    {
        var title = "Test_Lab_E2E";
        var code = "XXXXXXX";

        var url = $"/api/Labs/upload?title={title}&code={code}";

        var response = await _client.PostAsync(url, null);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var jsonResponse = await response.Content.ReadFromJsonAsync<dynamic>();
        Assert.NotNull(jsonResponse);
    }

    [Fact]
    public async Task GetLabs_List()
    {
        var response = await _client.GetAsync("/api/Labs/list");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}