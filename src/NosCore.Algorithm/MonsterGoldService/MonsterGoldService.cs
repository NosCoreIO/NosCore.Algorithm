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

        // Near the player's level the low-level ones that don't chase paid in half of about 2 700 kills, those that do
        // in none of 318, and the rest in 36 of 945. Too few kills were seen between monster levels 33 and 69, so the
        // limits may be higher.
        /// <inheritdoc />
        public double GetGoldDropChance(byte monsterLevel, bool chasesOnSight) => chasesOnSight switch
        {
            true when monsterLevel <= Constants.MaxGoldlessChaserLevel => 0,
            false when monsterLevel <= Constants.MaxGenerousGoldMonsterLevel => Constants.GenerousGoldDropChance,
            _ => Constants.GoldDropChance
        };
    }
}
