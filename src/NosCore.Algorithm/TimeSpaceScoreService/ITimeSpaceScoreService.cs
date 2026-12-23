//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Algorithm.TimeSpaceScoreService
{
    /// <summary>
    /// Service for the points a kill adds to a time-space's running score
    /// </summary>
    public interface ITimeSpaceScoreService
    {
        /// <summary>
        /// Gets the points a kill adds to the running score
        /// </summary>
        /// <param name="monsterLevel">The level of the monster killed</param>
        /// <param name="killerLevel">The level of whoever killed it</param>
        /// <param name="chain">How many marked monsters in a row this kill completes, 0 for a monster that was not marked</param>
        /// <returns>The points added</returns>
        int GetKillPoints(byte monsterLevel, byte killerLevel, int chain);

        /// <summary>
        /// Gets the points of a cleared time-space before the level penalty: the running score, a share of it for
        /// each Perfect stamp (each share rounded down on its own), and points for each whole percent of the clock left
        /// </summary>
        /// <param name="runningScore">The running score when the run ended</param>
        /// <param name="allMonstersKilled">Whether the Perfect stamp for killing every monster was earned</param>
        /// <param name="allRoomsExplored">Whether the Perfect stamp for exploring every room was earned</param>
        /// <param name="allNpcsKept">Whether the Perfect stamp for keeping every NPC alive was earned</param>
        /// <param name="percentOfClockLeft">The whole percent of the clock left when the run ended, 0 for a run without a clock</param>
        /// <returns>The points before the level penalty</returns>
        int GetClearPoints(int runningScore, bool allMonstersKilled, bool allRoomsExplored, bool allNpcsKept, int percentOfClockLeft);

        /// <summary>
        /// Gets the points clearing a room adds to the running score
        /// </summary>
        int RoomClearedPoints { get; }
    }
}
