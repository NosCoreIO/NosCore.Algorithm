//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using System;

namespace NosCore.Algorithm.LevelPenaltyService
{
    /// <summary>
    /// Provides the reward multipliers for killing a monster below the player's level
    /// </summary>
    public class LevelPenaltyService : ILevelPenaltyService
    {
        /// <inheritdoc />
        public double GetExperiencePenalty(byte playerLevel, byte monsterLevel) =>
            ExperienceShare(playerLevel - monsterLevel);

        /// <inheritdoc />
        public double GetLateActExperiencePenalty(byte playerLevel, byte monsterLevel) =>
            ExperienceShare(playerLevel - monsterLevel - Constants.LateActExtraLevelGap);

        /// <inheritdoc />
        public double GetGoldPenalty(byte playerLevel, byte monsterLevel)
        {
            return (playerLevel - monsterLevel) switch
            {
                <= 4 => 1,
                5 => 0.9,
                6 => 0.7,
                7 => 0.5,
                8 => 0.3,
                9 => 0.2,
                <= 18 => 0.1,
                <= 29 => 0.05,
                _ => 0
            };
        }

        /// <inheritdoc />
        public double GetJobExperiencePenalty(byte playerLevel, byte monsterLevel) =>
            monsterLevel >= Constants.MinMonsterLevelForFullJobExperience ? 1 : GetExperiencePenalty(playerLevel, monsterLevel);

        /// <inheritdoc />
        public bool GivesFairyExperience(byte playerLevel, byte monsterLevel) =>
            Math.Abs(playerLevel - monsterLevel) <= Constants.MaxLevelGapForFairyExperience;

        /// <inheritdoc />
        public double GetHeroLevelPenalty(byte playerHeroLevel, byte monsterHeroLevel)
        {
            if (monsterHeroLevel == 0)
            {
                return 1;
            }

            return (playerHeroLevel - monsterHeroLevel) switch
            {
                <= -20 => 0,
                <= -11 => 0.1,
                -10 => 0.3,
                -9 => 0.5,
                -8 => 0.7,
                -7 => 0.9,
                <= 4 => 1,
                5 => 0.9,
                6 => 0.7,
                7 => 0.5,
                8 => 0.4,
                9 => 0.3,
                10 => 0.2,
                <= 19 => 0.1,
                _ => 0
            };
        }

        private static double ExperienceShare(int levelGap) => levelGap switch
        {
            <= 5 => 1,
            6 => 0.9,
            7 => 0.7,
            8 => 0.5,
            9 => 0.3,
            _ => 0.1
        };
    }
}
