//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Algorithm.CaptureRateService
{
    /// <summary>
    /// Provides the odds of capturing a monster and the level of the pet it becomes
    /// </summary>
    public class CaptureRateService : ICaptureRateService
    {
        /// <inheritdoc />
        public byte GetCaptureRate(byte level) =>
            level <= Constants.MaxEasyCaptureLevel ? Constants.EasyCaptureRate : Constants.CaptureRate;

        /// <inheritdoc />
        public byte GetPetLevel(byte monsterLevel) =>
            monsterLevel > Constants.CapturedPetLevelLoss ? (byte)(monsterLevel - Constants.CapturedPetLevelLoss) : (byte)1;
    }
}
