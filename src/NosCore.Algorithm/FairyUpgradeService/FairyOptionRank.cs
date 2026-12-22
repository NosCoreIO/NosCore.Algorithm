//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Algorithm.FairyUpgradeService
{
    /// <summary>
    /// The rank of a fairy option, numbered as the client reads it
    /// </summary>
    public enum FairyOptionRank : byte
    {
        /// <summary>
        /// The weakest C
        /// </summary>
        LowestC = 1,

        /// <summary>
        /// C
        /// </summary>
        C = 2,

        /// <summary>
        /// B
        /// </summary>
        B = 3,

        /// <summary>
        /// A
        /// </summary>
        A = 4,

        /// <summary>
        /// S
        /// </summary>
        S = 5,
    }
}
