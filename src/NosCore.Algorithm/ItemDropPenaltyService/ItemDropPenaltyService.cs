//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Algorithm.LevelPenaltyService;

namespace NosCore.Algorithm.ItemDropPenaltyService
{
    /// <summary>
    /// Provides the item drop multipliers for killing a monster below the player's level
    /// </summary>
    public class ItemDropPenaltyService(ILevelPenaltyService levelPenaltyService) : IItemDropPenaltyService
    {
        // Above this level the gap changes nothing for monsters from level 70 on; between the two too few kills were seen.
        /// <inheritdoc />
        public double GetMonsterDropPenalty(byte playerLevel, byte monsterLevel) => (playerLevel - monsterLevel) switch
        {
            _ when monsterLevel > Constants.MaxMonsterLevelForDropPenalty => 1,
            <= 5 => 1,
            <= 18 => 0.5,
            _ => 0.25
        };

        /// <inheritdoc />
        public double GetMapDropPenalty(byte playerLevel, byte monsterLevel) =>
            monsterLevel > Constants.MaxMonsterLevelForDropPenalty ? 1 : levelPenaltyService.GetGoldPenalty(playerLevel, monsterLevel);
    }
}
