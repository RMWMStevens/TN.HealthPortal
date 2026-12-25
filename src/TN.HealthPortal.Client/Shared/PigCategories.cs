namespace TN.HealthPortal.Client.Shared
{
    // The pig categories a protocol line can always use, next to the ones the farm's own schemes already use.
    public static class PigCategories
    {
        private static readonly string[] Defaults = { "Gilts", "Sows", "Piglets" };

        public static IEnumerable<string> ForFarm(IEnumerable<string> existing) =>
            Defaults.Union(existing);
    }
}
