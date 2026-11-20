using Masarak.Application.Interfaces;
using Masarak.Domain.Constants;
using Masarak.Domain.Entities;
using Masarak.Infrastructure.Persistence;
using Masarak.Infrastructure.Persistence.Seeders;
using Masarak.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Moq;
using Xunit;

namespace Masarak.Tests.UnitTests.Security
{
    public class DatabaseSeederSecurityTests
    {
        private Context CreateInMemoryContext()
        {
            var options = new DbContextOptionsBuilder<Context>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            var db = new Context(options);
            // Pre-seed roles
            db.Roles.Add(new Role { RoleId = 1, Name = AppRoles.Admin });
            db.Roles.Add(new Role { RoleId = 2, Name = AppRoles.Teacher });
            db.Roles.Add(new Role { RoleId = 3, Name = AppRoles.Student });
            db.Roles.Add(new Role { RoleId = 4, Name = AppRoles.Parent });
            db.SaveChanges();
            return db;
        }

        [Fact]
        public async Task T_SEC_ADM_01_Production_WithoutConfig_CreatesNoDefaultAdmin()
        {
            // Arrange
            using var db = CreateInMemoryContext();
            var pwdService = new PasswordService();

            var mockEnv = new Mock<IHostEnvironment>();
            mockEnv.Setup(e => e.EnvironmentName).Returns(Environments.Production);

            var config = new ConfigurationBuilder().Build();

            // Act
            await DatabaseSeeder.SeedAdminUserAsync(db, pwdService, config, mockEnv.Object);

            // Assert: No admin account was created
            var adminCount = await db.Users.CountAsync(u => u.RoleId == 1);
            Assert.Equal(0, adminCount);
        }

        [Fact]
        public async Task T_SEC_ADM_02_Production_WithPlaceholderPassword_RejectsCreation()
        {
            // Arrange
            using var db = CreateInMemoryContext();
            var pwdService = new PasswordService();

            var mockEnv = new Mock<IHostEnvironment>();
            mockEnv.Setup(e => e.EnvironmentName).Returns(Environments.Production);

            var inMemorySettings = new Dictionary<string, string?>
            {
                { "InitialAdmin:Email", "admin@masarak.com" },
                { "InitialAdmin:Password", "Admin@12345!" } // Prohibited default
            };
            var config = new ConfigurationBuilder().AddInMemoryCollection(inMemorySettings).Build();

            // Act
            await DatabaseSeeder.SeedAdminUserAsync(db, pwdService, config, mockEnv.Object);

            // Assert: Rejected creation of default credential
            var adminCount = await db.Users.CountAsync(u => u.RoleId == 1);
            Assert.Equal(0, adminCount);
        }

        [Fact]
        public async Task T_SEC_ADM_03_Production_WithSecureConfig_SeedsAdminSafely()
        {
            // Arrange
            using var db = CreateInMemoryContext();
            var pwdService = new PasswordService();

            var mockEnv = new Mock<IHostEnvironment>();
            mockEnv.Setup(e => e.EnvironmentName).Returns(Environments.Production);

            const string securePassword = "Super#Secret#Password#2026";
            var inMemorySettings = new Dictionary<string, string?>
            {
                { "InitialAdmin:Email", "ops.admin@masarak.edu.eg" },
                { "InitialAdmin:Password", securePassword },
                { "InitialAdmin:FullName", "Operations Admin" }
            };
            var config = new ConfigurationBuilder().AddInMemoryCollection(inMemorySettings).Build();

            // Act
            await DatabaseSeeder.SeedAdminUserAsync(db, pwdService, config, mockEnv.Object);

            // Assert: Admin created with hashed password
            var admin = await db.Users.FirstOrDefaultAsync(u => u.RoleId == 1);
            Assert.NotNull(admin);
            Assert.Equal("ops.admin@masarak.edu.eg", admin.Email);
            Assert.Equal("Operations Admin", admin.FullName);
            Assert.True(admin.IsActive);
            Assert.True(admin.EmailConfirmed);
            Assert.True(pwdService.VerifyPassword(securePassword, admin.PasswordHash));
        }

        [Fact]
        public async Task T_SEC_ADM_04_ExistingAdministrator_PreservesAccountAndAvoidsOverwrite()
        {
            // Arrange
            using var db = CreateInMemoryContext();
            var pwdService = new PasswordService();

            // Existing admin account
            var originalHash = pwdService.HashPassword("Original#Existing#Password#123");
            db.Users.Add(new User
            {
                UserId = 100,
                RoleId = 1,
                FullName = "Platform Owner",
                Email = "owner@masarak.com",
                PasswordHash = originalHash,
                IsActive = true,
                EmailConfirmed = true
            });
            await db.SaveChangesAsync();

            var mockEnv = new Mock<IHostEnvironment>();
            mockEnv.Setup(e => e.EnvironmentName).Returns(Environments.Production);

            var inMemorySettings = new Dictionary<string, string?>
            {
                { "InitialAdmin:Email", "newadmin@masarak.com" },
                { "InitialAdmin:Password", "BrandNew#Password#456" }
            };
            var config = new ConfigurationBuilder().AddInMemoryCollection(inMemorySettings).Build();

            // Act
            await DatabaseSeeder.SeedAdminUserAsync(db, pwdService, config, mockEnv.Object);

            // Assert: Existing admin is untouched, no new admin added
            var admins = await db.Users.Where(u => u.RoleId == 1).ToListAsync();
            Assert.Single(admins);
            Assert.Equal("owner@masarak.com", admins[0].Email);
            Assert.Equal(originalHash, admins[0].PasswordHash);

            // Verify login credential compatibility: password verification succeeds for /auth/login
            Assert.True(pwdService.VerifyPassword("Original#Existing#Password#123", admins[0].PasswordHash));
        }

        [Fact]
        public async Task T_SEC_ADM_05_Development_WithNoPassword_DoesNotSeedPredictableBackdoor()
        {
            // Arrange
            using var db = CreateInMemoryContext();
            var pwdService = new PasswordService();

            var mockEnv = new Mock<IHostEnvironment>();
            mockEnv.Setup(e => e.EnvironmentName).Returns(Environments.Development);

            var config = new ConfigurationBuilder().Build();

            // Act
            await DatabaseSeeder.SeedAdminUserAsync(db, pwdService, config, mockEnv.Object);

            // Assert: Does NOT create backdoor "Admin@12345!"
            var adminCount = await db.Users.CountAsync(u => u.RoleId == 1);
            Assert.Equal(0, adminCount);
        }

        [Fact]
        public async Task T_SEC_ADM_06_ExistingAdministrator_AuthenticatesSuccessfully()
        {
            // Arrange
            using var db = CreateInMemoryContext();
            var pwdService = new PasswordService();
            const string existingRawPassword = "AdminSecurePassword2026!";

            db.Users.Add(new User
            {
                UserId = 101,
                RoleId = 1,
                FullName = "Existing Enterprise Admin",
                Email = "admin@masarak.com",
                PasswordHash = pwdService.HashPassword(existingRawPassword),
                IsActive = true,
                EmailConfirmed = true
            });
            await db.SaveChangesAsync();

            // Act: Run seeder (which should preserve existing admin without modifying password)
            var config = new ConfigurationBuilder().Build();
            var mockEnv = new Mock<IHostEnvironment>();
            mockEnv.Setup(e => e.EnvironmentName).Returns(Environments.Production);
            await DatabaseSeeder.SeedAdminUserAsync(db, pwdService, config, mockEnv.Object);

            // Assert: Account can authenticate (reproducing /auth/login password check)
            var adminUser = await db.Users.FirstOrDefaultAsync(u => u.Email == "admin@masarak.com");
            Assert.NotNull(adminUser);
            Assert.True(adminUser.IsActive);
            Assert.True(pwdService.VerifyPassword(existingRawPassword, adminUser.PasswordHash));
            Assert.False(pwdService.VerifyPassword("WrongPassword123!", adminUser.PasswordHash));
        }
    }
}
