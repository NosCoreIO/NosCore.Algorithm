//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Algorithm.ExperienceShareService
{
    /// <summary>
    /// Provides the experience split of a group
    /// </summary>
    /// <remarks>
    /// The members on the monster's map share one kill's experience by level: each receives their own
    /// level over the sum of their levels, so a level 27 grouped with a level 76 gets 27 / 103 of what
    /// they would get alone. Job experience is split the same way.
    /// </remarks>
    public class ExperienceShareService : IExperienceShareService
    {
        /// <inheritdoc />
        public double GetExperienceShare(byte memberLevel, int groupLevelSum) =>
            groupLevelSum <= memberLevel ? 1 : (double)memberLevel / groupLevelSum;
    }
}
