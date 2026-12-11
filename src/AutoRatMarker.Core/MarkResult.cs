namespace AutoRatMarker.Core
{
    public readonly struct MarkResult
    {
        public static readonly MarkResult None = new MarkResult(false, false, false, false);

        public MarkResult(bool red, bool green, bool yellow, bool weightCheck)
        {
            Red = red;
            Green = green;
            Yellow = yellow;
            WeightCheck = weightCheck;
        }

        public bool Red { get; }

        public bool Green { get; }

        public bool Yellow { get; }

        public bool WeightCheck { get; }

        public override string ToString()
        {
            return $"Red={Red}, Green={Green}, Yellow={Yellow}, WeightCheck={WeightCheck}";
        }
    }
}
