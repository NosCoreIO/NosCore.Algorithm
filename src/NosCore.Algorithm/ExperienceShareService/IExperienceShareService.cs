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

        /// <summary>
        /// Tells whether a member did enough of the damage to count towards the party bonus
        /// </summary>
        /// <param name="damage">The damage the member dealt</param>
        /// <param name="monsterMaxHp">The monster's maximum HP</param>
        /// <returns>Whether the member counts</returns>
        bool CountsForPartyBonus(long damage, long monsterMaxHp);

        /// <summary>
        /// Gets the multiplier a party earns on a kill it landed the first blow of
        /// </summary>
        /// <param name="fighters">How many members count towards the bonus</param>
        /// <returns>The multiplier, 1 for a lone fighter</returns>
        double GetPartyBonus(int fighters);

        /// <summary>
        /// Gets what the experience of a kill is divided by when somebody else landed the first blow
        /// </summary>
        int LateBlowDivisor { get; }
    }
}
