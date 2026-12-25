using System;
using System.Security.Cryptography;
using System.Text;
using PayStackDotNetSDK.Helpers;
using Xunit;

namespace PayStackDotNetSDK.Tests
{
    public class WebhookTests
    {
        private const string Secret = "whsec_made_up_for_tests";
        private static readonly byte[] Body = Encoding.UTF8.GetBytes("{\"event\":\"charge.success\",\"data\":{\"id\":6000000000,\"reference\":\"r\",\"amount\":150,\"rate\":1.50}}");
        private static readonly DateTimeOffset Now = DateTimeOffset.FromUnixTimeSeconds(1760270400);

        private static string Sign(string text, string secret) =>
            Convert.ToHexString(HMACSHA512.HashData(Encoding.UTF8.GetBytes(secret), Encoding.UTF8.GetBytes(text))).ToLowerInvariant();

        private static string Header(long t, string secret = Secret) => $"t={t},v1=whk_1:{Sign(t + "." + Encoding.UTF8.GetString(Body), secret)}";

        private static bool Check(string header, byte[] body = null) => PaystackWebhook.Verify(body ?? Body, header, Secret, Now);

        [Theory]
        [InlineData(0, true)]
        [InlineData(-300, true)]
        [InlineData(300, true)]
        [InlineData(-301, false)]
        [InlineData(301, false)]
        public void Signing_time_must_be_recent(int offset, bool expected) => Assert.Equal(expected, Check(Header(Now.ToUnixTimeSeconds() + offset)));

        [Fact]
        public void Either_secret_works_while_rotating()
        {
            var t = Now.ToUnixTimeSeconds();
            var other = Header(t, "whsec_old");
            Assert.False(Check(other));
            Assert.True(Check(other + "," + Header(t).Split(',')[1]));
        }

        [Fact]
        public void Changed_body_or_time_is_rejected()
        {
            var t = Now.ToUnixTimeSeconds();
            Assert.False(Check(Header(t), Encoding.UTF8.GetBytes(Encoding.UTF8.GetString(Body) + " ")));
            Assert.False(Check(Header(t).Replace("t=" + t, "t=" + (t + 1))));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("nonsense")]
        [InlineData("t=1760270400")]
        [InlineData("t=1760270400,v1=whk_1:")]
        [InlineData("t=1760270400,v1=nocolon")]
        [InlineData("t=abc,v1=whk_1:00")]
        [InlineData("t=99999999999999999999,v1=whk_1:00")]
        [InlineData("v1=whk_1:00")]
        public void Bad_headers_are_rejected(string header) => Assert.False(Check(header));

        [Fact]
        public void Two_times_are_rejected() => Assert.False(Check("t=1," + Header(Now.ToUnixTimeSeconds())));

        [Fact]
        public void Legacy_header()
        {
            var good = Sign(Encoding.UTF8.GetString(Body), "made-up-key");
            Assert.True(PaystackWebhook.VerifyLegacy(Body, good, "made-up-key"));
            Assert.False(PaystackWebhook.VerifyLegacy(Body, good, "another-key"));
            Assert.False(PaystackWebhook.VerifyLegacy(Body, null, "made-up-key"));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public void A_missing_secret_is_an_error(string secret)
        {
            Assert.Throws<ArgumentException>(() => PaystackWebhook.Verify(Body, "t=1", secret));
            Assert.Throws<ArgumentException>(() => PaystackWebhook.VerifyLegacy(Body, "00", secret));
        }

        [Fact]
        public void Event_can_be_read()
        {
            var e = PaystackWebhook.Parse(Body);
            Assert.Equal("charge.success", e.Event);
            Assert.Equal(6000000000, e.ReadData<Models.Transactions.Data>().id);
        }
    }
}
