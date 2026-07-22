using Xunit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using ProductCRUD_API.Extensions;
using ProductCRUD_API.Infrastructure.Identity;
using System.Collections.Generic;

namespace ProductCRUD_API_Tests
{
    public class AuthExtensionTests
    {
        private IConfiguration GetValidConfig()
        {
            var settings = new Dictionary<string, string>
            {
                {"JwtSettings:Key", "THIS_IS_A_SECRET_KEY_123456789"},
                {"JwtSettings:Issuer", "TestIssuer"},
                {"JwtSettings:Audience", "TestAudience"}
            };

            return new ConfigurationBuilder()
                .AddInMemoryCollection(settings)
                .Build();
        }

        [Fact]
        public void AddJwtAuth_Should_Register_Authentication()
        {
            // Arrange
            var services = new ServiceCollection();
            services.AddLogging();
            services.AddOptions();

            var config = GetValidConfig();

            // Act
            services.AddJwtAuth(config);
            var provider = services.BuildServiceProvider();

            var authService = provider.GetService<IAuthenticationService>();

            // Assert
            Assert.NotNull(authService);
        }

        [Fact]
        public void AddJwtAuth_Should_Bind_JwtSettings()
        {
            var services = new ServiceCollection();
            services.AddLogging();
            services.AddOptions();

            var config = GetValidConfig();

            services.AddJwtAuth(config);
            var provider = services.BuildServiceProvider();

            var options = provider.GetService<IOptions<JwtSettings>>();

            Assert.NotNull(options);
            Assert.Equal("TestIssuer", options.Value.Issuer);
            Assert.Equal("TestAudience", options.Value.Audience);
        }

        [Fact]
        public void AddJwtAuth_Should_Throw_When_Config_Missing()
        {
            var services = new ServiceCollection();
            services.AddLogging();
            services.AddOptions();

            var config = new ConfigurationBuilder().Build();

            Assert.Throws<System.Exception>(() => services.AddJwtAuth(config));
        }

        [Fact]
        public void AddJwtAuth_Should_Configure_JwtBearer()
        {
            var services = new ServiceCollection();
            services.AddLogging();
            services.AddOptions();

            var config = GetValidConfig();

            services.AddJwtAuth(config);
            var provider = services.BuildServiceProvider();

            var options = provider
                .GetRequiredService<IOptionsMonitor<JwtBearerOptions>>()
                .Get(JwtBearerDefaults.AuthenticationScheme);

            Assert.True(options.TokenValidationParameters.ValidateIssuer);
            Assert.True(options.TokenValidationParameters.ValidateAudience);
            Assert.True(options.TokenValidationParameters.ValidateLifetime);
            Assert.True(options.TokenValidationParameters.ValidateIssuerSigningKey);
        }
    }
}