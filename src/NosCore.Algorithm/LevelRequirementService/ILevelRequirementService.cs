//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Algorithm.LevelRequirementService
{
    /// <summary>
    /// Service for the levels at which a character gains or loses access to something
    /// </summary>
    public interface ILevelRequirementService
    {
        /// <summary>
        /// Tells whether an adventurer can take a class
        /// </summary>
        /// <param name="level">The character's level</param>
        /// <param name="jobLevel">The character's job level</param>
        /// <returns>Whether the class change is open</returns>
        bool CanChangeClass(byte level, byte jobLevel);

        /// <summary>
        /// Tells whether a character revives where it fell at no cost
        /// </summary>
        /// <param name="level">The character's level</param>
        /// <returns>Whether the revival is free</returns>
        bool RevivesForFree(byte level);

        /// <summary>
        /// Gets the level a character of the account needs before a martial artist can be created
        /// </summary>
        byte MartialArtistAccountLevel { get; }

        /// <summary>
        /// Gets the level from which a character can compliment others
        /// </summary>
        byte ComplimentLevel { get; }
    }
}
