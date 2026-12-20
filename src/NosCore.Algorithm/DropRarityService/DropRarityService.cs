//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Algorithm.DropRarityService
{
    /// <inheritdoc />
    public class DropRarityService : IDropRarityService
    {
        private static readonly (double Threshold, sbyte Rarity)[] Thresholds =
        [
            (2, 7), (3, 6), (5, 5), (10, 4), (15, 3), (30, 2), (40, 1), (60, 0), (70, -1), (80, -2),
        ];

        /// <inheritdoc />
        public sbyte GetRarity(double roll)
        {
            foreach (var (threshold, rarity) in Thresholds)
            {
                if (roll < threshold)
                {
                    return rarity;
                }
            }

            return 0;
        }
    }
}
