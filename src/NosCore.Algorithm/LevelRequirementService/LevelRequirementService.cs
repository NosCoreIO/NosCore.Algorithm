//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Algorithm.LevelRequirementService
{
    /// <summary>
    /// Provides the levels at which a character gains or loses access to something
    /// </summary>
    public class LevelRequirementService : ILevelRequirementService
    {
        /// <inheritdoc />
        public bool CanChangeClass(byte level, byte jobLevel) =>
            level >= Constants.MinClassChangeLevel && jobLevel >= Constants.MaxAdventurerJobLevel;

        /// <inheritdoc />
        public bool RevivesForFree(byte level) => level <= Constants.MaxFreeRevivalLevel;

        /// <inheritdoc />
        public byte MartialArtistAccountLevel => Constants.MinAccountLevelForMartialArtist;

        /// <inheritdoc />
        public byte ComplimentLevel => Constants.MinComplimentLevel;
    }
}
