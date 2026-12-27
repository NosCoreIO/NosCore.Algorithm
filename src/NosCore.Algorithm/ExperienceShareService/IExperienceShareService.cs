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
        /// Gets how much a group member counts when a kill is split: their level plus half their champion level
        /// </summary>
        /// <param name="level">The member's level</param>
        /// <param name="championLevel">The member's champion level, 0 for a character without one</param>
        /// <returns>The member's weight in the split</returns>
        int GetShareWeight(byte level, byte championLevel);

        /// <summary>
        /// Gets the share of a monster's experience, job experience and champion experience a group member receives
        /// </summary>
        /// <param name="memberWeight">The weight of the member receiving the share, from <see cref="GetShareWeight" /></param>
        /// <param name="groupWeight">The sum of the weights of the group members on the monster's map, the receiving member included</param>
        /// <returns>The fraction of the solo experience given to that member</returns>
        double GetExperienceShare(int memberWeight, int groupWeight);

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
