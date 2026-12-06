//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Algorithm.BazaarFeeService
{
    /// <summary>
    /// Service for the NosBazaar listing fee, sale tax and price ceiling
    /// </summary>
    public interface IBazaarFeeService
    {
        /// <summary>
        /// Gets the gold charged when an item is put up for sale
        /// </summary>
        /// <param name="price">The total price of the listing</param>
        /// <param name="hasMedal">Whether the seller carries a NosMerchant medal</param>
        /// <returns>The fee in gold</returns>
        long GetListingFee(long price, bool hasMedal);

        /// <summary>
        /// Gets the gold kept by the NosBazaar when the seller collects a sale
        /// </summary>
        /// <param name="gross">The gold the buyers paid</param>
        /// <param name="hasMedal">Whether the listing was made with a NosMerchant medal</param>
        /// <returns>The tax in gold</returns>
        long GetSaleTax(long gross, bool hasMedal);

        /// <summary>
        /// Gets the highest total price a seller without a NosMerchant medal may ask
        /// </summary>
        /// <returns>The price ceiling in gold</returns>
        long GetMaxPriceWithoutMedal();
    }
}
