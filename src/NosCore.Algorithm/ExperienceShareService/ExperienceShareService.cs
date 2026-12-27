//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using System;

namespace NosCore.Algorithm.ExperienceShareService
{
    /// <summary>
    /// Provides the experience split of a group
    /// </summary>
    /// <remarks>
    /// The members on the monster's map share one kill's experience by weight: each receives their own
    /// weight over the sum of the weights, so a level 27 grouped with a level 76 gets 27 / 103 of what
    /// they would get alone. Two champion levels weigh as much as one level. Job and champion experience
    /// are split the same way.
    /// </remarks>
    public class ExperienceShareService : IExperienceShareService
    {
        // By how many members did their part of the damage.
        private static readonly double[] PartyBonus = [1, 1, 1.5, 2.1];

        /// <inheritdoc />
        public int GetShareWeight(byte level, byte championLevel) => level + championLevel / 2;

        /// <inheritdoc />
        public double GetExperienceShare(int memberWeight, int groupWeight) =>
            groupWeight <= memberWeight ? 1 : (double)memberWeight / groupWeight;

        /// <inheritdoc />
        public bool CountsForPartyBonus(long damage, long monsterMaxHp) => damage * 100 >= monsterMaxHp * Constants.PartyBonusDamagePercent;

        /// <inheritdoc />
        public double GetPartyBonus(int fighters) => PartyBonus[Math.Clamp(fighters, 0, PartyBonus.Length - 1)];

        /// <inheritdoc />
        public int LateBlowDivisor => Constants.LateBlowExperienceDivisor;
    }
}
