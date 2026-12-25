//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using System;
using NosCore.Shared.Enumerations;

namespace NosCore.Algorithm.AttributeService
{
    /// <summary>
    /// Provides the attributes of each class and the combat values they give
    /// </summary>
    public class AttributeService : IAttributeService
    {
        private const int StartingAttribute = 10;

        /// <inheritdoc />
        public CharacterAttributes GetAttributes(CharacterClassType @class, byte level)
        {
            var (strength, agility, intelligence) = TenLevelGrowth(@class);
            return new CharacterAttributes(At(strength), At(agility), At(intelligence));

            int At(int growth) => StartingAttribute + growth * (level - 1) / 10;
        }

        /// <inheritdoc />
        public AttributeStats GetStats(CharacterClassType @class, CharacterAttributes attributes)
        {
            var (strength, agility, intelligence) = attributes;
            var stats = new AttributeStats(
                Attack: strength,
                SecondaryAttack: agility,
                HitRate: agility,
                SecondaryHitRate: agility * 2,
                CloseDefence: strength / 2,
                DistanceDefence: agility / 2,
                MagicDefence: intelligence / 2,
                CloseDodge: agility,
                DistanceDodge: agility);

            return @class switch
            {
                CharacterClassType.Adventurer => stats,
                CharacterClassType.Swordsman => stats with { HitRate = agility + 15 },
                CharacterClassType.Archer => stats with
                {
                    Attack = agility + 50,
                    SecondaryAttack = strength,
                    HitRate = agility * 2 + 15,
                    SecondaryHitRate = agility + 15,
                    CloseDodge = agility + 10,
                    DistanceDodge = agility + 10,
                },
                CharacterClassType.Mage => stats with
                {
                    Attack = intelligence,
                    HitRate = 0,
                    DistanceDefence = agility / 2 + 20,
                    CloseDodge = agility + 10,
                },
                CharacterClassType.MartialArtist => stats with
                {
                    SecondaryAttack = agility + 20,
                    DistanceDefence = agility / 2 + 10,
                    CloseDodge = agility + 20,
                    DistanceDodge = agility + 10,
                },
                _ => throw new ArgumentOutOfRangeException(nameof(@class), @class, null)
            };
        }

        // Every class but the Adventurer shares out 40 points over ten levels.
        private static (int Strength, int Agility, int Intelligence) TenLevelGrowth(CharacterClassType @class) => @class switch
        {
            CharacterClassType.Adventurer => (10, 10, 10),
            CharacterClassType.Swordsman => (18, 12, 10),
            CharacterClassType.Archer => (13, 16, 11),
            CharacterClassType.Mage => (10, 12, 18),
            CharacterClassType.MartialArtist => (15, 13, 12),
            _ => throw new ArgumentOutOfRangeException(nameof(@class), @class, null)
        };
    }
}
