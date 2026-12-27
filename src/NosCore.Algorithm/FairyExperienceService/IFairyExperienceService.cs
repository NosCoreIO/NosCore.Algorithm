//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Algorithm.FairyExperienceService
{
    /// <summary>
    /// Service for calculating fairy experience requirements
    /// </summary>
    public interface IFairyExperienceService
    {
        /// <summary>
        /// Gets the experience a fairy at a level needs for the next one, the highest level included
        /// </summary>
        /// <param name="level">The fairy level</param>
        /// <returns>The experience required</returns>
        int GetFairyExperience(byte level);

        /// <summary>
        /// Gets the experience a worn fairy earns for one kill
        /// </summary>
        int KillExperience { get; }
    }
}