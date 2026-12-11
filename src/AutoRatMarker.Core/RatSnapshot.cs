using System.Collections.Generic;

namespace AutoRatMarker.Core
{
    public sealed class RatSnapshot
    {
        private readonly Dictionary<Trait, AllelePair> alleles = new Dictionary<Trait, AllelePair>();

        public float Weight { get; set; }

        public bool IsDiseased { get; set; }

        public bool IsStarving { get; set; }

        public bool IsDead { get; set; }

        public RatSnapshot SetAlleles(Trait trait, float first, float second)
        {
            alleles[trait] = new AllelePair(first, second);
            return this;
        }

        public bool TryGetAlleles(Trait trait, out AllelePair pair)
        {
            return alleles.TryGetValue(trait, out pair);
        }
    }
}
