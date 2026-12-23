//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Algorithm.MateExperienceService
{
    /// <summary>
    /// How the pet or the partner of a player stands in their team
    /// </summary>
    public enum TeamMateState
    {
        /// <summary>There is none in the team</summary>
        Absent,

        /// <summary>In the team but knocked out</summary>
        KnockedOut,

        /// <summary>In the team and alive</summary>
        Alive,
    }
}
