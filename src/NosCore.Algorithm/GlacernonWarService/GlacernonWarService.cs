//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using System;

namespace NosCore.Algorithm.GlacernonWarService
{
    /// <inheritdoc />
    public class GlacernonWarService : IGlacernonWarService
    {
        /// <inheritdoc />
        public int FullProgress => Constants.GlacernonFullProgress;

        /// <inheritdoc />
        public int PlayerKillProgress => Constants.GlacernonPlayerKillProgress;

        /// <inheritdoc />
        public int MonsterKillProgress => Constants.GlacernonMonsterKillProgress;

        /// <inheritdoc />
        public int PointsLostPerDeath => Constants.GlacernonPointsLostPerDeath;

        /// <inheritdoc />
        public int RaidEntryCost => Constants.GlacernonRaidEntryCost;

        /// <inheritdoc />
        public int RaidRevivalCost => Constants.GlacernonRaidRevivalCost;

        /// <inheritdoc />
        public int GetPlayerKillPoints(byte killerLevel, byte killerHeroLevel, byte victimLevel, byte victimHeroLevel)
        {
            if (killerHeroLevel == 0 && victimHeroLevel == 0)
            {
                return Math.Abs(killerLevel - victimLevel) <= Constants.GlacernonPointsLevelGap ? Constants.GlacernonPointsPerKill : 0;
            }

            if (killerHeroLevel == 0 || victimHeroLevel == 0)
            {
                return 0;
            }

            return (victimHeroLevel - killerHeroLevel) switch
            {
                < -Constants.GlacernonPointsChampionLevelGap or > Constants.GlacernonPointsChampionLevelGap => 0,
                <= 0 => Constants.GlacernonPointsPerKill,
                <= 5 => 150,
                <= 10 => 200,
                _ => 250,
            };
        }

        /// <inheritdoc />
        public int GetMonsterKillPoints(GlacernonArea area) => area switch
        {
            GlacernonArea.BitorenTundra => Constants.GlacernonTundraMonsterPoints,
            GlacernonArea.UnknownLand => Constants.GlacernonUnknownLandMonsterPoints,
            _ => 0,
        };
    }
}
