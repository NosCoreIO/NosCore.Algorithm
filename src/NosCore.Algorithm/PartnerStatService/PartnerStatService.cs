//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Algorithm.MateStatService;
using NosCore.Algorithm.MonsterStatService;

namespace NosCore.Algorithm.PartnerStatService
{
    /// <summary>
    /// Calculates a partner's attack, defence and dodge at its own level with nothing worn
    /// </summary>
    /// <remarks>
    /// A partner follows the same curves as a pet, but its weapon and armour are items: their share of the curves
    /// is left out here.
    /// </remarks>
    public class PartnerStatService : IPartnerStatService
    {
        /// <inheritdoc />
        public int GetCloseDefence(byte race, byte level, MateGrowth growth) =>
            MonsterCurves.CloseDefence(race, level, null, growth.Melee);

        /// <inheritdoc />
        public int GetDistanceDefence(byte race, byte level, MateGrowth growth) =>
            MonsterCurves.DistanceDefence(race, level, null, growth.Ranged);

        /// <inheritdoc />
        public int GetMagicDefence(byte race, byte level, MateGrowth growth) =>
            MonsterCurves.MagicDefence(race, level, null, growth.Magic);

        /// <inheritdoc />
        public int GetDodge(byte race, byte level, MateGrowth growth) =>
            MonsterCurves.Dodge(race, level, null, growth.Ranged);

        /// <inheritdoc />
        public int GetDamage(byte race, byte level, MonsterAttackClass attackClass, MateGrowth growth) =>
            MonsterCurves.MinimumDamage(race, level, null, attackClass, growth.ForAttack(attackClass));

        /// <inheritdoc />
        public int GetHitRate(byte race, byte level, MonsterAttackClass attackClass, MateGrowth growth) =>
            MonsterCurves.HitRate(race, level, null, attackClass, growth.Ranged);
    }
}
