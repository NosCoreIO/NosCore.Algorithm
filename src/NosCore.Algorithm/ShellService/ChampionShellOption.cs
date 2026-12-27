//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Algorithm.ShellService
{
    /// <summary>
    /// An option champion gear can roll at an option level
    /// </summary>
    /// <typeparam name="TType">The weapon or armour option type</typeparam>
    /// <param name="Type">The option type</param>
    /// <param name="Minimum">The lowest value the option can roll</param>
    /// <param name="Maximum">The highest value the option can roll</param>
    /// <param name="Weight">How often the option rolls, relative to the other options of its level</param>
    public sealed record ChampionShellOption<TType>(TType Type, int Minimum, int Maximum, int Weight = 1) where TType : struct;
}
