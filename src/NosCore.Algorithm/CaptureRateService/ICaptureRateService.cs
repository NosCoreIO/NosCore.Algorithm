//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Algorithm.CaptureRateService
{
    /// <summary>
    /// Service for calculating the odds of capturing a monster and the level of the pet it becomes
    /// </summary>
    public interface ICaptureRateService
    {
        /// <summary>
        /// Gets the chance to capture a weakened monster
        /// </summary>
        /// <param name="level">The character's level</param>
        /// <returns>The chance, in percent</returns>
        byte GetCaptureRate(byte level);

        /// <summary>
        /// Gets the level a captured monster starts at as a pet
        /// </summary>
        /// <param name="monsterLevel">The monster's level</param>
        /// <returns>The pet's level</returns>
        byte GetPetLevel(byte monsterLevel);
    }
}
