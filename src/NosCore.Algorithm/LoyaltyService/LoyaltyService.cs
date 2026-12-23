//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Algorithm.LoyaltyService
{
    /// <inheritdoc />
    public class LoyaltyService : ILoyaltyService
    {
        /// <inheritdoc />
        public short MaxLoyalty => Constants.MaxLoyalty;

        /// <inheritdoc />
        public short NewMateLoyalty => Constants.NewMateLoyalty;

        /// <inheritdoc />
        public short FoodGain => Constants.FoodLoyaltyGain;

        /// <inheritdoc />
        public short MinilandGain => Constants.MinilandLoyaltyGain;

        /// <inheritdoc />
        public byte HitLossRate => Constants.HitLoyaltyLossRate;

        /// <inheritdoc />
        public short MinHitLoss => Constants.MinHitLoyaltyLoss;

        /// <inheritdoc />
        public short MaxHitLoss => Constants.MaxHitLoyaltyLoss;

        /// <inheritdoc />
        public short KnockOutLoss => Constants.KnockOutLoyaltyLoss;
    }
}
