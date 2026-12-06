//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Algorithm.SpPerfectionService
{
    /// <summary>
    /// Service for retrieving what perfecting a specialist card costs, how likely each attempt is to succeed and how many points a success adds
    /// </summary>
    public interface ISpPerfectionService
    {
        /// <summary>
        /// Gets the highest perfection a specialist card can reach
        /// </summary>
        byte MaxPerfection { get; }

        /// <summary>
        /// Gets the chance that an attempt from a specific perfection succeeds
        /// </summary>
        /// <param name="perfection">The card's current perfection</param>
        /// <returns>The success rate as a percentage</returns>
        byte GetSuccessRate(byte perfection);

        /// <summary>
        /// Gets the gold cost of an attempt from a specific perfection
        /// </summary>
        /// <param name="perfection">The card's current perfection</param>
        /// <returns>The gold cost</returns>
        long GetGoldCost(byte perfection);

        /// <summary>
        /// Gets the number of perfection stones an attempt from a specific perfection consumes
        /// </summary>
        /// <param name="perfection">The card's current perfection</param>
        /// <returns>The stone cost</returns>
        short GetStoneCost(byte perfection);

        /// <summary>
        /// Gets the fewest points a successful attempt from a specific perfection adds to the rolled stat
        /// </summary>
        /// <param name="perfection">The card's current perfection</param>
        /// <returns>The minimum gain</returns>
        byte GetMinimumGain(byte perfection);

        /// <summary>
        /// Gets the most points a successful attempt from a specific perfection adds to the rolled stat
        /// </summary>
        /// <param name="perfection">The card's current perfection</param>
        /// <returns>The maximum gain</returns>
        byte GetMaximumGain(byte perfection);

        /// <summary>
        /// Gets the attack a card's perfection attack points add while it is worn and transformed
        /// </summary>
        /// <param name="points">The card's perfection attack points</param>
        /// <returns>The attack added to the minimum and maximum damage</returns>
        int GetAttackBonus(byte points);

        /// <summary>
        /// Gets the defence a card's perfection defence points add while it is worn and transformed
        /// </summary>
        /// <param name="points">The card's perfection defence points</param>
        /// <returns>The defence added to the melee, ranged and magic defence</returns>
        int GetDefenceBonus(byte points);

        /// <summary>
        /// Gets the HP and the MP a card's perfection HP/MP points add while it is worn and transformed
        /// </summary>
        /// <param name="points">The card's perfection HP/MP points</param>
        /// <returns>The maximum HP added, and the same maximum MP</returns>
        int GetHpMpBonus(byte points);
    }
}
