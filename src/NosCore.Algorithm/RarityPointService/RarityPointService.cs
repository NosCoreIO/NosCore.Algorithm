//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Algorithm.RarityPointService
{
    /// <summary>
    /// Provides the rarity points of equipment
    /// </summary>
    /// <remarks>
    /// Each rarity has a base value that is multiplied by one plus a fifth of the item level.
    /// Champion equipment starts from the value of level 95 and grows by a twentieth of its champion level.
    /// </remarks>
    public class RarityPointService : IRarityPointService
    {
        private const int PointsPerNegativeRarity = 10;
        private const int RarityEightTenths = 120;
        private const int RarityEightSteps = 26;

        /// <inheritdoc />
        public int GetRarityPoint(sbyte rarity, byte itemLevel, bool isChampion, double roll)
        {
            if (rarity < 0)
            {
                return rarity * PointsPerNegativeRarity;
            }

            var tenths = rarity switch
            {
                <= 5 => rarity * 10,
                6 => 70,
                7 => 100,
                _ => RarityEightTenths + (int)(roll * RarityEightSteps),
            };
            return isChampion ? tenths * (400 + itemLevel) / 200 : tenths * (5 + itemLevel) / 50;
        }

        /// <inheritdoc />
        public RarityStat GetWeaponStat(double roll) => roll < 0.7 ? RarityStat.Damage : RarityStat.HitRate;

        /// <inheritdoc />
        public RarityStat GetArmourStat(double roll) => roll switch
        {
            < 0.4 => RarityStat.CloseDefence,
            < 0.75 => RarityStat.DistanceDefence,
            < 0.9 => RarityStat.MagicDefence,
            _ => RarityStat.Dodge,
        };
    }
}
