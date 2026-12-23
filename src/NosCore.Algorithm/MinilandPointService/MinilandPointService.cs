//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using System;

namespace NosCore.Algorithm.MinilandPointService
{
    /// <inheritdoc />
    public class MinilandPointService : IMinilandPointService
    {
        /// <inheritdoc />
        public long DailyPoints => Constants.DailyMinilandPoints;

        /// <inheritdoc />
        public int ReputationPerVisit => Constants.MinilandReputationPerVisit;

        /// <inheritdoc />
        public int MinCouponRepair => Constants.MinMinigameCouponRepair;

        /// <inheritdoc />
        public long GetRewardCost(int reductionPercent) => Constants.MinigameRewardCost * Math.Max(0, 100 - reductionPercent) / 100;

        /// <inheritdoc />
        public int GetDurabilityCost(byte rewardLevel) => Constants.MinigameDurabilityCost + Constants.MinigameDurabilityCostPerLevel * rewardLevel;
    }
}
