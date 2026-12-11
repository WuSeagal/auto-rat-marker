namespace AutoRatMarker.Core
{
    public static class SettingKeys
    {
        public const string YellowWhenDiseased = "yellow.diseased";

        public const string YellowWhenStarving = "yellow.starving";

        public const string YellowWhenDead = "yellow.dead";

        public const string WeightCheckEnabled = "weight";

        public const string WeightThreshold = "weight.at";

        public static string RedEnabled(TraitInfo trait)
        {
            return trait.Key + ".red";
        }

        public static string RedThreshold(TraitInfo trait)
        {
            return trait.Key + ".red.at";
        }

        public static string GreenEnabled(TraitInfo trait)
        {
            return trait.Key + ".green";
        }

        public static string GreenThreshold(TraitInfo trait)
        {
            return trait.Key + ".green.at";
        }
    }
}
