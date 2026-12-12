//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Algorithm.TattooUpgradeService
{
    /// <summary>
    /// Provides the costs and odds of upgrading a tattoo from +0 to +9, as the tattooist's upgrade window lists them.
    /// </summary>
    public class TattooUpgradeService : ITattooUpgradeService
    {
        internal static readonly byte[] SuccessRate = { 80, 60, 50, 35, 20, 10, 5, 2, 1 };
        internal static readonly byte[] MajorFailureRate = { 0, 10, 15, 25, 30, 35, 50, 70, 90 };
        internal static readonly long[] GoldCost = { 30000, 67000, 140000, 230000, 380000, 540000, 770000, 960000, 1200000 };
        internal static readonly short[] LoaRunicPowderCost = { 17, 19, 21, 25, 30, 35, 60, 80, 100 };
        internal static readonly short[] MoritiusObsidianCost = { 7, 10, 13, 16, 20, 25, 30, 40, 80 };
        internal static readonly short[] OccultBonePowderCost = { 6, 7, 8, 9, 10, 12, 20, 30, 40 };
        internal static readonly short[] JadeCost = { 0, 0, 0, 15, 20, 25, 20, 25, 40 };

        // The last material changes with the level: Fernon's Magic Crystal towards +6 and +7, then Spirit King Fragments.
        internal static readonly short[] FernonMagicCrystalCost = { 0, 0, 0, 0, 0, 3, 4, 0, 0 };
        internal static readonly short[] SpiritKingFragmentCost = { 0, 0, 0, 0, 0, 0, 0, 3, 4 };

        /// <inheritdoc />
        public byte MaxLevel => Constants.MaxTattooLevel;

        /// <inheritdoc />
        public byte GetSuccessRate(byte level) => SuccessRate[level];

        /// <inheritdoc />
        public byte GetMajorFailureRate(byte level) => MajorFailureRate[level];

        /// <inheritdoc />
        public byte GetFailureRate(byte level) => (byte)(100 - SuccessRate[level] - MajorFailureRate[level]);

        /// <inheritdoc />
        public long GetGoldCost(byte level) => GoldCost[level];

        /// <inheritdoc />
        public short GetMaterialCost(byte level, TattooUpgradeMaterial material) => material switch
        {
            TattooUpgradeMaterial.LoaRunicPowder => LoaRunicPowderCost[level],
            TattooUpgradeMaterial.MoritiusObsidian => MoritiusObsidianCost[level],
            TattooUpgradeMaterial.OccultBonePowder => OccultBonePowderCost[level],
            TattooUpgradeMaterial.Jade => JadeCost[level],
            TattooUpgradeMaterial.FernonMagicCrystal => FernonMagicCrystalCost[level],
            TattooUpgradeMaterial.SpiritKingFragment => SpiritKingFragmentCost[level],
            _ => 0,
        };
    }
}
