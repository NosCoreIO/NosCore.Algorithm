//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using System;

namespace NosCore.Algorithm.BazaarFeeService
{
    /// <summary>
    /// Provides the NosBazaar listing fee, sale tax and price ceilings
    /// </summary>
    public class BazaarFeeService : IBazaarFeeService
    {
        /// <summary>
        /// Gets the gold charged when an item is put up for sale: half a percent of the price per day, from 500 to 200 000,
        /// without a medal; with one, a twentieth of a percent per day, from 50 to 20 000
        /// </summary>
        /// <param name="price">The total price of the listing</param>
        /// <param name="days">The days the listing stays up</param>
        /// <param name="hasMedal">Whether the seller carries a NosMerchant medal</param>
        /// <returns>The fee in gold</returns>
        public long GetListingFee(long price, byte days, bool hasMedal)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(price);
            ArgumentOutOfRangeException.ThrowIfZero(days);

            var (divisor, minimum, maximum) = hasMedal
                ? (Constants.BazaarMedalFeeDivisor, Constants.BazaarMedalMinimumFee, Constants.BazaarMedalMaximumFee)
                : (Constants.BazaarFeeDivisor, Constants.BazaarMinimumFee, Constants.BazaarMaximumFee);
            return Math.Clamp(Math.Min(price / divisor, maximum) * days, minimum, maximum);
        }

        /// <summary>
        /// Gets the gold kept by the NosBazaar when the seller collects a sale: 5% rounded up without a medal, nothing with one
        /// </summary>
        /// <param name="gross">The gold the buyers paid</param>
        /// <param name="hasMedal">Whether the listing was made with a NosMerchant medal</param>
        /// <returns>The tax in gold</returns>
        public long GetSaleTax(long gross, bool hasMedal)
        {
            if (gross < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(gross));
            }

            if (hasMedal)
            {
                return 0;
            }

            var tax = Math.DivRem(gross, 100, out var remainder) * Constants.BazaarSaleTaxPercent;
            return tax + (remainder * Constants.BazaarSaleTaxPercent + 99) / 100;
        }

        /// <summary>
        /// Gets the highest price a seller may ask for one piece: 2 000 000 without a medal, the whole total with one
        /// </summary>
        /// <param name="hasMedal">Whether the seller carries a NosMerchant medal</param>
        /// <returns>The price ceiling in gold</returns>
        public long GetMaxPricePerPiece(bool hasMedal)
        {
            return hasMedal ? Constants.BazaarMedalMaxTotalPrice : Constants.BazaarMaxPricePerPiece;
        }

        /// <summary>
        /// Gets the highest price a seller may ask for a whole listing: 200 000 000 without a medal, 2 000 000 000 with one
        /// </summary>
        /// <param name="hasMedal">Whether the seller carries a NosMerchant medal</param>
        /// <returns>The price ceiling in gold</returns>
        public long GetMaxTotalPrice(bool hasMedal)
        {
            return hasMedal ? Constants.BazaarMedalMaxTotalPrice : Constants.BazaarMaxTotalPrice;
        }
    }
}
