//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Algorithm.ShellService
{
    /// <summary>
    /// One option champion gear rolls
    /// </summary>
    /// <param name="Level">The option level, 1 to 12, as on a shell</param>
    /// <param name="Chance">The chance in percent that the option rolls</param>
    public sealed record ChampionShellSlot(byte Level, byte Chance);
}
