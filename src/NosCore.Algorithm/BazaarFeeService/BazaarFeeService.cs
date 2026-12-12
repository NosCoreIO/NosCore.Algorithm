//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using System;

namespace NosCore.Algorithm.BazaarFeeService
{
    /// <summary>
    /// Provides the NosBazaar listing fee, sale tax and price ceiling
    /// </summary>
    public class BazaarFeeService : IBazaarFeeService
    {
        /// <summary>
        /// Gets the gold charged when an item is put up for sale: half a percent of the price, at least 500, without a
        /// medal; with one, 50 under 4 000 gold, then 60 plus 30 per full 2 000 above 4 000, at most 10 000
        /// </summary>
        /// <param name="price">The total price of the listing</param>
        /// <param name="hasMedal">Whether the seller carries a NosMerchant medal</param>
        /// <returns>The fee in gold</returns>
        public long GetListingFee(long price, bool hasMedal)
        {
            if (price < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(price));
            }

            if (!hasMedal)
            {
                return price > Constants.BazaarMinimumFeeThreshold ? price / Constants.BazaarFeeDivisor : Constants.BazaarMinimumFee;
            }

            if (price < Constants.BazaarMedalFeeStart)
            {
                return Constants.BazaarMedalMinimumFee;
            }

            var fee = Constants.BazaarMedalBaseFee + (price - Constants.BazaarMedalFeeStart) / Constants.BazaarMedalFeeStep * Constants.BazaarMedalFeePerStep;
            return Math.Min(fee, Constants.BazaarMedalMaximumFee);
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
        /// Gets the highest total price a seller without a NosMerchant medal may ask
        /// </summary>
        /// <returns>The price ceiling in gold</returns>
        public long GetMaxPriceWithoutMedal()
        {
            return Constants.BazaarMaxPriceWithoutMedal;
        }
    }
}
