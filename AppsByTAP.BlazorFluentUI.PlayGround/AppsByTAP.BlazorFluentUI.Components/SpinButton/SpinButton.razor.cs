using AppsByTAP.BlazorFluentUI.Components.Common;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using System;
using System.Threading;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AppsByTAP.BlazorFluentUI.Components.SpinButton
{
    public partial class SpinButton : ComponentBase, IDisposable
    {
        [Parameter]
        public double MinValue { get; set; } = double.MinValue;
        [Parameter]
        public double MaxValue { get; set; } = double.MaxValue;
        [Parameter]
        public SpinButtonType Type { get; set; } = SpinButtonType.Whole;

        private int _wholeValue;
        [Parameter]
        public int WholeValue { get; set; }
        //{
        //    get => _wholeValue;
        //    set
        //    {
        //        if(_wholeValue == value) { return; }

        //        _wholeValue = value;
        //        WholeValueChanged.InvokeAsync(value);
        //        DisplayValue = $"{_wholeValue} {Suffix}";
        //    }
        
        //}

        [Parameter]
        public EventCallback<int> WholeValueChanged { get; set; }

        private double _decimalValue;
        [Parameter]
        public double DecimalValue { get; set; }
        //{
        //    get => _decimalValue;
        //    set
        //    {
        //        if(_decimalValue == value) { return; }

        //        _decimalValue = value;
        //        DecimalValueChanged.InvokeAsync(value);
        //        DisplayValue = $"{_decimalValue} {Suffix}";
        //    }
        //}

        [Parameter]
        public EventCallback<double> DecimalValueChanged { get; set; }
        [Parameter]
        public string Suffix { get; set; }
        [Parameter]
        public string Label { get; set; }
        [Parameter]
        public LabelPosition LabelPosition { get; set; } = LabelPosition.Above;
        [Parameter]
        public double IncrementAmount { get; set; }
        [Parameter]
        public int RoundingPlaces { get; set; } = 1;
        [Parameter]
        public EventCallback<double> OnIncrement { get; set; }
        [Parameter]
        public EventCallback<double> OnDecrement { get; set; }
        [Parameter]
        public string TextFieldWidth { get; set; } = "60px";

        private string _displayValue;
        public string DisplayValue
        {
            get => _displayValue;
            set
            {
                if(value == _displayValue) { return; }

                Regex rex = new Regex(@"[-0-9\.]+");
                Match match = rex.Match(value);

                if(match.Success)
                {
                    string decodedVal = match.Groups[0].Value;

                    if(Suffix is not null)
                        _displayValue = decodedVal + " " + Suffix;

                    if(Type == SpinButtonType.Whole)
                    {
                        if(decodedVal.Contains("."))
                        {
                            decodedVal = Math.Floor(Math.Round(double.Parse(decodedVal), 1)).ToString();
                        }

                        WholeValue = int.Parse(decodedVal);
                        WholeValueChanged.InvokeAsync(WholeValue);
                    }
                    else
                    {
                        if (double.TryParse(decodedVal, out double parsed))
                        {
                            DecimalValue = Math.Round(parsed, RoundingPlaces);
                            decodedVal = DecimalValue.ToString();
                            DecimalValueChanged.InvokeAsync(DecimalValue);
                        }
                    }

                    _displayValue = Suffix is not null ? decodedVal + " " + Suffix : decodedVal;
                }
            }
        }

        protected override void OnParametersSet()
        {
            if(IncrementAmount == 0)
            {
                IncrementAmount = Type == SpinButtonType.Whole ? 1d : .1;
            }

            _displayValue = Type == SpinButtonType.Whole ? WholeValue.ToString() : DecimalValue.ToString();
        }

        private void OnMouseWheel(WheelEventArgs args) => Step(args.DeltaY < 0 ? 1 : -1);

        // Holding an arrow: one step at once, then after RepeatDelayMs a step every RepeatIntervalMs until the limit or release.
        private const int RepeatDelayMs = 400;
        private const int RepeatIntervalMs = 60;
        private CancellationTokenSource _repeatCts;

        private void BeginRepeat(int direction)
        {
            EndRepeat();

            if (!Step(direction))
            {
                return;
            }

            _repeatCts = new CancellationTokenSource();
            _ = RepeatAsync(direction, _repeatCts.Token);
        }

        private async Task RepeatAsync(int direction, CancellationToken token)
        {
            try
            {
                await Task.Delay(RepeatDelayMs, token);

                while (!token.IsCancellationRequested)
                {
                    if (!Step(direction))
                    {
                        break;
                    }

                    await InvokeAsync(StateHasChanged);
                    await Task.Delay(RepeatIntervalMs, token);
                }
            }
            catch (OperationCanceledException)
            {
                // Released or disposed.
            }
        }

        private void EndRepeat()
        {
            _repeatCts?.Cancel();
            _repeatCts?.Dispose();
            _repeatCts = null;
        }

        public void Dispose() => EndRepeat();

        // Moves one IncrementAmount up (direction 1) or down (-1). Returns false when the limit stops it.
        private bool Step(int direction)
        {
            if (Type == SpinButtonType.Whole)
            {
                double next = WholeValue + direction * IncrementAmount;

                if (next < MinValue || next > MaxValue)
                {
                    return false;
                }

                WholeValue += direction * (int)Math.Round(IncrementAmount);
                DisplayValue = WholeValue.ToString();
            }
            else
            {
                double next = DecimalValue + direction * IncrementAmount;

                if (next < MinValue || next > MaxValue)
                {
                    return false;
                }

                DecimalValue += direction * IncrementAmount;
                DisplayValue = DecimalValue.ToString();
            }

            return true;
        }

    }
}
