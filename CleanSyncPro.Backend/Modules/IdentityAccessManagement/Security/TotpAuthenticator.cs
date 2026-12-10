using System;
using System.Security.Cryptography;
using System.Text;

namespace CleanSyncPro.Backend.Modules.IdentityAccessManagement.Security
{
    public class TotpAuthenticator
    {
        private const int TimeStepSeconds = 30;
        private const int CodeDigits = 6;

        public static string GenerateSecretKey()
        {
            var key = new byte[20]; // 160-bit key (recommended for TOTP)
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(key);
            }
            return Convert.ToBase64String(key);
        }

        public static string GenerateQrCodeUri(string accountName, string issuer, string secretKey)
        {
            var encodedAccountName = Uri.EscapeDataString(accountName);
            var encodedIssuer = Uri.EscapeDataString(issuer);
            var encodedSecret = Uri.EscapeDataString(secretKey);

            return $"otpauth://totp/{encodedIssuer}:{encodedAccountName}?secret={encodedSecret}&issuer={encodedIssuer}&digits={CodeDigits}&period={TimeStepSeconds}";
        }

        public static string GenerateCode(string secretKey, DateTime? timestamp = null)
        {
            var time = timestamp ?? DateTime.UtcNow;
            var unixTime = ((DateTimeOffset)time).ToUnixTimeSeconds();
            var timeStep = unixTime / TimeStepSeconds;

            return GenerateCodeForTimeStep(secretKey, timeStep);
        }

        public static bool VerifyCode(string secretKey, string code, int windowSize = 1)
        {
            var currentTime = DateTime.UtcNow;
            var unixTime = ((DateTimeOffset)currentTime).ToUnixTimeSeconds();
            var currentTimeStep = unixTime / TimeStepSeconds;

            // Check current time step and surrounding steps (for clock drift tolerance)
            for (int i = -windowSize; i <= windowSize; i++)
            {
                var timeStep = currentTimeStep + i;
                var expectedCode = GenerateCodeForTimeStep(secretKey, timeStep);

                if (expectedCode == code)
                    return true;
            }

            return false;
        }

        private static string GenerateCodeForTimeStep(string secretKey, long timeStep)
        {
            var secretBytes = Convert.FromBase64String(secretKey);
            var timeBytes = BitConverter.GetBytes(timeStep);

            if (BitConverter.IsLittleEndian)
                Array.Reverse(timeBytes);

            using var hmac = new HMACSHA1(secretBytes);
            var hash = hmac.ComputeHash(timeBytes);

            var offset = hash[hash.Length - 1] & 0x0F;
            var code = ((hash[offset] & 0x7F) << 24) |
                      ((hash[offset + 1] & 0xFF) << 16) |
                      ((hash[offset + 2] & 0xFF) << 8) |
                      (hash[offset + 3] & 0xFF);

            code = code % (int)Math.Pow(10, CodeDigits);
            return code.ToString($"D{CodeDigits}");
        }
    }
}