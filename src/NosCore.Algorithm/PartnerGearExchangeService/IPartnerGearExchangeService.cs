//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Algorithm.PartnerGearExchangeService
{
    /// <summary>
    /// Service for what turning a player's weapon or armour into a partner's costs
    /// </summary>
    public interface IPartnerGearExchangeService
    {
        /// <summary>
        /// Gets the gold the exchange costs
        /// </summary>
        /// <param name="level">The level of the weapon or armour</param>
        /// <returns>The gold cost</returns>
        long GetGoldCost(byte level);

        /// <summary>
        /// Gets the amount of River Sand the exchange costs
        /// </summary>
        /// <param name="level">The level of the weapon or armour</param>
        /// <returns>The sand cost</returns>
        short GetSandCost(byte level);
    }
}
