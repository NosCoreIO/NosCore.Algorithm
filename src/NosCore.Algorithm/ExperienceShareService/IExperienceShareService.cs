//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Algorithm.ExperienceShareService
{
    /// <summary>
    /// Service for splitting monster experience between the members of a group
    /// </summary>
    public interface IExperienceShareService
    {
        /// <summary>
        /// Gets the share of a monster's experience and job experience a group member receives
        /// </summary>
        /// <param name="memberLevel">The level of the member receiving the share</param>
        /// <param name="groupLevelSum">The sum of the levels of the group members on the monster's map, the receiving member included</param>
        /// <returns>The fraction of the solo experience given to that member</returns>
        double GetExperienceShare(byte memberLevel, int groupLevelSum);
    }
}
