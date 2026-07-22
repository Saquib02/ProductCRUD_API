using Xunit;
using Microsoft.Extensions.Options;
using ProductCRUD_API.Infrastructure.Identity;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;

public class JwtTokenServiceTests
{
    private JwtTokenService GetService()
    {
        var settings = Options.Create(new JwtSettings
        {
            Key = "THIS_IS_SUPER_SECRET_KEY_12345678901234567890",
            Issuer = "TestIssuer",
            Audience = "TestAudience",
            ExpiryMinutes = 60
        });

        return new JwtTokenService(settings);
    }

    
    [Fact]
    public void GenerateToken_ShouldReturnToken()
    {
        var service = GetService();
        var token = service.GenerateToken("admin");

        Assert.NotEmpty(token);
    }
    [Fact]
    public void GenerateToken_ShouldContainUsernameClaim()
    {
        // Arrange
        var service = GetService();

        // Act
        var token = service.GenerateToken("admin");

        var handler = new JwtSecurityTokenHandler();
        var jwtToken = handler.ReadJwtToken(token);

        // Assert
        var nameClaim = jwtToken.Claims.FirstOrDefault(c => c.Type.Contains("name"));
        Assert.NotNull(nameClaim);
        Assert.Equal("admin", nameClaim.Value);
    }

    [Fact]
    public void GenerateToken_ShouldContainRoleClaim()
    {
        // Arrange
        var service = GetService();

        // Act
        var token = service.GenerateToken("admin");

        var handler = new JwtSecurityTokenHandler();
        var jwtToken = handler.ReadJwtToken(token);

        // Assert
        var roleClaim = jwtToken.Claims.FirstOrDefault(c => c.Type.Contains("role"));
        Assert.NotNull(roleClaim);
        Assert.Equal("User", roleClaim.Value);
    }

    [Fact]
    public void GenerateToken_ShouldHaveCorrectIssuer()
    {
        // Arrange
        var service = GetService();

        // Act
        var token = service.GenerateToken("admin");

        var handler = new JwtSecurityTokenHandler();
        var jwtToken = handler.ReadJwtToken(token);

        // Assert
        Assert.Equal("TestIssuer", jwtToken.Issuer);
    }

    [Fact]
    public void GenerateToken_ShouldHaveCorrectAudience()
    {
        // Arrange
        var service = GetService();

        // Act
        var token = service.GenerateToken("admin");

        var handler = new JwtSecurityTokenHandler();
        var jwtToken = handler.ReadJwtToken(token);

        // Assert
        Assert.Contains("TestAudience", jwtToken.Audiences);
    }

    [Fact]
    public void GenerateToken_ShouldHaveExpiryTime()
    {
        // Arrange
        var service = GetService();

        // Act
        var token = service.GenerateToken("admin");

        var handler = new JwtSecurityTokenHandler();
        var jwtToken = handler.ReadJwtToken(token);

        // Assert
        Assert.True(jwtToken.ValidTo > System.DateTime.UtcNow);
    }
}