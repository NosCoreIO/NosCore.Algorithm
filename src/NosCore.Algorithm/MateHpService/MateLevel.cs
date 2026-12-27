//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Algorithm.MateHpService
{
    internal static class MateLevel
    {
        // A mate's growth factor makes it gain factor extra levels every 10 levels.
        internal static int Effective(byte level, int factor, int bonus)
        {
            if (factor == 0)
            {
                return level;
            }

            var tenths = (level - 1) * factor;
            var gained = tenths / 10;
            return level + (tenths % 10 < 0 ? gained - 1 : gained) + bonus;
        }
    }
}
