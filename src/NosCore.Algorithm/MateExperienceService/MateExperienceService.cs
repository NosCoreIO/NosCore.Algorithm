//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using System;

namespace NosCore.Algorithm.MateExperienceService
{
    /// <summary>
    /// Provides pet and partner experience requirement calculations for different levels
    /// </summary>
    /// <remarks>
    /// A pet needs a twentieth of the player's curve and a partner a fifth. Both divisors come from the
    /// XpLoad field of sc_p and sc_n, which match to the unit across eleven levels between 1
    /// and 88.
    /// </remarks>
    public class MateExperienceService : IMateExperienceService
    {
        private const int PetDivisor = 20;
        private const int PartnerDivisor = 5;
        private const int KillShareDivisor = 16;
        private const int PetKillShare = 1;
        private const int PartnerKillShare = 3;

        private readonly ExperienceService.ExperienceService _playerExperience = new();

        /// <summary>
        /// Gets the experience a pet needs to leave a specific level
        /// </summary>
        /// <param name="level">The pet level</param>
        /// <returns>The experience required</returns>
        public long GetPetExperience(byte level)
        {
            return At(level) / PetDivisor;
        }

        /// <summary>
        /// Gets the experience a partner needs to leave a specific level
        /// </summary>
        /// <param name="level">The partner level</param>
        /// <returns>The experience required</returns>
        public long GetPartnerExperience(byte level)
        {
            return At(level) / PartnerDivisor;
        }

        private static long KillShare(long experience, int share, int bonusPercent) =>
            experience * share * (100 + bonusPercent) / (100 * KillShareDivisor);

        private long At(byte level)
        {
            return _playerExperience.GetExperience(Math.Clamp(level, (byte)1, Constants.MaxMateLevel));
        }

        /// <inheritdoc />
        public long GetPetKillExperience(long killExperience, int bonusPercent) => KillShare(killExperience, PetKillShare, bonusPercent);

        /// <inheritdoc />
        public long GetPartnerKillExperience(long killExperience, int bonusPercent) => KillShare(killExperience, PartnerKillShare, bonusPercent);
    }
}
