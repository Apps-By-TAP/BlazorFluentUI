using AppsByTAP.BlazorFluentUI.Components.Toast;
using System;
using System.Collections.Generic;
using Xunit;

namespace AppsByTAP.BlazorFluentUI.Components.Tests
{
    public class ToastServiceTests
    {
        [Fact]
        public void ToastsShownBeforeHost_AppearWhenHostAttaches()
        {
            var service = new ToastService();
            var first = service.ShowInfo("one");
            var second = service.ShowError("two", s => s.Title = "Oops");
            var shown = new List<ToastRequest>();

            Assert.True(service.AttachHost(shown.Add));

            Assert.Equal(new[] { first, second }, shown.ConvertAll(r => r.Id));
            Assert.Equal(ToastLevel.Error, shown[1].Level);
            Assert.Equal("Oops", shown[1].Settings.Title);
            Assert.Empty(service.BufferedIds);
        }

        [Fact]
        public void OnlyFirstHostReceivesToasts_AndDetachingRestoresBuffering()
        {
            var service = new ToastService();
            var shownA = new List<ToastRequest>();
            var shownB = new List<ToastRequest>();
            Action<ToastRequest> hostA = shownA.Add;

            Assert.True(service.AttachHost(hostA));
            Assert.False(service.AttachHost(shownB.Add));

            service.ShowSuccess("saved");
            Assert.Single(shownA);
            Assert.Empty(shownB);

            service.DetachHost(hostA);
            var waiting = service.ShowWarning("later");
            Assert.Equal(new[] { waiting }, service.BufferedIds);
        }

        [Fact]
        public void CloseAndClear_RemoveBufferedToastsAndRaiseEvents()
        {
            var service = new ToastService();
            var info = service.ShowInfo("a");
            service.ShowError("b");
            var custom = service.ShowToast<Microsoft.AspNetCore.Components.Web.PageTitle>();
            Guid? closed = null;
            var clears = new List<(ToastLevel?, bool)>();
            service.CloseRequested += id => closed = id;
            service.ClearRequested += (level, all) => clears.Add((level, all));

            service.Close(info);
            Assert.Equal(info, closed);

            service.ClearToasts(ToastLevel.Error);
            Assert.Equal(new[] { custom }, service.BufferedIds);

            service.ClearCustomToasts();
            Assert.Empty(service.BufferedIds);
            Assert.Equal(new (ToastLevel?, bool)[] { (ToastLevel.Error, false), (null, false) }, clears);
        }

        [Fact]
        public void BufferKeepsOnlyTheNewestFifty()
        {
            var service = new ToastService();
            Guid firstKept = Guid.Empty;

            for (var i = 0; i < 60; i++)
            {
                var id = service.ShowInfo($"toast {i}");
                if (i == 10) firstKept = id;
            }

            Assert.Equal(50, service.BufferedIds.Count);
            Assert.Equal(firstKept, service.BufferedIds[0]);
        }

        [Fact]
        public void CustomToast_CarriesComponentTypeAndParameters()
        {
            var service = new ToastService();
            ToastRequest shown = null;
            service.AttachHost(r => shown = r);

            service.ShowToast<Microsoft.AspNetCore.Components.Web.PageTitle>(new ToastParameters().Add("A", 1).Add("A", 2));

            Assert.True(shown.IsCustom);
            Assert.Null(shown.Level);
            Assert.Equal(2, shown.Parameters["A"]);
            Assert.Equal(1, shown.Parameters.Count);
        }

        [Theory]
        [InlineData(ToastPosition.TopLeft, "top-left")]
        [InlineData(ToastPosition.BottomCenter, "bottom-center")]
        [InlineData(ToastPosition.TopRight, "top-right")]
        public void PositionsMapToCssClasses(ToastPosition position, string css)
        {
            Assert.Equal(css, ToastHost.PositionClass(position));
        }
    }
}
