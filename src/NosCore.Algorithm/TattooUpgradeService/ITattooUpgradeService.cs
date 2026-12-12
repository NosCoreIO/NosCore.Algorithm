//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Algorithm.TattooUpgradeService
{
    /// <summary>
    /// Service for retrieving what upgrading a tattoo costs and how likely each attempt is to succeed.
    /// An attempt either succeeds, fails, or fails badly and takes the tattoo down a level.
    /// </summary>
    public interface ITattooUpgradeService
    {
        /// <summary>
        /// Gets the highest level a tattoo can reach
        /// </summary>
        byte MaxLevel { get; }

        /// <summary>
        /// Gets the chance that an attempt from a specific level succeeds
        /// </summary>
        /// <param name="level">The tattoo's current level</param>
        /// <returns>The success rate as a percentage</returns>
        byte GetSuccessRate(byte level);

        /// <summary>
        /// Gets the chance that an attempt from a specific level is a major failure, which lowers the tattoo by one level
        /// </summary>
        /// <param name="level">The tattoo's current level</param>
        /// <returns>The major failure rate as a percentage</returns>
        byte GetMajorFailureRate(byte level);

        /// <summary>
        /// Gets the chance that an attempt from a specific level fails and leaves the tattoo as it was
        /// </summary>
        /// <param name="level">The tattoo's current level</param>
        /// <returns>The failure rate as a percentage</returns>
        byte GetFailureRate(byte level);

        /// <summary>
        /// Gets the gold cost of an attempt from a specific level
        /// </summary>
        /// <param name="level">The tattoo's current level</param>
        /// <returns>The gold cost</returns>
        long GetGoldCost(byte level);

        /// <summary>
        /// Gets how many of a material an attempt from a specific level consumes
        /// </summary>
        /// <param name="level">The tattoo's current level</param>
        /// <param name="material">The material</param>
        /// <returns>The amount, zero when the attempt does not use it</returns>
        short GetMaterialCost(byte level, TattooUpgradeMaterial material);
    }
}
