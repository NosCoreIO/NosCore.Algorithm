//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Shared.Enumerations;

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
        /// Tells whether a character gives up a time-space that has started without paying for it
        /// </summary>
        /// <param name="level">The character's level</param>
        /// <returns>Whether giving up is free</returns>
        bool GivesUpForFree(byte level);

        /// <summary>
        /// Gets the level a character of the account needs before a martial artist can be created
        /// </summary>
        byte MartialArtistAccountLevel { get; }

        /// <summary>
        /// Gets the level from which a character can compliment others
        /// </summary>
        byte ComplimentLevel { get; }

        /// <summary>
        /// Gets the level a new character starts at
        /// </summary>
        /// <param name="characterClass">The class it is created with</param>
        /// <param name="allClassesOpen">Whether the server lets every class be created from the start</param>
        /// <returns>The starting level</returns>
        byte GetCreationLevel(CharacterClassType characterClass, bool allClassesOpen);

        /// <summary>
        /// Gets the job level a new character starts at
        /// </summary>
        /// <param name="characterClass">The class it is created with</param>
        /// <param name="allClassesOpen">Whether the server lets every class be created from the start</param>
        /// <returns>The starting job level</returns>
        byte GetCreationJobLevel(CharacterClassType characterClass, bool allClassesOpen);

        /// <summary>
        /// Tells whether level-up food still raises a pet
        /// </summary>
        /// <param name="petLevel">The pet's level</param>
        /// <param name="ownerLevel">The owner's level</param>
        /// <returns>Whether the pet can eat it</returns>
        bool CanFeedPet(byte petLevel, byte ownerLevel);

        /// <summary>
        /// Tells whether level-up food still raises a partner
        /// </summary>
        /// <param name="partnerLevel">The partner's level</param>
        /// <param name="ownerLevel">The owner's level</param>
        /// <returns>Whether the partner can eat it</returns>
        bool CanFeedPartner(byte partnerLevel, byte ownerLevel);

        /// <summary>
        /// Gets the widest gap between the levels of an Arena of Talents team, and between the average levels of two teams that meet
        /// </summary>
        byte TalentArenaLevelGap { get; }
    }
}
