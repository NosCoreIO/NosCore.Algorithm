//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------
namespace NosCore.Algorithm.MonsterMissChanceService
{
    /// <summary>
    /// Chance that a monster's melee or ranged hit misses a player or a NosMate
    /// </summary>
    public interface IMonsterMissChanceService
    {
        /// <summary>
        /// Gets the chance to miss in percent
        /// </summary>
        /// <param name="dodge">The target's dodge</param>
        /// <param name="hitRate">The monster's hit rate</param>
        /// <param name="monsterLevel">The monster's level</param>
        /// <param name="targetLevel">The target's level</param>
        /// <returns>The chance in percent, from 10 to 60</returns>
        double GetMissChance(int dodge, int hitRate, int monsterLevel, int targetLevel);
    }
}
