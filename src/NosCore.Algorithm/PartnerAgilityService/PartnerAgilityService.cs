//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Algorithm.PartnerAgilityService
{
    /// <summary>
    /// Provides the agility a partner's specialist card gains when its owner defeats a monster
    /// </summary>
    public class PartnerAgilityService : IPartnerAgilityService
    {
        private const byte Gain = 2;

        // A monster 36 levels below the owner still gave agility in the traces and one 37 below no longer did.
        private const byte MaxLevelGap = 36;

        /// <inheritdoc />
        public byte MaxAgility => Constants.MaxPartnerAgility;

        /// <inheritdoc />
        public byte GetAgilityGain(byte playerLevel, byte monsterLevel) =>
            playerLevel <= monsterLevel + MaxLevelGap ? Gain : (byte)0;
    }
}
