//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Algorithm.SpExperienceService
{
    /// <summary>
    /// Service for calculating specialist card (SP) experience requirements
    /// </summary>
    public interface ISpExperienceService
    {
        /// <summary>
        /// Gets the experience required for a specialist card to reach a specific level
        /// </summary>
        /// <param name="level">The specialist card level</param>
        /// <param name="isSecondarySp">Whether this is a secondary specialist card</param>
        /// <returns>The experience required</returns>
        long GetSpExperience(byte level, bool isSecondarySp);

        /// <summary>
        /// Gets how many times a killed monster's job experience a worn specialist card earns
        /// </summary>
        /// <param name="level">The specialist card level</param>
        /// <returns>The multiplier</returns>
        int GetKillMultiplier(byte level);

        /// <summary>
        /// Gets what the wearer's job experience from a kill is divided by while the card is worn; a card at the last level, which earns nothing more, leaves it whole
        /// </summary>
        /// <param name="level">The specialist card level</param>
        /// <returns>The divisor</returns>
        int GetJobExperienceDivisor(byte level);

        /// <summary>
        /// Gets the highest specialist card level; levels above it have no entry in the table
        /// </summary>
        byte MaxLevel { get; }
    }
}