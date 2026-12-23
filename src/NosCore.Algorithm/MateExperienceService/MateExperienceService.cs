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
    /// and 88. A living pet adds a tenth to a kill and a living partner a quarter; the pet's share is then
    /// 5% and the partner's 15%. The share of a knocked out mate is taken all the same, and lost.
    /// </remarks>
    public class MateExperienceService : IMateExperienceService
    {
        private const int PetDivisor = 20;
        private const int PartnerDivisor = 5;
        private const int PetKillBonusPercent = 10;
        private const int PartnerKillBonusPercent = 25;
        private const int PetKillSharePercent = 5;
        private const int PartnerKillSharePercent = 15;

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

        // However small the kill, a mate takes at least one point of it.
        private static long KillShare(long experience, TeamMateState mate, int percent) =>
            mate == TeamMateState.Absent || experience == 0 ? 0 : Math.Max(1, experience * percent / 100);

        private long At(byte level)
        {
            return _playerExperience.GetExperience(Math.Clamp(level, (byte)1, Constants.MaxMateLevel));
        }

        /// <inheritdoc />
        public KillExperienceSplit SplitKillExperience(double killExperience, TeamMateState pet, TeamMateState partner)
        {
            var bonusPercent = (pet == TeamMateState.Alive ? PetKillBonusPercent : 0)
                + (partner == TeamMateState.Alive ? PartnerKillBonusPercent : 0);
            var total = (long)(killExperience * (100 + bonusPercent) / 100);
            var petShare = KillShare(total, pet, PetKillSharePercent);
            var partnerShare = KillShare(total, partner, PartnerKillSharePercent);
            return new KillExperienceSplit(
                Math.Max(0, total - petShare - partnerShare),
                pet == TeamMateState.Alive ? petShare : 0,
                partner == TeamMateState.Alive ? partnerShare : 0);
        }
    }
}
