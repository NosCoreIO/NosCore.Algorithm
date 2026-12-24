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
    /// Service for calculating a partner's attack, defence and dodge at its own level with nothing worn
    /// </summary>
    public interface IPartnerStatService
    {
        /// <summary>
        /// Gets the close combat defence of a partner with nothing worn
        /// </summary>
        /// <param name="race">The race of the partner's monster entry</param>
        /// <param name="level">The partner level</param>
        /// <param name="growth">The growth factors of the partner's monster entry</param>
        /// <returns>The defence value</returns>
        int GetCloseDefence(byte race, byte level, MateGrowth growth);

        /// <summary>
        /// Gets the ranged defence of a partner with nothing worn
        /// </summary>
        /// <param name="race">The race of the partner's monster entry</param>
        /// <param name="level">The partner level</param>
        /// <param name="growth">The growth factors of the partner's monster entry</param>
        /// <returns>The defence value</returns>
        int GetDistanceDefence(byte race, byte level, MateGrowth growth);

        /// <summary>
        /// Gets the magic defence of a partner with nothing worn
        /// </summary>
        /// <param name="race">The race of the partner's monster entry</param>
        /// <param name="level">The partner level</param>
        /// <param name="growth">The growth factors of the partner's monster entry</param>
        /// <returns>The defence value</returns>
        int GetMagicDefence(byte race, byte level, MateGrowth growth);

        /// <summary>
        /// Gets the dodge, against close and ranged attacks alike, of a partner with nothing worn
        /// </summary>
        /// <param name="race">The race of the partner's monster entry</param>
        /// <param name="level">The partner level</param>
        /// <param name="growth">The growth factors of the partner's monster entry</param>
        /// <returns>The dodge value</returns>
        int GetDodge(byte race, byte level, MateGrowth growth);

        /// <summary>
        /// Gets the damage, minimum and maximum alike, of a partner with nothing worn
        /// </summary>
        /// <param name="race">The race of the partner's monster entry</param>
        /// <param name="level">The partner level</param>
        /// <param name="attackClass">Whether the partner attacks in melee, at range or with magic</param>
        /// <param name="growth">The growth factors of the partner's monster entry</param>
        /// <returns>The damage value</returns>
        int GetDamage(byte race, byte level, MonsterAttackClass attackClass, MateGrowth growth);

        /// <summary>
        /// Gets the hit rate of a partner with nothing worn
        /// </summary>
        /// <param name="race">The race of the partner's monster entry</param>
        /// <param name="level">The partner level</param>
        /// <param name="attackClass">Whether the partner attacks in melee, at range or with magic</param>
        /// <param name="growth">The growth factors of the partner's monster entry</param>
        /// <returns>The hit rate value</returns>
        int GetHitRate(byte race, byte level, MonsterAttackClass attackClass, MateGrowth growth);
    }
}
