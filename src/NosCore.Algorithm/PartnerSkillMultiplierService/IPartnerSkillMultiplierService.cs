//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Algorithm.PartnerSkillMultiplierService
{
    /// <summary>
    /// Service for retrieving how strongly a partner skill scales with the rank it was learned at
    /// </summary>
    public interface IPartnerSkillMultiplierService
    {
        /// <summary>
        /// Gets the multiplier a partner skill of the given rank applies
        /// </summary>
        /// <param name="rank">The rank, from 1 (F) to 7 (S)</param>
        /// <returns>The multiplier, or 0 for a rank outside that range</returns>
        double GetMultiplier(byte rank);
    }
}
