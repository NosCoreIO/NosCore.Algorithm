//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using System;

namespace NosCore.Algorithm.DropRarityService
{
    /// <inheritdoc />
    public class DropRarityService : IDropRarityService
    {
        private static readonly (double Threshold, sbyte Rarity)[] Thresholds =
        [
            (2, 7), (3, 6), (5, 5), (10, 4), (15, 3), (30, 2), (40, 1), (60, 0), (70, -1), (80, -2),
        ];

        // Rarity i takes a roll of at most the i-th entry.
        private static readonly int[] ReputationShopThresholds = [100, 100, 70, 50, 30, 15, 5, 1];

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

        /// <inheritdoc />
        public int ReputationShopRollRange => Constants.ReputationShopRollRange;

        /// <inheritdoc />
        public sbyte GetReputationShopRarity(int roll) => (sbyte)Array.FindLastIndex(ReputationShopThresholds, threshold => roll <= threshold);
    }
}
