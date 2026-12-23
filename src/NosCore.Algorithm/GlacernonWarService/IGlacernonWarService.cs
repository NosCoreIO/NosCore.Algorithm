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
        /// Gets the contribution points a defeat costs
        /// </summary>
        int PointsLostPerDeath { get; }

        /// <summary>
        /// Gets the contribution points that entering a Glacernon raid costs
        /// </summary>
        int RaidEntryCost { get; }

        /// <summary>
        /// Gets the contribution points that reviving on the spot in a Glacernon raid costs
        /// </summary>
        int RaidRevivalCost { get; }

        /// <summary>
        /// Gets the contribution points a defeated player earns
        /// </summary>
        /// <param name="killerLevel">The winner's level</param>
        /// <param name="killerHeroLevel">The winner's champion level</param>
        /// <param name="victimLevel">The defeated player's level</param>
        /// <param name="victimHeroLevel">The defeated player's champion level</param>
        /// <returns>The points, 0 when the two are too far apart or only one is a champion</returns>
        int GetPlayerKillPoints(byte killerLevel, byte killerHeroLevel, byte victimLevel, byte victimHeroLevel);

        /// <summary>
        /// Gets the contribution points a defeated monster earns
        /// </summary>
        /// <param name="area">Where the monster was defeated</param>
        /// <returns>The points</returns>
        int GetMonsterKillPoints(GlacernonArea area);
    }
}
