using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using System.Net;
using System.Net.Http.Headers;
using Xunit;

namespace BankingSystem.Tests.Security
{
    public class SecurityTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public SecurityTests(WebApplicationFactory<Program> factory)
        {
            _client = factory.WithWebHostBuilder(builder =>
            {
                builder.UseSolutionRelativeContentRoot("Controllers");
            }).CreateClient();
        }

        [Fact]
        public async Task AccessMerchants_WithoutToken_ShouldReturn401()
        {
            var response = await _client.GetAsync("/api/merchants");
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task AccessPayments_WithoutToken_ShouldReturn401()
        {
            var response = await _client.GetAsync("/api/payments");
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task AccessTransactions_WithoutToken_ShouldReturn401()
        {
            var response = await _client.GetAsync("/api/transactions");
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task AccessPayments_WithFakeToken_ShouldReturn401()
        {
            var request = new HttpRequestMessage(HttpMethod.Get, "/api/payments");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", "fake.token.value");

            var response = await _client.SendAsync(request);
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }
    }
}