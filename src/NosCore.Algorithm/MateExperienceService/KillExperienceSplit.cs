//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Algorithm.MateExperienceService
{
    /// <summary>
    /// What a kill gives a player and their mates, before the bonuses of each
    /// </summary>
    /// <param name="Owner">The player's part</param>
    /// <param name="Pet">The pet's part, 0 when it is knocked out</param>
    /// <param name="Partner">The partner's part, 0 when it is knocked out</param>
    public readonly record struct KillExperienceSplit(long Owner, long Pet, long Partner);
}
