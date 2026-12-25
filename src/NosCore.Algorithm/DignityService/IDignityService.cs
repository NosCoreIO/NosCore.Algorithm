//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Shared.Enumerations;

namespace NosCore.Algorithm.DignityService
{
    /// <summary>
    /// Service for calculating dignity levels and thresholds
    /// </summary>
    public interface IDignityService
    {
        /// <summary>
        /// Gets the dignity level type based on a dignity value
        /// </summary>
        /// <param name="dignity">The dignity value</param>
        /// <returns>The dignity level type</returns>
        DignityType GetLevelFromDignity(short dignity);

        /// <summary>
        /// Gets the dignity value range for a specific dignity level
        /// </summary>
        /// <param name="level">The dignity level type</param>
        /// <returns>A tuple containing the maximum and minimum dignity values for the level</returns>
        (short, short) GetDignity(DignityType level);

        /// <summary>
        /// Gets the dignity lost on dying or failing a time-space
        /// </summary>
        /// <param name="level">The character's level</param>
        /// <returns>The dignity lost: nothing below level 10, otherwise equal to the level up to a cap</returns>
        short GetDignityLoss(byte level);

        /// <summary>
        /// Gets the dignity lost on dying on a normal map, which costs nothing at low levels
        /// </summary>
        /// <param name="level">The character's level</param>
        /// <returns>The dignity lost, the same as <see cref="GetDignityLoss"/></returns>
        short GetDeathDignityLoss(byte level);

        /// <summary>
        /// Gets the multiplier applied to NPC shop prices for a dignity level
        /// </summary>
        /// <param name="level">The buyer's dignity level type</param>
        /// <returns>The price multiplier</returns>
        double GetShopPriceMultiplier(DignityType level);

        /// <summary>
        /// Gets the multiplier applied to NPC shop prices for a dignity level, in Glacernon or elsewhere
        /// </summary>
        /// <param name="level">The buyer's dignity level type</param>
        /// <param name="inGlacernon">Whether the shop stands in Glacernon, where every price is raised</param>
        /// <returns>The price multiplier</returns>
        double GetShopPriceMultiplier(DignityType level, bool inGlacernon);

        /// <summary>
        /// Tells whether killing a monster restores dignity: only one above the character's level does, and not at low levels
        /// </summary>
        /// <param name="level">The character's level</param>
        /// <param name="monsterLevel">The killed monster's level</param>
        /// <returns>Whether the kill restores dignity</returns>
        bool GivesDignity(byte level, byte monsterLevel);

        /// <summary>
        /// Tells whether completed quests and cleared time-spaces give dignity, which they start doing at level 11
        /// </summary>
        /// <param name="level">The character's level</param>
        /// <returns>Whether the character can gain dignity from them</returns>
        bool CanGainDignity(byte level);

        /// <summary>
        /// Gets the dignity a completed quest gives back
        /// </summary>
        short QuestGain { get; }

        /// <summary>
        /// Gets the dignity a cleared time-space gives back
        /// </summary>
        /// <param name="firstClear">Whether the character had never cleared it before</param>
        /// <returns>The dignity gained</returns>
        short GetTimeSpaceGain(bool firstClear);

        /// <summary>
        /// Gets the dignity giving up a time-space that has started costs
        /// </summary>
        /// <param name="level">The character's level</param>
        /// <returns>The dignity lost, the same at every level that loses any</returns>
        short GetGiveUpDignityLoss(byte level);

        /// <summary>
        /// Gets the dignity entering a time-space in loser mode costs
        /// </summary>
        short LoserModeCost { get; }
    }
}
