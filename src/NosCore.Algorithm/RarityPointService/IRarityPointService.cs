//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Algorithm.RarityPointService
{
    /// <summary>
    /// Service for the stat points an equipment's rarity adds. Every roll is in [0, 1).
    /// </summary>
    public interface IRarityPointService
    {
        /// <summary>
        /// Gets the points an item of a given rarity and level adds to its stats
        /// </summary>
        /// <param name="rarity">The item's rarity</param>
        /// <param name="itemLevel">The item's level, or its champion level for champion equipment</param>
        /// <param name="isChampion">Whether the item is champion equipment</param>
        /// <param name="roll">The roll that decides how much a rarity 8 is worth; the other rarities do not vary</param>
        /// <returns>The rarity points, negative for a negative rarity</returns>
        int GetRarityPoint(sbyte rarity, byte itemLevel, bool isChampion, double roll);

        /// <summary>
        /// Gets the stat one point of a weapon goes to
        /// </summary>
        /// <param name="roll">The roll</param>
        /// <returns>The damage or the hit rate</returns>
        RarityStat GetWeaponStat(double roll);

        /// <summary>
        /// Gets the stat one point of an armour goes to
        /// </summary>
        /// <param name="roll">The roll</param>
        /// <returns>One of the three defences or the dodge</returns>
        RarityStat GetArmourStat(double roll);
    }
}
