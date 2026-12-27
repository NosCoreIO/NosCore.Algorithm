//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Algorithm.RarityPointService
{
    /// <summary>
    /// The stats a rarity point can go to
    /// </summary>
    public enum RarityStat
    {
        /// <summary>
        /// The minimum and the maximum damage of a weapon
        /// </summary>
        Damage,

        /// <summary>
        /// The hit rate of a weapon
        /// </summary>
        HitRate,

        /// <summary>
        /// The melee defence of an armour
        /// </summary>
        CloseDefence,

        /// <summary>
        /// The ranged defence of an armour
        /// </summary>
        DistanceDefence,

        /// <summary>
        /// The magic defence of an armour
        /// </summary>
        MagicDefence,

        /// <summary>
        /// The dodge of an armour
        /// </summary>
        Dodge,
    }
}
