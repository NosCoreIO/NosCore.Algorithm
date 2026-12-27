//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Algorithm.PartnerGearExchangeService
{
    /// <summary>
    /// Provides the gold and the River Sand turning a player's weapon or armour into a partner's costs
    /// </summary>
    public class PartnerGearExchangeService : IPartnerGearExchangeService
    {
        private const int BaseGold = 2000;
        private const int GoldPerLevel = 300;

        /// <inheritdoc />
        public long GetGoldCost(byte level)
        {
            return BaseGold + level * GoldPerLevel;
        }

        /// <inheritdoc />
        public short GetSandCost(byte level)
        {
            return level;
        }
    }
}
