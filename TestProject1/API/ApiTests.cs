using System.Net;
using System.Text;
using System.Text.Json;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using TestProject1.Utilities;

namespace TestProject1.Tests
{
    [TestFixture]
    [Parallelizable(ParallelScope.Self)]
    [Category("API")]
    public class ApiTests
    {
        private HttpClient _client = null!;

        [OneTimeSetUp]
        public void Init() =>
     _client = new HttpClient { BaseAddress = new Uri(TestConfig.ApiBaseUrl) };

        [OneTimeTearDown]
        public void Cleanup() => _client.Dispose();

        [SetUp]
        public void SetUp() =>
            ReportManager.CreateTest($"{TestContext.CurrentContext.Test.Name} [API]");

        [TearDown]
        public void TearDown()
        {
            var result = TestContext.CurrentContext.Result;
            if (result.Outcome.Status == TestStatus.Failed)
                ReportManager.Fail(result.Message ?? "Test failed");
            else
                ReportManager.Pass();
        }

        [Test]
        public async Task Get_Post_Returns200_AndValidBody()
        {
            var response = await _client.GetAsync("posts/1");
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            Assert.That(json.RootElement.GetProperty("id").GetInt32(), Is.EqualTo(1));
            Assert.That(json.RootElement.GetProperty("userId").GetInt32(), Is.GreaterThan(0));
        }

        [Test]
        public async Task Create_Post_Returns201()
        {
            var body = new StringContent(
                JsonSerializer.Serialize(new { title = "qa", body = "test", userId = 1 }),
                Encoding.UTF8, "application/json");

            var response = await _client.PostAsync("posts", body);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));
        }

        [Test]
        public async Task Get_InvalidPost_Returns404()
        {
            var response = await _client.GetAsync("posts/99999");
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
        }
    }
}