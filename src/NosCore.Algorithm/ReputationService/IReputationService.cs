//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Shared.Enumerations;

namespace NosCore.Algorithm.ReputationService
{
    /// <summary>
    /// Service for calculating reputation levels and thresholds
    /// </summary>
    public interface IReputationService
    {
        /// <summary>
        /// Gets the reputation level type based on a reputation value
        /// </summary>
        /// <param name="reputation">The reputation value</param>
        /// <returns>The reputation level type</returns>
        ReputationType GetLevelFromReputation(long reputation);

        /// <summary>
        /// Gets the reputation value range for a specific reputation level
        /// </summary>
        /// <param name="level">The reputation level type</param>
        /// <returns>A tuple containing the minimum and maximum reputation values for the level</returns>
        (long, long) GetReputation(ReputationType level);

        /// <summary>
        /// Gets the reputation a player killed by another player loses, and the killer gains
        /// </summary>
        /// <param name="reputation">The reputation of the player who died</param>
        /// <param name="level">The level of the player who died</param>
        /// <returns>The reputation transferred to the killer</returns>
        long GetPvpDeathLoss(long reputation, byte level);

        /// <summary>
        /// Gets the reputation a player earns for killing a monster on an open map
        /// </summary>
        /// <param name="monsterLevel">The level of the monster</param>
        /// <returns>The reputation earned</returns>
        long GetMonsterKillReputation(byte monsterLevel);

        /// <summary>
        /// Gets the reputation a player earns for clearing a time-space again
        /// </summary>
        /// <param name="firstClearReputation">The reputation the first clear pays</param>
        /// <param name="levelPenalty">The percentage of the score lost for being above the time-space's level, from 0 to 100</param>
        /// <returns>A fifth of the first clear's reputation, or nothing when the player is far too high for it</returns>
        long GetRepeatClearReputation(long firstClearReputation, byte levelPenalty);
    }
}