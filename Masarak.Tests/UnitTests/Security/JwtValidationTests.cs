using System;
using System.Text;
using Masarak.API.Extensions;
using Xunit;

namespace Masarak.Tests.UnitTests.Security
{
    public class JwtValidationTests
    {
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void T_SEC_JWT_01_RejectNullOrWhitespaceSecretKey(string? emptyKey)
        {
            var ex = Assert.Throws<InvalidOperationException>(() =>
                ServiceCollectionExtensions.ValidateJwtSecretKey(emptyKey));

            Assert.Contains("missing or empty", ex.Message, StringComparison.OrdinalIgnoreCase);
        }

        [Theory]
        [InlineData("short")]
        [InlineData("under_32_characters_key!")]
        [InlineData("1234567890123456789012345678901")] // 31 bytes
        public void T_SEC_JWT_02_RejectKeyShorterThan256Bits(string shortKey)
        {
            var ex = Assert.Throws<InvalidOperationException>(() =>
                ServiceCollectionExtensions.ValidateJwtSecretKey(shortKey));

            Assert.Contains("insufficient cryptographic entropy", ex.Message, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public void T_SEC_JWT_03_RejectCheckedInPlaceholderKey()
        {
            const string placeholderKey = "REPLACE_WITH_A_256BIT_RANDOM_KEY_IN_PRODUCTION_USE_ENV_VARIABLE";

            var ex = Assert.Throws<InvalidOperationException>(() =>
                ServiceCollectionExtensions.ValidateJwtSecretKey(placeholderKey));

            Assert.Contains("insecure placeholder", ex.Message, StringComparison.OrdinalIgnoreCase);
        }

        [Theory]
        [InlineData("CHANGEME_SUPER_LONG_SECRET_KEY_EXCEEDING_32_BYTES")]
        [InlineData("TODO_REPLACE_THIS_SECRET_KEY_WITH_PRODUCTION_VAULT_KEY")]
        [InlineData("YOUR_SECRET_KEY_GOES_HERE_AND_IS_LONGER_THAN_THIRTY_TWO_CHARS")]
        [InlineData("12345678901234567890123456789012")] // Well-known dictionary default
        public void T_SEC_JWT_04_RejectCommonPlaceholderPatterns(string placeholderKey)
        {
            var ex = Assert.Throws<InvalidOperationException>(() =>
                ServiceCollectionExtensions.ValidateJwtSecretKey(placeholderKey));

            Assert.Contains("insecure placeholder", ex.Message, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public void T_SEC_JWT_05_AcceptSecureCryptographicallyRandomKey()
        {
            // 64-character (32 bytes entropy) hex key
            const string secureKey = "4f8a9e7d3b2c1f0e5a6b7c8d9e0f1a2b3c4d5e6f7a8b9c0d1e2f3a4b5c6d7e8f";

            // Act & Assert (Should not throw)
            var exception = Record.Exception(() =>
                ServiceCollectionExtensions.ValidateJwtSecretKey(secureKey));

            Assert.Null(exception);
        }
    }
}
