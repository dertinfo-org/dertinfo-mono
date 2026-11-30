using DertInfo.Api.Controllers;
using DertInfo.Models.DataTransferObject;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using NSubstitute;
using Shouldly;
using System.Threading.Tasks;
using Xunit;

namespace DertInfo.Api.UTests
{
    public class ClientConfigurationControllerTests
    {
        private const string ConnectionString =
            "InstrumentationKey=00000000-0000-0000-0000-000000000000;IngestionEndpoint=https://uksouth-1.in.applicationinsights.azure.com/;LiveEndpoint=https://uksouth.livediagnostics.monitor.azure.com/";

        [Fact]
        public async Task Web_configuration_returns_the_application_insights_connection_string()
        {
            var dto = await GetConfiguration(web: true, connectionString: ConnectionString);

            dto.AppInsightsConnectionString.ShouldBe(ConnectionString);
        }

        [Fact]
        public async Task App_configuration_returns_the_application_insights_connection_string()
        {
            var dto = await GetConfiguration(web: false, connectionString: ConnectionString);

            dto.AppInsightsConnectionString.ShouldBe(ConnectionString);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task Configuration_returns_no_connection_string_when_the_api_has_none(bool web)
        {
            var dto = await GetConfiguration(web, connectionString: null);

            dto.AppInsightsConnectionString.ShouldBeNull();
        }

        private static async Task<ClientConfigurationDto> GetConfiguration(bool web, string? connectionString)
        {
            var configuration = Substitute.For<IConfiguration>();
            configuration["APPLICATIONINSIGHTS_CONNECTION_STRING"].Returns(connectionString);
            configuration["Auth0:Audience"].Returns("audience");
            configuration["Auth0:Domain"].Returns("tenant.example");
            configuration["WebClient:AppInsights:TelemetryId"].Returns("web-telemetry-id");
            configuration["PwaClient:AppInsights:TelemetryId"].Returns("app-telemetry-id");
            configuration["WebClient:Auth0:CallbackUrl"].Returns("http://localhost:44200");
            configuration["PwaClient:Auth0:CallbackUrl"].Returns("http://localhost:44300");
            configuration["WebClient:Auth0:ClientId"].Returns("web-client-id");
            configuration["PwaClient:Auth0:ClientId"].Returns("app-client-id");

            var controller = new ClientConfigurationController(configuration);
            var result = web
                ? await controller.GetWebConfiguration()
                : await controller.GetAppConfiguration();

            var ok = result.ShouldBeOfType<OkObjectResult>();
            return ok.Value.ShouldBeOfType<ClientConfigurationDto>();
        }
    }
}
