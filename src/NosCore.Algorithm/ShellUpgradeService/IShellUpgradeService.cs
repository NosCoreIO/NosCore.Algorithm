//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Shared.Enumerations;

namespace NosCore.Algorithm.ShellUpgradeService
{
    /// <summary>
    /// Service for retrieving what upgrading a shell costs, how likely it is to succeed and what it adds.
    /// </summary>
    public interface IShellUpgradeService
    {
        /// <summary>
        /// Gets the highest level a shell can reach
        /// </summary>
        /// <param name="highestGrade">The best grade among its options</param>
        /// <returns>The level</returns>
        byte GetMaxLevel(ShellOptionGrade highestGrade);

        /// <summary>
        /// Gets how many times one option, and one grade, can be raised
        /// </summary>
        byte MaxOptionBonus { get; }

        /// <summary>
        /// Gets the grade of an option level
        /// </summary>
        /// <param name="optionLevel">The option level, 1 to 12</param>
        /// <returns>The grade</returns>
        ShellOptionGrade GetGrade(byte optionLevel);

        /// <summary>
        /// Gets the chance that an upgrade from a level succeeds while every grade it can raise is open
        /// </summary>
        /// <param name="level">The shell's current upgrade level</param>
        /// <returns>The success rate as a percentage</returns>
        double GetSuccessRate(byte level);

        /// <summary>
        /// Gets the chance that an upgrade from a level is a major failure, which takes a level away
        /// </summary>
        /// <param name="level">The shell's current upgrade level</param>
        /// <returns>The major failure rate as a percentage</returns>
        double GetMajorFailureRate(byte level);

        /// <summary>
        /// Gets the share of the success rate from a level that raises an option of a grade. The share of a grade that cannot be raised any more is lost to the plain failure
        /// </summary>
        /// <param name="level">The shell's current upgrade level</param>
        /// <param name="grade">The grade</param>
        /// <returns>The share as a percentage, zero for a grade the level cannot raise</returns>
        double GetGradeWeight(byte level, ShellOptionGrade grade);

        /// <summary>
        /// Gets the gold an upgrade from a level costs
        /// </summary>
        /// <param name="level">The shell's current upgrade level</param>
        /// <returns>The gold cost</returns>
        long GetGoldCost(byte level);

        /// <summary>
        /// Gets how many of a material an upgrade from a level consumes
        /// </summary>
        /// <param name="level">The shell's current upgrade level</param>
        /// <param name="material">The material</param>
        /// <returns>The amount, zero when the upgrade does not use it</returns>
        short GetMaterialCost(byte level, ShellUpgradeMaterial material);

        /// <summary>
        /// Gets what one upgrade adds to a weapon option
        /// </summary>
        /// <param name="option">The option</param>
        /// <returns>The gain</returns>
        int GetGain(WeaponShellOptionType option);

        /// <summary>
        /// Gets what one upgrade adds to an armour option
        /// </summary>
        /// <param name="option">The option</param>
        /// <returns>The gain</returns>
        int GetGain(ArmorShellOptionType option);
    }
}
