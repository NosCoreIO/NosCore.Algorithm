//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Algorithm.LevelPenaltyService
{
    /// <summary>
    /// Service for reducing the rewards of monsters far below the player's level
    /// </summary>
    public interface ILevelPenaltyService
    {
        /// <summary>
        /// Gets the multiplier applied to the experience of a monster
        /// </summary>
        /// <param name="playerLevel">The level the experience is for (level, job level or hero level)</param>
        /// <param name="monsterLevel">The monster's level</param>
        /// <returns>A multiplier between 0 and 1</returns>
        double GetExperiencePenalty(byte playerLevel, byte monsterLevel);

        /// <summary>
        /// Gets the multiplier applied to the experience of a monster of Act 6 or a later act, where the same steps start 5 levels later
        /// </summary>
        /// <param name="playerLevel">The player's level</param>
        /// <param name="monsterLevel">The monster's level</param>
        /// <returns>A multiplier between 0 and 1</returns>
        double GetLateActExperiencePenalty(byte playerLevel, byte monsterLevel);

        /// <summary>
        /// Gets the multiplier applied to the chance of a monster dropping gold
        /// </summary>
        /// <param name="playerLevel">The player's level</param>
        /// <param name="monsterLevel">The monster's level</param>
        /// <returns>A multiplier between 0 and 1</returns>
        double GetGoldPenalty(byte playerLevel, byte monsterLevel);

        /// <summary>
        /// Gets the job experience multiplier for killing a monster, which high-level monsters give whole whatever the gap
        /// </summary>
        /// <param name="playerLevel">The player's level</param>
        /// <param name="monsterLevel">The killed monster's level</param>
        /// <returns>The multiplier</returns>
        double GetJobExperiencePenalty(byte playerLevel, byte monsterLevel);

        /// <summary>
        /// Tells whether a kill earns the player's fairy any experience, which takes a monster near the player's level
        /// </summary>
        /// <param name="playerLevel">The player's level</param>
        /// <param name="monsterLevel">The killed monster's level</param>
        /// <returns>Whether the fairy earns experience</returns>
        bool GivesFairyExperience(byte playerLevel, byte monsterLevel);

        /// <summary>
        /// Gets the multiplier the gap between two champion levels applies to champion experience, on top of the one between levels
        /// </summary>
        /// <param name="playerHeroLevel">The player's champion level</param>
        /// <param name="monsterHeroLevel">The monster's champion level, 0 for a monster without one, which has no such gap</param>
        /// <returns>A multiplier between 0 and 1</returns>
        double GetHeroLevelPenalty(byte playerHeroLevel, byte monsterHeroLevel);
    }
}
