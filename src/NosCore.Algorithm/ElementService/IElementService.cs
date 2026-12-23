//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Algorithm.ElementService
{
    /// <summary>
    /// Service for how the elements of an attack and its target match up
    /// </summary>
    public interface IElementService
    {
        /// <summary>
        /// Gets the multiplier an elemental hit gets from the two elements
        /// </summary>
        /// <param name="attack">The element of the attack: 0 none, 1 fire, 2 water, 3 light, 4 shadow</param>
        /// <param name="target">The target's element, numbered the same way</param>
        /// <returns>The multiplier</returns>
        double GetMultiplier(byte attack, byte target);
    }
}
