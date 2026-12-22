//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Algorithm.HeroExperienceService
{
    /// <summary>
    /// Provides hero experience requirement calculations for different levels
    /// </summary>
    public class HeroExperienceService : IHeroExperienceService
    {
        private const int FirstSteepLevel = 55;

        // From level 55 the requirement leaves the curve of the lower levels.
        private static readonly long[] SteepLevels =
        [
            33_224_190, 38_207_817, 43_938_990, 50_529_837, 58_109_313,
            66_825_710, 76_690_397, 87_714_858, 99_910_689, 113_289_604,
            127_863_436, 143_644_131, 160_643_760, 178_874_511, 198_348_697,
            219_078_750, 241_077_230, 264_356_821, 288_930_334, 314_810_709,
            342_011_013, 370_544_447, 400_424_341, 431_664_161, 464_277_505,
            498_278_109, 533_679_845, 570_496_724, 608_742_899, 648_432_662,
            689_580_448, 732_200_839, 776_308_560, 821_918_484, 869_045_633,
            917_705_181, 967_912_450, 1_019_682_918, 1_073_032_217, 1_127_976_135,
            1_184_530_619, 1_242_711_773, 1_302_535_866, 1_364_019_326, 1_427_178_746
        ];

        private readonly long[] _heroXpData = new long[Constants.MaxHeroLevel];

        /// <summary>
        /// Initializes a new instance of the HeroExperienceService and pre-calculates experience requirements for all hero levels
        /// </summary>
        public HeroExperienceService()
        {
            var index = 1;
            var increment = 118980;
            var increment2 = 9120;
            var increment3 = 360;

            _heroXpData[0] = 949560;
            for (var lvl = 1; lvl < FirstSteepLevel - 1; lvl++)
            {
                _heroXpData[lvl] = _heroXpData[lvl - 1] + increment;
                increment2 += increment3;
                increment += increment2;
                index++;
                if (index % 10 == 0)
                {
                    increment3 -= index / 10 < 3 ? index / 10 * 30 : 30;
                }
            }

            SteepLevels.CopyTo(_heroXpData, FirstSteepLevel - 1);
        }

        /// <inheritdoc />
        public byte MaxLevel => Constants.MaxHeroLevel;

        /// <inheritdoc />
        public byte MinCharacterLevel => Constants.MinHeroCharacterLevel;

        /// <summary>
        /// Gets the total experience required for a hero to reach a specific level
        /// </summary>
        /// <param name="level">The hero level</param>
        /// <returns>The total experience required</returns>
        public long GetHeroExperience(byte level)
        {
            return _heroXpData[level - 1];
        }
    }
}
