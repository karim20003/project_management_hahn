using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using TaskManager.Api.Data;
using TaskManager.Api.Models.DTOs;
using TaskManager.Api.Services;
using Xunit;

namespace TaskManager.Api.Tests
{
    public class AuthServiceTests
    {
        private ApplicationDbContext CreateContext(string dbName)
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(dbName)
                .Options;

            return new ApplicationDbContext(options);
        }

        private IConfiguration CreateConfiguration()
        {
            var settings = new Dictionary<string, string>
            {
                { "Jwt:Key", "UnitTestSecretKeyMustBeLongEnough12345" },
                { "Jwt:Issuer", "TestIssuer" },
                { "Jwt:Audience", "TestAudience" },
                { "Jwt:ExpiryInHours", "24" }
            };
            return new ConfigurationBuilder().AddInMemoryCollection(settings).Build();
        }

        [Fact]
        public async Task Register_Login_Succeeds()
        {
            using var context = CreateContext("register_login_db");
            var config = CreateConfiguration();
            var service = new AuthService(context, config);

            var registerReq = new RegisterRequest
            {
                Email = "test@example.com",
                Username = "tester",
                Password = "Password123!"
            };

            var registerResp = await service.RegisterAsync(registerReq);
            Assert.NotNull(registerResp);
            Assert.False(string.IsNullOrWhiteSpace(registerResp.Token));
            Assert.Equal(registerReq.Email, registerResp.Email);

            var loginReq = new LoginRequest { Email = registerReq.Email, Password = registerReq.Password };
            var loginResp = await service.LoginAsync(loginReq);
            Assert.NotNull(loginResp);
            Assert.False(string.IsNullOrWhiteSpace(loginResp.Token));
            Assert.Equal(registerReq.Email, loginResp.Email);
        }

        [Fact]
        public async Task Register_Duplicate_Throws()
        {
            using var context = CreateContext("duplicate_db");
            var config = CreateConfiguration();
            var service = new AuthService(context, config);

            var req = new RegisterRequest
            {
                Email = "dup@example.com",
                Username = "dup",
                Password = "Password123!"
            };

            var first = await service.RegisterAsync(req);
            await Assert.ThrowsAsync<InvalidOperationException>(async () => await service.RegisterAsync(req));
        }

        [Fact]
        public async Task GetUserByEmail_NotFound_Throws()
        {
            using var context = CreateContext("notfound_db");
            var config = CreateConfiguration();
            var service = new AuthService(context, config);

            await Assert.ThrowsAsync<KeyNotFoundException>(async () => await service.GetUserByEmailAsync("noone@example.com"));
        }
    }
}
