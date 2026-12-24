//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Algorithm.LoyaltyService
{
    /// <summary>
    /// Service for the loyalty of pets; a partner keeps what it has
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
        /// Gets the loyalty a pet wins back every 10 seconds while its owner is in a Miniland
        /// </summary>
        short MinilandGain { get; }

        /// <summary>
        /// Gets the loyalty a pet loses every 10 seconds while it fights
        /// </summary>
        short FightLoss { get; }

        /// <summary>
        /// Gets the loyalty being knocked out costs a pet
        /// </summary>
        short KnockOutLoss { get; }
    }
}
