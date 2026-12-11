using System;

namespace AutoRatMarker.Core
{
    public static class DisplayRounding
    {
        public static long GeneHundredths(float gene)
        {
            var scaled = (float)(gene * 100f);
            return (long)Math.Round(scaled);
        }

        public static int WholeGrams(float weight)
        {
            return (int)Math.Round(weight);
        }

        public static long ThresholdHundredths(float threshold)
        {
            return (long)Math.Round((decimal)threshold * 100m);
        }
    }
}
