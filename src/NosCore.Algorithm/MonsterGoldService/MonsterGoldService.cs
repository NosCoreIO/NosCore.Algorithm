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
        // Over 26 drops of monsters from level 73 to 86 the gold ran from 5.9 to 16.3 per level, 11.2 on average. No
        // drop was seen between levels 33 and 72, so the higher amount may start sooner.
        /// <summary>
        /// Gets the range of gold a monster drops when killed: 4 to 12 per level, and 40% more from level 73
        /// </summary>
        /// <param name="monsterLevel">The monster's level</param>
        /// <returns>The minimum and maximum gold, both inclusive</returns>
        public (int Min, int Max) GetGoldDrop(byte monsterLevel)
        {
            var percent = monsterLevel >= Constants.MinRichGoldMonsterLevel ? Constants.RichGoldPercent : 100;
            return (4 * monsterLevel * percent / 100, 12 * monsterLevel * percent / 100);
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
