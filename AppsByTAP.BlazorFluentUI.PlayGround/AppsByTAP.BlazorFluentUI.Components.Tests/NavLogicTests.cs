using AppsByTAP.BlazorFluentUI.Components.Nav;
using Microsoft.AspNetCore.Components.Routing;
using Xunit;

namespace AppsByTAP.BlazorFluentUI.Components.Tests
{
    public class NavLogicTests
    {
        private const string Base = "https://localhost/";

        [Theory]
        [InlineData("https://localhost/orders", "https://localhost/orders", true)]
        [InlineData("https://localhost/orders/", "https://localhost/orders", true)]
        [InlineData("https://localhost/Orders", "https://localhost/orders", true)]
        [InlineData("https://localhost/orders?page=2#top", "https://localhost/orders", true)]
        [InlineData("https://localhost/orders/42", "https://localhost/orders", false)]
        [InlineData("https://localhost/", "https://localhost/", true)]
        [InlineData("https://localhost/orders", "https://localhost/", false)]
        public void AllNeedsTheSamePage(string current, string href, bool expected)
        {
            Assert.Equal(expected, NavLogic.IsActive(current, href, NavLinkMatch.All));
        }

        [Theory]
        [InlineData("https://localhost/orders/42", "https://localhost/orders", true)]
        [InlineData("https://localhost/orders", "https://localhost/orders", true)]
        [InlineData("https://localhost/ordersarchive", "https://localhost/orders", false)]
        [InlineData("https://localhost/orders/42", "https://localhost/orders/", true)]
        [InlineData("https://localhost/customers", "https://localhost/orders", false)]
        public void PrefixAlsoMatchesPagesBelow(string current, string href, bool expected)
        {
            Assert.Equal(expected, NavLogic.IsActive(current, href, NavLinkMatch.Prefix));
        }

        [Fact]
        public void TheRootWithPrefixMatchesEveryPage()
        {
            // As Blazor's NavLink: use Match="NavLinkMatch.All" for a Home link.
            Assert.True(NavLogic.IsActive(Base + "orders", Base, NavLinkMatch.Prefix));
        }

        [Fact]
        public void MissingValuesNeverMatch()
        {
            Assert.False(NavLogic.IsActive(null, Base, NavLinkMatch.All));
            Assert.False(NavLogic.IsActive(Base, "", NavLinkMatch.Prefix));
        }
    }
}
