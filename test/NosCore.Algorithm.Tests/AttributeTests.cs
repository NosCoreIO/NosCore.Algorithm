//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using Microsoft.VisualStudio.TestTools.UnitTesting;
using NosCore.Algorithm.AttributeService;
using NosCore.Shared.Enumerations;

namespace NosCore.Algorithm.Tests
{
    [TestClass]
    public class AttributeTests
    {
        private readonly AttributeService.AttributeService _attributes = new();

        [TestMethod]
        public void TrainingAddsToTheAttributeBeforeTheDefenceIsHalved()
        {
            var untrained = Mage(new CharacterAttributes(3, 3, 4));
            var trained = Mage(new CharacterAttributes(12, 12, 15));

            Assert.AreEqual(untrained with
            {
                Attack = untrained.Attack + 11,
                SecondaryAttack = untrained.SecondaryAttack + 9,
                SecondaryHitRate = untrained.SecondaryHitRate + 18,
                CloseDefence = untrained.CloseDefence + 4,
                DistanceDefence = untrained.DistanceDefence + 5,
                MagicDefence = untrained.MagicDefence + 5,
                CloseDodge = untrained.CloseDodge + 9,
                DistanceDodge = untrained.DistanceDodge + 9,
            }, trained);
        }

        [TestMethod]
        public void StrengthRaisesTheArchersDaggerAndAgilityTheirBow()
        {
            var archer = CharacterClassType.Archer;
            var level = _attributes.GetAttributes(archer, 50);

            Assert.AreEqual(12, _attributes.GetStats(archer, level + new CharacterAttributes(12, 0, 0)).SecondaryAttack
                - _attributes.GetStats(archer, level).SecondaryAttack);
            Assert.AreEqual(12, _attributes.GetStats(archer, level + new CharacterAttributes(0, 12, 0)).Attack
                - _attributes.GetStats(archer, level).Attack);
        }

        private AttributeStats Mage(CharacterAttributes training) =>
            _attributes.GetStats(CharacterClassType.Mage, _attributes.GetAttributes(CharacterClassType.Mage, 28) + training);
    }
}
