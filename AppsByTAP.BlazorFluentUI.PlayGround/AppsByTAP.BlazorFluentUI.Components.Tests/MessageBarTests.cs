using AppsByTAP.BlazorFluentUI.Components.MessageBar;
using Xunit;

namespace AppsByTAP.BlazorFluentUI.Components.Tests
{
    public class MessageBarTests
    {
        [Theory]
        [InlineData(MessageBarType.Error, "alert")]
        [InlineData(MessageBarType.Blocked, "alert")]
        [InlineData(MessageBarType.SevereWarning, "alert")]
        [InlineData(MessageBarType.Info, "status")]
        [InlineData(MessageBarType.Success, "status")]
        [InlineData(MessageBarType.Warning, "status")]
        public void UrgentTypesUseAlertRole(MessageBarType type, string role)
        {
            Assert.Equal(role, MessageBar.MessageBar.RoleFor(type));
        }

        [Theory]
        [InlineData(MessageBarType.Info, "info")]
        [InlineData(MessageBarType.Error, "error")]
        [InlineData(MessageBarType.Blocked, "blocked")]
        [InlineData(MessageBarType.SevereWarning, "severe-warning")]
        [InlineData(MessageBarType.Success, "success")]
        [InlineData(MessageBarType.Warning, "warning")]
        public void EveryTypeHasItsOwnCssClass(MessageBarType type, string cssClass)
        {
            Assert.Equal(cssClass, MessageBar.MessageBar.TypeCssClass(type));
        }
    }
}
