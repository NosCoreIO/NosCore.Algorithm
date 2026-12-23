//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Algorithm.GambleService
{
    /// <inheritdoc />
    public class GambleService : IGambleService
    {
        private static readonly double[] Threshold = [0, 40, 30, 15, 10, 5, 3, 2, 1];

        /// <inheritdoc />
        public double GetThreshold(sbyte rarity) => rarity is <= 0 or > Constants.MaxGambleRarity ? 0 : Threshold[rarity];

        /// <inheritdoc />
        public double BlessingAmuletMultiplier => Constants.BlessingAmuletMultiplier;
    }
}
