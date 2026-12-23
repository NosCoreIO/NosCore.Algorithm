//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------
namespace NosCore.Algorithm.MonsterGoldService
{
    /// <summary>
    /// Provides the gold a monster is worth
    /// </summary>
    public class MonsterGoldService : IMonsterGoldService
    {
        /// <summary>
        /// Gets the range of gold a monster drops when killed
        /// </summary>
        /// <param name="monsterLevel">The monster's level</param>
        /// <returns>The minimum and maximum gold, both inclusive</returns>
        public (int Min, int Max) GetGoldDrop(byte monsterLevel)
        {
            return (4 * monsterLevel, 12 * monsterLevel);
        }

        // Counted at 235 kills in 452 for the low-level ones that don't chase and 11 in 435 for the rest. No kill
        // near the player's level was counted between monster levels 32 and 67, so the limit may be higher.
        /// <inheritdoc />
        public double GetGoldDropChance(byte monsterLevel, bool chasesOnSight) =>
            !chasesOnSight && monsterLevel <= Constants.MaxGenerousGoldMonsterLevel
                ? Constants.GenerousGoldDropChance
                : Constants.GoldDropChance;
    }
}
