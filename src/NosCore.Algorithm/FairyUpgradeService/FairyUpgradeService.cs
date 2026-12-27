//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using System.Collections.Generic;
using System.Linq;

namespace NosCore.Algorithm.FairyUpgradeService
{
    /// <summary>
    /// Provides the costs, odds and options of upgrading a fairy from +0 to +9 and of enchanting it.
    /// </summary>
    public class FairyUpgradeService : IFairyUpgradeService
    {
        internal static readonly double[] SuccessRate = { 65, 50, 40, 30, 16, 8, 6.5, 5, 2.5 };
        internal static readonly double[] OverchargeRate = { 0, 0, 0, 20, 40, 60, 65, 70, 75 };
        internal static readonly short[] PerfumeCost = { 0, 10, 10, 20, 40, 80, 120, 160, 180, 200 };

        // The client shows no odds for the ranks. These are estimates from what players rolled.
        internal static readonly double[] RankWeight = { 18, 35, 25, 14, 0.8 };

        // By option type, then by rank.
        internal static readonly (int Minimum, int Maximum)[][] ValueRange =
        {
            new[] { (200, 500), (400, 1200), (1020, 2200), (2010, 3480), (3980, 6500) },
            new[] { (210, 500), (400, 1200), (1080, 2190), (2070, 3480), (4190, 6500) },
            new[] { (1, 1), (1, 4), (2, 5), (4, 7), (9, 14) },
            new[] { (1, 1), (2, 6), (4, 10), (8, 14), (16, 25) },
            new[] { (1, 1), (1, 4), (2, 5), (4, 7), (10, 14) },
            new[] { (6, 6), (8, 16), (15, 42), (40, 65), (93, 130) },
            new[] { (2, 2), (2, 6), (4, 10), (8, 14), (15, 25) },
            new[] { (1, 1), (1, 3), (1, 4), (3, 5), (7, 13) },
            new[] { (1, 1), (1, 3), (1, 4), (3, 5), (7, 13) },
            new[] { (1, 1), (1, 3), (1, 4), (3, 5), (7, 13) },
            new[] { (1, 1), (1, 3), (1, 4), (3, 5), (7, 12) },
            new[] { (1, 1), (1, 3), (1, 4), (3, 5), (7, 13) },
            new[] { (1, 1), (1, 3), (1, 4), (3, 5), (7, 13) },
            new[] { (1, 1), (2, 4), (4, 10), (8, 14), (16, 25) },
            new[] { (1, 1), (1, 4), (2, 5), (4, 5), (7, 13) },
            new[] { (1, 1), (1, 4), (2, 5), (4, 5), (7, 13) },
            new[] { (12, 12), (16, 32), (30, 82), (81, 130), (163, 250) },
            new[] { (1, 1), (2, 6), (4, 10), (8, 14), (15, 25) },
            new[] { (1, 1), (1, 4), (2, 5), (4, 7), (8, 14) },
            new[] { (1, 1), (1, 3), (3, 5), (4, 7), (8, 14) },
            new[] { (1, 1), (1, 4), (2, 5), (4, 7), (10, 14) },
        };

        private const byte FirstPowerfulShardLevel = 6;

        private static readonly IReadOnlyList<FairyOptionType>[] OptionTypes =
        {
            Enumerable.Range(1, 6).Select(type => (FairyOptionType)type).ToArray(),
            Enumerable.Range(7, 7).Select(type => (FairyOptionType)type).ToArray(),
            Enumerable.Range(14, 8).Select(type => (FairyOptionType)type).ToArray(),
        };

        /// <inheritdoc />
        public byte MaxLevel => Constants.MaxFairyUpgradeLevel;

        /// <inheritdoc />
        public long UpgradeGoldCost => 250000;

        /// <inheritdoc />
        public long EnchantmentGoldCost => 10000;

        /// <inheritdoc />
        public short EnchantmentCrystalCost => 2;

        /// <inheritdoc />
        public double GetSuccessRate(byte level) => SuccessRate[level];

        /// <inheritdoc />
        public double GetOverchargeRate(byte level) => OverchargeRate[level];

        /// <inheritdoc />
        public double GetFailureRate(byte level) => 100 - SuccessRate[level] - OverchargeRate[level];

        /// <inheritdoc />
        public short GetUpgradeMaterialCost(byte level, FairyUpgradeMaterial material) => material switch
        {
            FairyUpgradeMaterial.MysticPowerCrystal => 15,
            FairyUpgradeMaterial.TimeSpaceShard => (short)(level < FirstPowerfulShardLevel ? 1 : 0),
            FairyUpgradeMaterial.PowerfulTimeSpaceShard => (short)(level < FirstPowerfulShardLevel ? 0 : 1),
            _ => 0,
        };

        /// <inheritdoc />
        public IReadOnlyList<FairyOptionType> GetOptionTypes(byte level) => OptionTypes[level / 3];

        /// <inheritdoc />
        public double GetRankWeight(FairyOptionRank rank) => RankWeight[(int)rank - 1];

        /// <inheritdoc />
        public byte? GetMaximumCount(FairyOptionRank rank) => rank >= FairyOptionRank.B ? 2 : null;

        /// <inheritdoc />
        public (int Minimum, int Maximum) GetValueRange(FairyOptionType type, FairyOptionRank rank) => ValueRange[(int)type - 1][(int)rank - 1];

        /// <inheritdoc />
        public int GetValueStep(FairyOptionType type) => type is FairyOptionType.HpIncreased or FairyOptionType.MpIncreased ? 10 : 1;

        /// <inheritdoc />
        public short GetPerfumeCost(byte level) => PerfumeCost[level];

        /// <inheritdoc />
        public long PerfumeGoldCost => 1000;
    }
}
