//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------
using System;

namespace NosCore.Algorithm.MonsterMissChanceService
{
    /// <inheritdoc />
    public class MonsterMissChanceService : IMonsterMissChanceService
    {
        private const double Lowest = 10;
        private const double Highest = 60;
        private const double PerDodgePoint = 0.2;
        private const double PerLevel = 2;

        /// <inheritdoc />
        /// <remarks>
        /// One level of difference weighs as much as ten points of dodge. Upgrades do not count.
        /// </remarks>
        public double GetMissChance(int dodge, int hitRate, int monsterLevel, int targetLevel)
        {
            return Math.Clamp(Lowest + (dodge - hitRate) * PerDodgePoint + (targetLevel - monsterLevel) * PerLevel, Lowest, Highest);
        }
    }
}
