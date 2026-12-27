//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using System.Collections.Generic;
using NosCore.Shared.Enumerations;

namespace NosCore.Algorithm.ShellService
{
    /// <summary>
    /// Service for retrieving the shell options champion weapons and armour roll by themselves, without a shell
    /// </summary>
    public interface IChampionShellService
    {
        /// <summary>
        /// Gets how often champion gear rolls the options of a shell kind, relative to the other kinds
        /// </summary>
        /// <param name="type">The shell kind</param>
        /// <param name="isWeapon">Whether the gear is a weapon; otherwise it is armour</param>
        /// <returns>The weight, 0 for a kind champion gear never rolls</returns>
        int GetKindWeight(ShellType type, bool isWeapon);

        /// <summary>
        /// Gets the options champion gear of a specific rarity rolls for a shell kind, in roll order
        /// </summary>
        /// <param name="type">The shell kind</param>
        /// <param name="rarity">The rarity of the gear; rarity 8 rolls the same as rarity 7</param>
        /// <param name="isWeapon">Whether the gear is a weapon; otherwise it is armour</param>
        /// <returns>The slots, or an empty list for a rarity below 1</returns>
        IReadOnlyList<ChampionShellSlot> GetSlots(ShellType type, byte rarity, bool isWeapon);

        /// <summary>
        /// Gets the options a champion weapon can roll at an option level
        /// </summary>
        /// <param name="level">The option level, 1 to 12</param>
        /// <returns>The options, or an empty list for a level no option has</returns>
        IReadOnlyList<ChampionShellOption<WeaponShellOptionType>> GetWeaponOptions(byte level);

        /// <summary>
        /// Gets the options champion armour can roll at an option level
        /// </summary>
        /// <param name="level">The option level, 1 to 12</param>
        /// <returns>The options, or an empty list for a level no option has</returns>
        IReadOnlyList<ChampionShellOption<ArmorShellOptionType>> GetArmorOptions(byte level);
    }
}
