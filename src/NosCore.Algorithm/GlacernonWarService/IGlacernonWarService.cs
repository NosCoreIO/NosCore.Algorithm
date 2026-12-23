//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Algorithm.GlacernonWarService
{
    /// <summary>
    /// Service for the war between the two sides of Glacernon
    /// </summary>
    public interface IGlacernonWarService
    {
        /// <summary>
        /// Gets the progress that fills a side's bar
        /// </summary>
        int FullProgress { get; }

        /// <summary>
        /// Gets the progress a defeated player adds
        /// </summary>
        int PlayerKillProgress { get; }

        /// <summary>
        /// Gets the progress a defeated monster adds
        /// </summary>
        int MonsterKillProgress { get; }

        /// <summary>
        /// Gets the contribution points a defeated player earns
        /// </summary>
        int PointsPerKill { get; }

        /// <summary>
        /// Gets the contribution points a defeat costs
        /// </summary>
        int PointsLostPerDeath { get; }

        /// <summary>
        /// Tells whether defeating a player earns contribution points
        /// </summary>
        /// <param name="killerLevel">The winner's level</param>
        /// <param name="victimLevel">The defeated player's level</param>
        /// <returns>Whether their levels are close enough</returns>
        bool GivesPoints(byte killerLevel, byte victimLevel);
    }
}
