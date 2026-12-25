//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Shared.Enumerations;

namespace NosCore.Algorithm.AttributeService
{
    /// <summary>
    /// Service for the attributes of a character and the combat values they give
    /// </summary>
    public interface IAttributeService
    {
        /// <summary>
        /// Gets the attributes a character has from its level
        /// </summary>
        /// <param name="class">The character class type</param>
        /// <param name="level">The character level</param>
        /// <returns>The strength, agility and intelligence</returns>
        CharacterAttributes GetAttributes(CharacterClassType @class, byte level);

        /// <summary>
        /// Gets the combat values a class draws from its attributes
        /// </summary>
        /// <param name="class">The character class type</param>
        /// <param name="attributes">The attributes, training included</param>
        /// <returns>The combat values without equipment</returns>
        AttributeStats GetStats(CharacterClassType @class, CharacterAttributes attributes);
    }
}
