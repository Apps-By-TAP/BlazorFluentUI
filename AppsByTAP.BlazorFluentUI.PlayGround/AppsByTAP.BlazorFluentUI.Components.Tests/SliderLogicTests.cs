using AppsByTAP.BlazorFluentUI.Components.Slider;
using Xunit;

namespace AppsByTAP.BlazorFluentUI.Components.Tests
{
    public class SliderLogicTests
    {
        [Theory]
        [InlineData(-5, 0)]
        [InlineData(150, 100)]
        [InlineData(42, 42)]
        public void WholeValuesAreClampedToTheRange(double value, double expected)
        {
            Assert.Equal(expected, SliderLogic.Normalize(value, 0, 100, 1, SliderType.Whole, 0));
        }

        [Fact]
        public void ValuesSnapToTheNearestStepFromTheMinimum()
        {
            Assert.Equal(15, SliderLogic.Normalize(13, 5, 100, 5, SliderType.Whole, 0));
            Assert.Equal(20, SliderLogic.Normalize(17.5, 5, 100, 5, SliderType.Whole, 0));
        }

        [Fact]
        public void TheLastStepNeverPassesTheMaximum()
        {
            // 0, 3, 6, 9 fit; 10 would round up to 12.
            Assert.Equal(9, SliderLogic.Normalize(10, 0, 10, 3, SliderType.Whole, 0));
        }

        [Fact]
        public void DecimalsAreRoundedToRoundingPlaces()
        {
            Assert.Equal(0.35, SliderLogic.Normalize(0.3456, 0, 1, 0.01, SliderType.Decimal, 2));
            Assert.Equal(0.3, SliderLogic.Normalize(0.3412, 0, 1, 0.01, SliderType.Decimal, 1));
        }

        [Fact]
        public void TicksWinOverIncrementWhenSnapping()
        {
            Assert.Equal(25, SliderLogic.Step(SliderType.Whole, 1, true, 25));
            Assert.Equal(1, SliderLogic.Step(SliderType.Whole, 1, false, 25));
            Assert.Equal(1, SliderLogic.Step(SliderType.Whole, 0, false, 25));
            Assert.Equal(1, SliderLogic.Step(SliderType.Whole, 0.2, false, 0));
        }

        [Fact]
        public void AReversedRangeIsTreatedAsOrdered()
        {
            Assert.Equal(10, SliderLogic.Normalize(-3, 100, 10, 1, SliderType.Whole, 0));
            Assert.Equal(50, SliderLogic.Percent(55, 100, 10), 6);
        }

        [Fact]
        public void ARangeThumbStopsAtTheOtherThumb()
        {
            Assert.Equal((60.0, 60.0), SliderLogic.MoveThumb(true, 75, 20, 60));
            Assert.Equal((20.0, 20.0), SliderLogic.MoveThumb(false, 5, 20, 60));
            Assert.Equal((30.0, 60.0), SliderLogic.MoveThumb(true, 30, 20, 60));
        }

        [Fact]
        public void TicksIncludeBothEnds()
        {
            Assert.Equal(new[] { 0d, 25, 50, 75, 100 }, SliderLogic.Ticks(0, 100, 25));
            Assert.Equal(new[] { 0d, 30, 60, 90, 100 }, SliderLogic.Ticks(0, 100, 30));
        }

        [Fact]
        public void TooManyTicksAreNotDrawn()
        {
            Assert.Empty(SliderLogic.Ticks(0, 1000, 1));
            Assert.Empty(SliderLogic.Ticks(0, 100, 0));
        }
    }
}
