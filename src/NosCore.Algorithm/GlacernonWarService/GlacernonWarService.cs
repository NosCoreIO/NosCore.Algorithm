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
        public int PointsPerKill => Constants.GlacernonPointsPerKill;

        /// <inheritdoc />
        public int PointsLostPerDeath => Constants.GlacernonPointsLostPerDeath;

        /// <inheritdoc />
        public bool GivesPoints(byte killerLevel, byte victimLevel) => Math.Abs(killerLevel - victimLevel) <= Constants.GlacernonPointsLevelGap;
    }
}
