using System;
using Microsoft.AspNetCore.Components.Routing;

namespace AppsByTAP.BlazorFluentUI.Components.Nav
{
    /// <summary>The rule NavItem uses to decide whether it points at the current page, following Blazor's NavLink.</summary>
    internal static class NavLogic
    {
        /// <summary>
        /// True when <paramref name="currentUri"/> matches <paramref name="hrefAbsolute"/>. Query strings and fragments are ignored and
        /// letter case does not matter. All needs the same path (a trailing slash aside); Prefix also matches any page below it.
        /// </summary>
        internal static bool IsActive(string currentUri, string hrefAbsolute, NavLinkMatch match)
        {
            if (string.IsNullOrEmpty(currentUri) || string.IsNullOrEmpty(hrefAbsolute))
            {
                return false;
            }

            string current = TrimSlash(StripQueryAndFragment(currentUri));
            string href = TrimSlash(StripQueryAndFragment(hrefAbsolute));

            if (string.Equals(current, href, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            return match == NavLinkMatch.Prefix
                && current.Length > href.Length
                && current.StartsWith(href, StringComparison.OrdinalIgnoreCase)
                && current[href.Length] == '/';
        }

        private static string StripQueryAndFragment(string uri)
        {
            int end = uri.IndexOfAny(new[] { '?', '#' });
            return end < 0 ? uri : uri.Substring(0, end);
        }

        private static string TrimSlash(string uri) => uri.EndsWith('/') ? uri.TrimEnd('/') : uri;
    }
}
