//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using System;
using System.Collections.Generic;
using NosCore.Shared.Enumerations;

namespace NosCore.Algorithm.ShellService
{
    /// <summary>
    /// Provides the shell options champion weapons and armour roll by themselves, without a shell
    /// </summary>
    public class ChampionShellService : IChampionShellService
    {
        private static readonly ShellService Shells = new();

        // Champion gear shows the same ranges whatever its level and rarity. The options that turn up too rarely
        // to show theirs (levels 5, 6 and 9) take the range of a level 95 shell, which the others come close to.
        internal static readonly ChampionShellOption<WeaponShellOptionType>[][] WeaponOptions =
        {
            Array.Empty<ChampionShellOption<WeaponShellOptionType>>(),
            new ChampionShellOption<WeaponShellOptionType>[] { new(WeaponShellOptionType.EnhancedDamage, 85, 95), new(WeaponShellOptionType.MinorBleeding, 3, 4), new(WeaponShellOptionType.Blackout, 3, 4), new(WeaponShellOptionType.IncreasedDamageToPlants, 7, 9), new(WeaponShellOptionType.IncreasedDamageToAnimals, 7, 9), new(WeaponShellOptionType.IncreasedDamageToMonsters, 7, 9), new(WeaponShellOptionType.IncreasedCriticalChance, 4, 9), new(WeaponShellOptionType.IncreasedCriticalDamage, 38, 57, 2), new(WeaponShellOptionType.UndisturbedWhenCasting, 100, 100), new(WeaponShellOptionType.ReducedMpConsumption, 8, 11) },
            new ChampionShellOption<WeaponShellOptionType>[] { new(WeaponShellOptionType.EnhancedDamage, 114, 142), new(WeaponShellOptionType.Bleeding, 3, 4), new(WeaponShellOptionType.Freeze, 3, 4), new(WeaponShellOptionType.IncreasedDamageToPlants, 11, 19), new(WeaponShellOptionType.IncreasedDamageToAnimals, 11, 19), new(WeaponShellOptionType.IncreasedDamageToMonsters, 11, 19), new(WeaponShellOptionType.IncreasedDamageToUndead, 7, 9), new(WeaponShellOptionType.IncreasedDamageToSmallAnimals, 7, 9), new(WeaponShellOptionType.IncreasedFireElement, 47, 76), new(WeaponShellOptionType.IncreasedWaterElement, 47, 76), new(WeaponShellOptionType.IncreasedLightElement, 47, 76), new(WeaponShellOptionType.IncreasedShadowElement, 47, 76), new(WeaponShellOptionType.ReducedMpConsumption, 19, 21), new(WeaponShellOptionType.HpRecoveryPerKill, 142, 142), new(WeaponShellOptionType.MpRecoveryPerKill, 142, 142), new(WeaponShellOptionType.IncreasedSlDamage, 9, 11), new(WeaponShellOptionType.IncreasedSlDefence, 9, 11), new(WeaponShellOptionType.IncreasedSlElement, 9, 11), new(WeaponShellOptionType.IncreasedSlEnergy, 9, 11) },
            new ChampionShellOption<WeaponShellOptionType>[] { new(WeaponShellOptionType.EnhancedDamage, 142, 190), new(WeaponShellOptionType.HeavyBleeding, 1, 1), new(WeaponShellOptionType.DeadlyBlackout, 3, 4), new(WeaponShellOptionType.IncreasedDamageToUndead, 11, 19), new(WeaponShellOptionType.IncreasedDamageToSmallAnimals, 11, 19), new(WeaponShellOptionType.IncreasedFireElement, 95, 142), new(WeaponShellOptionType.IncreasedWaterElement, 95, 142), new(WeaponShellOptionType.IncreasedLightElement, 95, 142), new(WeaponShellOptionType.IncreasedShadowElement, 95, 142), new(WeaponShellOptionType.HpRecoveryPerKill, 190, 190), new(WeaponShellOptionType.MpRecoveryPerKill, 190, 190), new(WeaponShellOptionType.IncreasedSlDamage, 14, 17, 3), new(WeaponShellOptionType.IncreasedSlDefence, 14, 17), new(WeaponShellOptionType.IncreasedSlElement, 14, 17, 3), new(WeaponShellOptionType.IncreasedSlEnergy, 14, 17, 2) },
            new ChampionShellOption<WeaponShellOptionType>[] { new(WeaponShellOptionType.IncreasedDamage, 9, 19, 9), new(WeaponShellOptionType.IncreasedDamageToMapBosses, 23, 23), new(WeaponShellOptionType.IncreasedAllElements, 114, 170), new(WeaponShellOptionType.IncreasedSlAll, 9, 11, 7) },
            new ChampionShellOption<WeaponShellOptionType>[] { new(WeaponShellOptionType.IncreasedGold, 4, 10) },
            new ChampionShellOption<WeaponShellOptionType>[] { new(WeaponShellOptionType.IncreasedGold, 12, 17), new(WeaponShellOptionType.IncreasedCombatExperience, 6, 10), new(WeaponShellOptionType.IncreasedJobExperience, 6, 10) },
            new ChampionShellOption<WeaponShellOptionType>[] { new(WeaponShellOptionType.IncreasedGold, 22, 33), new(WeaponShellOptionType.IncreasedCombatExperience, 9, 14), new(WeaponShellOptionType.IncreasedJobExperience, 9, 14) },
            Array.Empty<ChampionShellOption<WeaponShellOptionType>>(),
            new ChampionShellOption<WeaponShellOptionType>[] { new(WeaponShellOptionType.PvpIncreasedDamage, 8, 11), new(WeaponShellOptionType.PvpReducedEnemyDefence, 8, 11), new(WeaponShellOptionType.PvpDamageAtFifteenPercent, 46, 57), new(WeaponShellOptionType.PvpDrainMp, 8, 18) },
            new ChampionShellOption<WeaponShellOptionType>[] { new(WeaponShellOptionType.PvpIncreasedDamage, 10, 14), new(WeaponShellOptionType.PvpReducedEnemyDefence, 9, 14), new(WeaponShellOptionType.PvpReducedEnemyFireResistance, 3, 7), new(WeaponShellOptionType.PvpReducedEnemyWaterResistance, 3, 7), new(WeaponShellOptionType.PvpReducedEnemyLightResistance, 3, 7), new(WeaponShellOptionType.PvpReducedEnemyShadowResistance, 3, 7), new(WeaponShellOptionType.PvpDrainMp, 23, 28) },
            new ChampionShellOption<WeaponShellOptionType>[] { new(WeaponShellOptionType.PvpIncreasedDamage, 9, 17), new(WeaponShellOptionType.PvpReducedEnemyDefence, 14, 19), new(WeaponShellOptionType.PvpReducedEnemyFireResistance, 7, 14), new(WeaponShellOptionType.PvpReducedEnemyWaterResistance, 7, 14), new(WeaponShellOptionType.PvpReducedEnemyLightResistance, 7, 14), new(WeaponShellOptionType.PvpReducedEnemyShadowResistance, 7, 14), new(WeaponShellOptionType.PvpDrainMp, 38, 47) },
            new ChampionShellOption<WeaponShellOptionType>[] { new(WeaponShellOptionType.PvpIncreasedDamage, 19, 33), new(WeaponShellOptionType.PvpReducedEnemyDefence, 23, 33), new(WeaponShellOptionType.PvpReducedEnemyAllResistances, 9, 17) },
        };

        internal static readonly ChampionShellOption<ArmorShellOptionType>[][] ArmorOptions =
        {
            Array.Empty<ChampionShellOption<ArmorShellOptionType>>(),
            new ChampionShellOption<ArmorShellOptionType>[] { new(ArmorShellOptionType.EnhancedMeleeDefence, 38, 66), new(ArmorShellOptionType.EnhancedRangedDefence, 38, 66), new(ArmorShellOptionType.EnhancedMagicDefence, 38, 66), new(ArmorShellOptionType.ReducedMinorBleeding, 19, 38), new(ArmorShellOptionType.ReducedBlackout, 19, 38), new(ArmorShellOptionType.ReducedBlind, 28, 47), new(ArmorShellOptionType.ReducedShock, 28, 57), new(ArmorShellOptionType.ReducedParalysis, 28, 57), new(ArmorShellOptionType.IncreasedHpRecoveryWhileResting, 38, 57), new(ArmorShellOptionType.IncreasedMpRecoveryWhileResting, 38, 57), new(ArmorShellOptionType.ReducedCriticalChanceReceived, 6, 9) },
            new ChampionShellOption<ArmorShellOptionType>[] { new(ArmorShellOptionType.EnhancedMeleeDefence, 66, 114), new(ArmorShellOptionType.EnhancedRangedDefence, 66, 114), new(ArmorShellOptionType.EnhancedMagicDefence, 66, 114), new(ArmorShellOptionType.ReducedBleeding, 19, 38), new(ArmorShellOptionType.ReducedAllBlackouts, 19, 38), new(ArmorShellOptionType.ReducedHandOfDeath, 28, 46), new(ArmorShellOptionType.ReducedFreeze, 19, 28), new(ArmorShellOptionType.ReducedBlind, 38, 57), new(ArmorShellOptionType.ReducedBind, 38, 57), new(ArmorShellOptionType.ReducedWeakenDefence, 38, 57), new(ArmorShellOptionType.IncreasedHpRecoveryWhileResting, 53, 95), new(ArmorShellOptionType.IncreasedMpRecoveryWhileResting, 53, 95), new(ArmorShellOptionType.ReducedCriticalChanceReceived, 12, 16), new(ArmorShellOptionType.IncreasedFireResistance, 7, 9), new(ArmorShellOptionType.IncreasedWaterResistance, 7, 9), new(ArmorShellOptionType.IncreasedLightResistance, 7, 9), new(ArmorShellOptionType.IncreasedShadowResistance, 7, 9) },
            new ChampionShellOption<ArmorShellOptionType>[] { new(ArmorShellOptionType.EnhancedMeleeDefence, 142, 190), new(ArmorShellOptionType.EnhancedRangedDefence, 142, 190), new(ArmorShellOptionType.EnhancedMagicDefence, 142, 190), new(ArmorShellOptionType.ReducedAllBleeding, 28, 47), new(ArmorShellOptionType.ReducedAllBlackouts, 28, 47), new(ArmorShellOptionType.ReducedHandOfDeath, 38, 57), new(ArmorShellOptionType.ReducedFreeze, 38, 57), new(ArmorShellOptionType.IncreasedNaturalHpRecovery, 47, 95), new(ArmorShellOptionType.IncreasedNaturalMpRecovery, 47, 95), new(ArmorShellOptionType.IncreasedFireResistance, 9, 19), new(ArmorShellOptionType.IncreasedWaterResistance, 9, 19), new(ArmorShellOptionType.IncreasedLightResistance, 9, 19), new(ArmorShellOptionType.IncreasedShadowResistance, 9, 19) },
            new ChampionShellOption<ArmorShellOptionType>[] { new(ArmorShellOptionType.IncreasedOverallDefence, 19, 23, 3), new(ArmorShellOptionType.ReducedAllNegativeEffects, 28, 38, 3), new(ArmorShellOptionType.RecoverDamageTakenAsHp, 38, 66), new(ArmorShellOptionType.IncreasedAllResistances, 20, 26) },
            new ChampionShellOption<ArmorShellOptionType>[] { new(ArmorShellOptionType.ReducedDignityLoss, 48, 56), new(ArmorShellOptionType.ReducedProductionPointConsumption, 48, 55) },
            new ChampionShellOption<ArmorShellOptionType>[] { new(ArmorShellOptionType.ReducedProductionPointConsumption, 45, 57), new(ArmorShellOptionType.IncreasedMinigameRewards, 47, 57), new(ArmorShellOptionType.IncreasedItemRecovery, 18, 28) },
            new ChampionShellOption<ArmorShellOptionType>[] { new(ArmorShellOptionType.IncreasedMinigameRewards, 76, 85), new(ArmorShellOptionType.IncreasedItemRecovery, 47, 57) },
            Array.Empty<ChampionShellOption<ArmorShellOptionType>>(),
            new ChampionShellOption<ArmorShellOptionType>[] { new(ArmorShellOptionType.PvpIncreasedOverallDefence, 8, 11) },
            new ChampionShellOption<ArmorShellOptionType>[] { new(ArmorShellOptionType.PvpIncreasedOverallDefence, 12, 17), new(ArmorShellOptionType.PvpDodgeMelee, 5, 7), new(ArmorShellOptionType.PvpDodgeRanged, 5, 7), new(ArmorShellOptionType.PvpDodgeMagic, 5, 7) },
            new ChampionShellOption<ArmorShellOptionType>[] { new(ArmorShellOptionType.PvpIncreasedOverallDefence, 20, 23), new(ArmorShellOptionType.PvpDodgeMelee, 9, 13), new(ArmorShellOptionType.PvpDodgeRanged, 9, 13), new(ArmorShellOptionType.PvpDodgeMagic, 9, 13), new(ArmorShellOptionType.PvpProtectionAgainstManaDamage, 100, 100) },
            new ChampionShellOption<ArmorShellOptionType>[] { new(ArmorShellOptionType.PvpIncreasedOverallDefence, 28, 38), new(ArmorShellOptionType.PvpDodgeAll, 14, 19) },
        };

        /// <inheritdoc />
        public int GetKindWeight(ShellType type, bool isWeapon) => (type, isWeapon) switch
        {
            (ShellType.Full, true) => 8,
            (ShellType.Special, true) => 22,
            (ShellType.Pvp, true) => 7,
            (ShellType.Perfect, true) => 63,
            (ShellType.Full, false) => 3,
            (ShellType.Special, false) => 18,
            (ShellType.Pvp, false) => 25,
            (ShellType.Perfect, false) => 54,
            _ => 0,
        };

        /// <inheritdoc />
        public IReadOnlyList<ChampionShellSlot> GetSlots(ShellType type, byte rarity, bool isWeapon)
        {
            var slots = Shells.GetSlots(type, Math.Min(rarity, Constants.MaxShellRarity));
            var champion = new ChampionShellSlot[slots.Count];
            for (var i = 0; i < champion.Length; i++)
            {
                byte chance = (type, slots[i].Guaranteed, isWeapon) switch
                {
                    (_, true, _) or (ShellType.Pvp, _, false) => 100,
                    (ShellType.Pvp, _, true) => 80,
                    _ => 50,
                };
                champion[i] = new ChampionShellSlot(slots[i].Level, chance);
            }

            return Array.AsReadOnly(champion);
        }

        /// <inheritdoc />
        public IReadOnlyList<ChampionShellOption<WeaponShellOptionType>> GetWeaponOptions(byte level)
        {
            return level < WeaponOptions.Length ? Array.AsReadOnly(WeaponOptions[level]) : Array.Empty<ChampionShellOption<WeaponShellOptionType>>();
        }

        /// <inheritdoc />
        public IReadOnlyList<ChampionShellOption<ArmorShellOptionType>> GetArmorOptions(byte level)
        {
            return level < ArmorOptions.Length ? Array.AsReadOnly(ArmorOptions[level]) : Array.Empty<ChampionShellOption<ArmorShellOptionType>>();
        }
    }
}
