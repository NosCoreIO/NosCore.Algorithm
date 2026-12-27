//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Algorithm.ItemDropPenaltyService
{
    /// <summary>
    /// Service for reducing the item drops of low-level monsters far below the player's level
    /// </summary>
    public interface IItemDropPenaltyService
    {
        /// <summary>
        /// Gets the multiplier applied to the chance of each item only this kind of monster drops, which high-level monsters keep whole whatever the gap
        /// </summary>
        /// <param name="playerLevel">The player's level</param>
        /// <param name="monsterLevel">The monster's level</param>
        /// <returns>A multiplier between 0 and 1</returns>
        double GetMonsterDropPenalty(byte playerLevel, byte monsterLevel);

        /// <summary>
        /// Gets the multiplier applied to the chance of each item every monster of the map drops, which high-level monsters keep whole whatever the gap
        /// </summary>
        /// <param name="playerLevel">The player's level</param>
        /// <param name="monsterLevel">The monster's level</param>
        /// <returns>A multiplier between 0 and 1</returns>
        double GetMapDropPenalty(byte playerLevel, byte monsterLevel);
    }
}
