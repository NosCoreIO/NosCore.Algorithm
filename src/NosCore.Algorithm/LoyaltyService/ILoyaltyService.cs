//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Algorithm.LoyaltyService
{
    /// <summary>
    /// Service for the loyalty of pets and partners
    /// </summary>
    public interface ILoyaltyService
    {
        /// <summary>
        /// Gets the highest loyalty a mate can have
        /// </summary>
        short MaxLoyalty { get; }

        /// <summary>
        /// Gets the loyalty a mate hatched from a bead or handed out starts with
        /// </summary>
        short NewMateLoyalty { get; }

        /// <summary>
        /// Gets the loyalty a meal gives
        /// </summary>
        short FoodGain { get; }

        /// <summary>
        /// Gets the loyalty a mate wins back each time its rest in the Miniland counts
        /// </summary>
        short MinilandGain { get; }

        /// <summary>
        /// Gets the chance, in percent, that a hit taken costs loyalty
        /// </summary>
        byte HitLossRate { get; }

        /// <summary>
        /// Gets the least loyalty such a hit costs
        /// </summary>
        short MinHitLoss { get; }

        /// <summary>
        /// Gets the most loyalty such a hit costs
        /// </summary>
        short MaxHitLoss { get; }

        /// <summary>
        /// Gets the loyalty being knocked out costs
        /// </summary>
        short KnockOutLoss { get; }
    }
}
