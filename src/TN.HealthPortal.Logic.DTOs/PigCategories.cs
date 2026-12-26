namespace TN.HealthPortal.Logic.DTOs
{
    // The pig categories to choose from for a new scheme: three fixed ones, and any other the farm already uses.
    public static class PigCategories
    {
        private static readonly string[] Defaults = { "Gilts", "Sows", "Piglets" };

        public static IEnumerable<string> ForFarm(IEnumerable<string> existing) =>
            Defaults.Union(existing);
    }
}
