using AppsByTAP.BlazorFluentUI.Components.Dialog;
using System;
using System.Threading.Tasks;
using Xunit;

namespace AppsByTAP.BlazorFluentUI.Components.Tests
{
    public class DialogServiceTests
    {
        [Fact]
        public async Task ShowAsync_WithoutHost_Throws()
        {
            var service = new DialogService();

            await Assert.ThrowsAsync<InvalidOperationException>(() => service.ConfirmAsync("Delete", "Sure?"));
        }

        [Fact]
        public async Task Close_CompletesResultAndRemovesDialog()
        {
            var service = new DialogService();
            service.AttachHost();
            var changes = 0;
            service.DialogsChanged += () => changes++;

            var result = service.ConfirmAsync("Delete", "Sure?", "Delete", "Keep");
            var request = Assert.Single(service.OpenDialogs);

            Assert.False(result.IsCompleted);
            Assert.Equal("Delete", request.Options.ConfirmText);
            Assert.Equal("Keep", request.Options.CancelText);

            service.Close(request, true);

            Assert.True(await result);
            Assert.Empty(service.OpenDialogs);
            Assert.Equal(2, changes);
        }

        [Fact]
        public async Task Close_IgnoresSecondCallAndUnknownRequests()
        {
            var service = new DialogService();
            service.AttachHost();
            var result = service.ConfirmAsync("A", "B");
            var request = service.OpenDialogs[0];

            service.Close(request, false);
            service.Close(request, true);
            service.Close(null, true);

            Assert.False(await result);
        }

        [Fact]
        public void AlertAsync_HasNoCancelButtonAndUsesAlertRole()
        {
            var service = new DialogService();
            service.AttachHost();

            _ = service.AlertAsync("Saved", "Your changes were saved.", "Got it");
            var options = service.OpenDialogs[0].Options;

            Assert.Null(options.CancelText);
            Assert.Equal("Got it", options.ConfirmText);
            Assert.True(options.IsAlert);
        }

        [Fact]
        public async Task DetachingLastHost_CompletesOpenDialogsWithFalse()
        {
            var service = new DialogService();
            service.AttachHost();
            service.AttachHost();
            var result = service.ConfirmAsync("A", "B");

            service.DetachHost();
            Assert.False(result.IsCompleted);

            service.DetachHost();
            Assert.False(await result);
            Assert.Empty(service.OpenDialogs);
        }

        [Fact]
        public async Task Dialogs_StackNewestLast()
        {
            var service = new DialogService();
            service.AttachHost();
            var first = service.ConfirmAsync("First", "1");
            var second = service.ConfirmAsync("Second", "2");

            Assert.Equal("Second", service.OpenDialogs[1].Options.Title);

            service.Close(service.OpenDialogs[1], true);
            Assert.Equal("First", Assert.Single(service.OpenDialogs).Options.Title);
            Assert.True(await second);
            Assert.False(first.IsCompleted);
        }
    }
}
