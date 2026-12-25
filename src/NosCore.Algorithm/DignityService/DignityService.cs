//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using NosCore.Shared.Enumerations;

namespace NosCore.Algorithm.DignityService
{
    /// <summary>
    /// Provides dignity level and threshold calculations
    /// </summary>
    public class DignityService : IDignityService
    {
        private readonly Dictionary<DignityType, short> _dignityData = new Dictionary<DignityType, short>();

        /// <summary>
        /// Initializes a new instance of the DignityService and sets up dignity thresholds for each dignity type
        /// </summary>
        public DignityService()
        {
            _dignityData[DignityType.Default] = -99;
            _dignityData[DignityType.Dubious] = -200;
            _dignityData[DignityType.Dreadful] = -400;
            _dignityData[DignityType.Unqualified] = -600;
            _dignityData[DignityType.Useless] = -800;
            _dignityData[DignityType.Failed] = -1000;
        }

        /// <summary>
        /// Gets the dignity level type based on a dignity value
        /// </summary>
        /// <param name="dignity">The dignity value</param>
        /// <returns>The dignity level type</returns>
        public DignityType GetLevelFromDignity(short dignity)
        {
            foreach (var reput in Enum.GetValues(typeof(DignityType)).Cast<DignityType>())
            {
                if (_dignityData[reput] <= dignity)
                {
                    return reput;
                }
            }

            return DignityType.Failed;
        }

        /// <summary>
        /// Gets the dignity value range for a specific dignity level
        /// </summary>
        /// <param name="level">The dignity level type</param>
        /// <returns>A tuple containing the maximum and minimum dignity values for the level</returns>
        public (short, short) GetDignity(DignityType level)
        {
            return (level == DignityType.Default ? (short)200 : (short)(_dignityData[level - 1] - 1), _dignityData[level]);
        }

        /// <summary>
        /// Gets the dignity lost on dying or failing a time-space
        /// </summary>
        /// <param name="level">The character's level</param>
        /// <returns>The dignity lost: nothing below level 10, otherwise equal to the level up to a cap</returns>
        public short GetDignityLoss(byte level)
        {
            return level < Constants.MinDignityLossLevel ? (short)0 : Math.Min(level, Constants.MaxDignityLoss);
        }

        /// <summary>
        /// Gets the dignity lost on dying on a normal map, which costs nothing at low levels
        /// </summary>
        /// <param name="level">The character's level</param>
        /// <returns>The dignity lost, the same as <see cref="GetDignityLoss"/></returns>
        public short GetDeathDignityLoss(byte level)
        {
            return GetDignityLoss(level);
        }

        /// <summary>
        /// Gets the multiplier applied to NPC shop prices for a dignity level
        /// </summary>
        /// <param name="level">The buyer's dignity level type</param>
        /// <returns>The price multiplier</returns>
        public double GetShopPriceMultiplier(DignityType level)
        {
            return level switch
            {
                DignityType.Dreadful => 1.1,
                DignityType.Unqualified => 1.2,
                DignityType.Useless or DignityType.Failed => 1.5,
                _ => 1
            };
        }

        /// <summary>
        /// Gets the multiplier applied to NPC shop prices for a dignity level, in Glacernon or elsewhere
        /// </summary>
        /// <param name="level">The buyer's dignity level type</param>
        /// <param name="inGlacernon">Whether the shop stands in Glacernon, where every price is raised</param>
        /// <returns>The price multiplier</returns>
        public double GetShopPriceMultiplier(DignityType level, bool inGlacernon)
        {
            if (!inGlacernon)
            {
                return GetShopPriceMultiplier(level);
            }

            return level switch
            {
                DignityType.Dreadful => 1.6,
                DignityType.Unqualified => 1.7,
                DignityType.Useless or DignityType.Failed => 2,
                _ => 1.5
            };
        }

        /// <inheritdoc />
        public bool GivesDignity(byte level, byte monsterLevel) =>
            level > Constants.MaxLevelWithoutKillDignity && level < monsterLevel;

        /// <inheritdoc />
        public bool CanGainDignity(byte level) => level >= Constants.MinDignityGainLevel;

        /// <inheritdoc />
        public short QuestGain => Constants.QuestDignity;

        /// <inheritdoc />
        public short GetTimeSpaceGain(bool firstClear) => firstClear ? Constants.FirstClearDignity : Constants.RepeatClearDignity;

        /// <inheritdoc />
        public short GetGiveUpDignityLoss(byte level) =>
            level < Constants.MinDignityLossLevel ? (short)0 : Constants.GiveUpDignityLoss;

        /// <inheritdoc />
        public short LoserModeCost => Constants.LoserModeDignityCost;
    }
}
