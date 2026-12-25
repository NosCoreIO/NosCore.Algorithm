//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Algorithm.AttributeService
{
    /// <summary>
    /// The three attributes every other combat value of a character is worked out from
    /// </summary>
    /// <param name="Strength">Raises melee attacks and melee defence</param>
    /// <param name="Agility">Raises hit rate, dodge, ranged attacks and ranged defence</param>
    /// <param name="Intelligence">Raises magic attacks and magic defence</param>
    public readonly record struct CharacterAttributes(int Strength, int Agility, int Intelligence)
    {
        /// <summary>
        /// Adds two sets of attributes, such as those of a level and those of training
        /// </summary>
        public static CharacterAttributes operator +(CharacterAttributes left, CharacterAttributes right) =>
            new(left.Strength + right.Strength, left.Agility + right.Agility, left.Intelligence + right.Intelligence);
    }
}
