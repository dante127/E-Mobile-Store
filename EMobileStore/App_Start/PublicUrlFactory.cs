using System;
using System.Configuration;
using System.Web.Mvc;
using System.Web.Routing;

namespace EMobileStore
{
    /// <summary>
    /// Builds absolute links for email using a configured canonical host rather
    /// than the request Host header, which is untrusted input.
    /// </summary>
    public static class PublicUrlFactory
    {
        public static string Action(UrlHelper url, string actionName, string controllerName, object routeValues)
        {
            var configuredUrl = Environment.GetEnvironmentVariable("EMOBILESTORE_PUBLIC_BASE_URL");
            if (string.IsNullOrWhiteSpace(configuredUrl))
            {
                configuredUrl = ConfigurationManager.AppSettings["PublicBaseUrl"];
            }

            var publicUri = ResolvePublicUri(configuredUrl);
            var actionUrl = url.Action(
                actionName,
                controllerName,
                new RouteValueDictionary(routeValues),
                publicUri.Scheme,
                publicUri.Authority);
            if (string.IsNullOrWhiteSpace(actionUrl))
            {
                throw new InvalidOperationException("Could not generate the configured public email link.");
            }

            return actionUrl;
        }

        public static Uri ResolvePublicUri(string configuredUrl)
        {
            Uri publicUri;
            if (!Uri.TryCreate(configuredUrl, UriKind.Absolute, out publicUri)
                || (publicUri.Scheme != Uri.UriSchemeHttps
                    && !(publicUri.Scheme == Uri.UriSchemeHttp && publicUri.IsLoopback))
                || !string.IsNullOrEmpty(publicUri.UserInfo)
                || !string.IsNullOrEmpty(publicUri.Query)
                || !string.IsNullOrEmpty(publicUri.Fragment))
            {
                throw new InvalidOperationException(
                    "A valid HTTPS PublicBaseUrl (or EMOBILESTORE_PUBLIC_BASE_URL) is required for email links.");
            }

            return publicUri;
        }
    }
}
