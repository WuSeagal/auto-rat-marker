using System;

namespace AutoRatMarker.Core
{
    public sealed class TraitRule : IEquatable<TraitRule>
    {
        public bool RedEnabled { get; set; }

        public float RedThreshold { get; set; }

        public bool GreenEnabled { get; set; }

        public float GreenThreshold { get; set; }

        public bool Equals(TraitRule other)
        {
            return other != null
                && RedEnabled == other.RedEnabled
                && RedThreshold.Equals(other.RedThreshold)
                && GreenEnabled == other.GreenEnabled
                && GreenThreshold.Equals(other.GreenThreshold);
        }

        public override bool Equals(object obj)
        {
            return Equals(obj as TraitRule);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(RedEnabled, RedThreshold, GreenEnabled, GreenThreshold);
        }

        public override string ToString()
        {
            return $"red {RedEnabled} {RedThreshold}, green {GreenEnabled} {GreenThreshold}";
        }
    }
}
