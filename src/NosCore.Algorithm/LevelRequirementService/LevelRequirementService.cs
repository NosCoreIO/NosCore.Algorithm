//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Shared.Enumerations;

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
        public bool GivesUpForFree(byte level) => level <= Constants.MaxFreeGiveUpLevel;

        /// <inheritdoc />
        public byte MartialArtistAccountLevel => Constants.MinAccountLevelForMartialArtist;

        /// <inheritdoc />
        public byte ComplimentLevel => Constants.MinComplimentLevel;

        /// <inheritdoc />
        public byte GetCreationLevel(CharacterClassType characterClass, bool allClassesOpen) => characterClass switch
        {
            CharacterClassType.Adventurer => 1,
            _ when allClassesOpen || characterClass == CharacterClassType.MartialArtist => Constants.HighCreationLevel,
            _ => Constants.JobCreationLevel
        };

        /// <inheritdoc />
        public byte GetCreationJobLevel(CharacterClassType characterClass, bool allClassesOpen) => characterClass switch
        {
            CharacterClassType.Adventurer => 1,
            _ when allClassesOpen => Constants.HighCreationJobLevel,
            _ => Constants.JobCreationJobLevel
        };

        /// <inheritdoc />
        public bool CanFeedPet(byte petLevel, byte ownerLevel) => petLevel + Constants.MateFoodLevelGap < ownerLevel;

        /// <inheritdoc />
        public bool CanFeedPartner(byte partnerLevel, byte ownerLevel) => partnerLevel + Constants.MateFoodLevelGap <= ownerLevel;

        /// <inheritdoc />
        public byte TalentArenaLevelGap => Constants.TalentArenaLevelGap;
    }
}
