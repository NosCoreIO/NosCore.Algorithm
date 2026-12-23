//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using System;

namespace NosCore.Algorithm.ElementService
{
    /// <inheritdoc />
    public class ElementService : IElementService
    {
        private const byte LastElement = 4;

        // Attack by target: none, fire, water, light, shadow.
        private static readonly double[,] Multipliers =
        {
            { 1.0, 1.0, 1.0, 1.0, 1.0 },
            { 1.3, 1.0, 2.0, 1.0, 1.5 },
            { 1.3, 2.0, 1.0, 1.5, 1.0 },
            { 1.3, 1.5, 1.0, 1.0, 3.0 },
            { 1.3, 1.0, 1.5, 3.0, 1.0 },
        };

        /// <inheritdoc />
        public double GetMultiplier(byte attack, byte target) => Multipliers[Math.Min(attack, LastElement), Math.Min(target, LastElement)];
    }
}
