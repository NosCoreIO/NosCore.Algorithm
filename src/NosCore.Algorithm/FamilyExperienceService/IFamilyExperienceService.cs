//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Algorithm.FamilyExperienceService
{
    /// <summary>
    /// Service for calculating family experience requirements
    /// </summary>
    public interface IFamilyExperienceService
    {
        /// <summary>
        /// Gets the experience a family needs to leave a specific level
        /// </summary>
        /// <param name="level">The family level</param>
        /// <returns>The experience required</returns>
        uint GetFamilyExperience(byte level);

        /// <summary>
        /// Gets the experience a family earns when a member reaches a level
        /// </summary>
        /// <param name="level">The level reached</param>
        /// <returns>The experience earned, 0 for a level that gives none</returns>
        int GetLevelUpExperience(byte level);

        /// <summary>
        /// Gets the multiplier a family experience boost applies
        /// </summary>
        int BoostMultiplier { get; }
    }
}
