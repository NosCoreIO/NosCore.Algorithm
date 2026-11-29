//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Algorithm.PartnerSkillMultiplierService
{
    /// <summary>
    /// Provides how strongly a partner skill scales with the rank it was learned at
    /// </summary>
    public class PartnerSkillMultiplierService : IPartnerSkillMultiplierService
    {
        // F, E, D, C, B, A, S
        internal static readonly double[] Multiplier = { 0.3, 0.5, 0.8, 1.0, 1.2, 1.5, 2.5 };

        /// <inheritdoc />
        public double GetMultiplier(byte rank) =>
            rank is >= 1 and <= Constants.MaxPartnerSkillRank ? Multiplier[rank - 1] : 0;
    }
}
