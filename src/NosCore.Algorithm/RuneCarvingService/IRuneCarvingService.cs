//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using System.Collections.Generic;

namespace NosCore.Algorithm.RuneCarvingService
{
    /// <summary>
    /// Service for retrieving what carving a rune costs, how likely it is to succeed and which runes it gives.
    /// </summary>
    public interface IRuneCarvingService
    {
        /// <summary>
        /// Gets the highest rune level gear can reach
        /// </summary>
        byte MaxLevel { get; }

        /// <summary>
        /// Gets the highest level one rune can reach
        /// </summary>
        byte MaxRuneLevel { get; }

        /// <summary>
        /// Gets how many different rune powers gear can hold
        /// </summary>
        byte MaxPowers { get; }

        /// <summary>
        /// Gets how many different passive runes gear can hold
        /// </summary>
        /// <param name="gear">The gear</param>
        /// <returns>The count</returns>
        byte GetMaxPassives(RuneGear gear);

        /// <summary>
        /// Gets the chance that a carving from a level succeeds
        /// </summary>
        /// <param name="level">The gear's current rune level</param>
        /// <returns>The success rate as a percentage</returns>
        double GetSuccessRate(byte level);

        /// <summary>
        /// Gets the chance that a carving from a level fails and damages the gear
        /// </summary>
        /// <param name="level">The gear's current rune level</param>
        /// <returns>The damage rate as a percentage</returns>
        double GetDamageRate(byte level);

        /// <summary>
        /// Gets the gold a carving from a level costs
        /// </summary>
        /// <param name="level">The gear's current rune level</param>
        /// <returns>The gold cost</returns>
        long GetGoldCost(byte level);

        /// <summary>
        /// Gets how many of a material a carving from a level consumes
        /// </summary>
        /// <param name="gear">The gear</param>
        /// <param name="level">The gear's current rune level</param>
        /// <param name="material">The material</param>
        /// <returns>The amount, zero when the carving does not use it</returns>
        short GetMaterialCost(RuneGear gear, byte level, RuneCarvingMaterial material);

        /// <summary>
        /// Gets the chance that a successful carving from a level gives a rune power instead of a passive rune
        /// </summary>
        /// <param name="level">The gear's current rune level</param>
        /// <returns>The rate as a percentage, zero but for every third level</returns>
        double GetPowerRate(byte level);

        /// <summary>
        /// Gets the runes a carving can give
        /// </summary>
        /// <param name="gear">The gear</param>
        /// <param name="power">Whether to list the rune powers rather than the passive runes</param>
        /// <returns>The runes</returns>
        IReadOnlyList<RuneType> GetRunes(RuneGear gear, bool power);

        /// <summary>
        /// Gets whether a rune is a rune power
        /// </summary>
        /// <param name="rune">The rune</param>
        /// <returns>Whether it is one</returns>
        bool IsPower(RuneType rune);

        /// <summary>
        /// Gets what a rune gives at one of its levels: the bonus of a passive rune, the chance in percent of a rune power
        /// </summary>
        /// <param name="rune">The rune</param>
        /// <param name="runeLevel">The level of the rune, from 1</param>
        /// <returns>The value</returns>
        short GetValue(RuneType rune, byte runeLevel);

        /// <summary>
        /// Gets the damage a rune power deals on top of the hit that triggers it, 0 for a power that deals none
        /// </summary>
        /// <param name="rune">The rune power</param>
        /// <param name="characterLevel">The level of the attacker</param>
        /// <returns>The damage</returns>
        int GetPowerDamage(RuneType rune, byte characterLevel);

        /// <summary>
        /// Gets the level from which a main weapon can be carved; champion gear can be whatever its level
        /// </summary>
        byte MinWeaponLevel { get; }

        /// <summary>
        /// Gets the chance that a carving that fails under a scroll spares its materials
        /// </summary>
        double SparedMaterialsRate { get; }
    }
}
