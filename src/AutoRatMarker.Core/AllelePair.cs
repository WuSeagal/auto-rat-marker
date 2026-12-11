namespace AutoRatMarker.Core
{
    public readonly struct AllelePair
    {
        public AllelePair(float first, float second)
        {
            First = first;
            Second = second;
        }

        public float First { get; }

        public float Second { get; }
    }
}
