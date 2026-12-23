//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Algorithm.MinilandPointService
{
    /// <summary>
    /// Service for the production points of a Miniland and what its minigames cost
    /// </summary>
    public interface IMinilandPointService
    {
        /// <summary>
        /// Gets the production points a Miniland holds after the daily reset
        /// </summary>
        long DailyPoints { get; }

        /// <summary>
        /// Gets the reputation each visit of the day earns the owner
        /// </summary>
        int ReputationPerVisit { get; }

        /// <summary>
        /// Gets how much durability a minigame must have lost before a coupon repairs it
        /// </summary>
        int MinCouponRepair { get; }

        /// <summary>
        /// Gets the production points a minigame reward costs
        /// </summary>
        /// <param name="reductionPercent">How much less it costs, in percent; negative for more</param>
        /// <returns>The points</returns>
        long GetRewardCost(int reductionPercent);

        /// <summary>
        /// Gets the durability a minigame loses for a reward
        /// </summary>
        /// <param name="rewardLevel">The level of the reward</param>
        /// <returns>The durability</returns>
        int GetDurabilityCost(byte rewardLevel);
    }
}
