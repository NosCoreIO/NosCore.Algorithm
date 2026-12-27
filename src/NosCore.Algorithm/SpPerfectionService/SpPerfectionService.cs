//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Algorithm.SpPerfectionService
{
    /// <summary>
    /// Provides what perfecting a specialist card costs, how likely each attempt is to succeed and how many points a success adds.
    /// The values change every 20 points of perfection.
    /// </summary>
    public class SpPerfectionService : ISpPerfectionService
    {
        private const byte TierSize = 20;
        private const byte FirstVaryingPerfection = 80;
        private const int AttackPerPoint = 10;
        private const int DefencePerPoint = 10;
        private const int HpMpPerPoint = 100;

        internal static readonly byte[] SuccessRate = { 50, 40, 30, 20, 10 };
        internal static readonly long[] GoldCost = { 5000, 10000, 20000, 50000, 100000 };
        internal static readonly short[] StoneCost = { 1, 2, 3, 4, 5 };
        internal static readonly byte[] Gain = { 1, 1, 1, 2, 3 };

        /// <inheritdoc />
        public byte MaxPerfection => Constants.MaxSpPerfection;

        /// <inheritdoc />
        public byte GetSuccessRate(byte perfection) => SuccessRate[Tier(perfection)];

        /// <inheritdoc />
        public long GetGoldCost(byte perfection) => GoldCost[Tier(perfection)];

        /// <inheritdoc />
        public short GetStoneCost(byte perfection) => StoneCost[Tier(perfection)];

        /// <inheritdoc />
        public byte GetGain(byte perfection, double roll)
        {
            var gain = Gain[Tier(perfection)];
            if (perfection < FirstVaryingPerfection || roll < 0.5)
            {
                return gain;
            }

            return (byte)(roll < 0.8 ? gain + 1 : gain + 2);
        }

        /// <inheritdoc />
        public int GetAttackBonus(byte points) => points * AttackPerPoint;

        /// <inheritdoc />
        public int GetDefenceBonus(byte points) => points * DefencePerPoint;

        /// <inheritdoc />
        public int GetHpMpBonus(byte points) => points * HpMpPerPoint;

        private static int Tier(byte perfection) => perfection / TierSize;
    }
}
