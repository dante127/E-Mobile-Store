using System;
using NUnit.Framework;

namespace EMobileStore.Tests
{
    [TestFixture]
    public class PublicUrlFactoryTests
    {
        [Test]
        public void ResolvePublicUri_AcceptsConfiguredHttpsOrigin()
        {
            var uri = PublicUrlFactory.ResolvePublicUri("https://store.example.com");

            Assert.AreEqual("https", uri.Scheme);
            Assert.AreEqual("store.example.com", uri.Authority);
        }

        [TestCase("http://store.example.com")]
        [TestCase("https://user:password@store.example.com")]
        [TestCase("https://store.example.com/?next=other.example")]
        [TestCase("https://store.example.com/#fragment")]
        [TestCase("not-a-url")]
        public void ResolvePublicUri_RejectsUntrustedOrMalformedOrigins(string value)
        {
            Assert.Throws<InvalidOperationException>(
                () => PublicUrlFactory.ResolvePublicUri(value));
        }

        [Test]
        public void ResolvePublicUri_AllowsLoopbackHttpForDevelopment()
        {
            var uri = PublicUrlFactory.ResolvePublicUri("http://localhost:5000");

            Assert.AreEqual(Uri.UriSchemeHttp, uri.Scheme);
            Assert.IsTrue(uri.IsLoopback);
        }
    }
}
