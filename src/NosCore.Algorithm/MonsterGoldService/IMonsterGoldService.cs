//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------
namespace NosCore.Algorithm.MonsterGoldService
{
    /// <summary>
    /// Service for the gold a monster is worth
    /// </summary>
    public interface IMonsterGoldService
    {
        /// <summary>
        /// Gets the range of gold a monster drops when killed
        /// </summary>
        /// <param name="monsterLevel">The monster's level</param>
        /// <returns>The minimum and maximum gold, both inclusive</returns>
        (int Min, int Max) GetGoldDrop(byte monsterLevel);

        /// <summary>
        /// Gets the chance of a monster near the player's level dropping gold when killed
        /// </summary>
        /// <param name="monsterLevel">The monster's level</param>
        /// <param name="chasesOnSight">Whether the monster goes after players it sees, which takes a hostile one that can walk</param>
        /// <returns>A chance between 0 and 1</returns>
        double GetGoldDropChance(byte monsterLevel, bool chasesOnSight);
    }
}
