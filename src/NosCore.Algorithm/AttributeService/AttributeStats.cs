//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Algorithm.AttributeService
{
    /// <summary>
    /// The combat values a character has from its attributes alone, before any equipment
    /// </summary>
    /// <param name="Attack">The attack with the main weapon</param>
    /// <param name="SecondaryAttack">The attack with the secondary weapon</param>
    /// <param name="HitRate">The hit rate with the main weapon</param>
    /// <param name="SecondaryHitRate">The hit rate with the secondary weapon</param>
    /// <param name="CloseDefence">The defence against melee attacks</param>
    /// <param name="DistanceDefence">The defence against ranged attacks</param>
    /// <param name="MagicDefence">The defence against magic attacks</param>
    /// <param name="CloseDodge">The dodge against melee attacks</param>
    /// <param name="DistanceDodge">The dodge against ranged attacks</param>
    public readonly record struct AttributeStats(
        int Attack,
        int SecondaryAttack,
        int HitRate,
        int SecondaryHitRate,
        int CloseDefence,
        int DistanceDefence,
        int MagicDefence,
        int CloseDodge,
        int DistanceDodge);
}
