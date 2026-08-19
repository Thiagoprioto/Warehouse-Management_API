using System;
using System.Collections.Generic;
using System.Text;

namespace WMS.Domain.Enum
{
    public enum ReceivingEnum
    {
        /// <summary>
        /// Represents a stock-in operation, where products are received into the warehouse.
        /// </summary>
        StockIn,

        /// <summary>
        /// Represents a stock-out operation, where products are removed from the warehouse.
        /// </summary>
        StockOut,

        /// <summary>
        /// Represents a stock adjustment operation, where the quantity of products in the warehouse is adjusted.
        /// </summary>
        StockAdjustment
    }
}
