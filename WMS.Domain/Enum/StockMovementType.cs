using System;
using System.Collections.Generic;
using System.Text;

namespace WMS.Domain.Enum
{
    public enum StockMovementType
    {
        /// <summary>
        /// Represents a stock-in operation, where products are received into the warehouse.
        /// </summary>
        StockIn = 1,

        /// <summary>
        /// Represents a stock-out operation, where products are removed from the warehouse.
        /// </summary>
        StockOut = 2,

        /// <summary>
        /// Represents a stock adjustment operation, where the quantity of products in the warehouse is adjusted.
        /// </summary>
        StockAdjustment = 3
    }
}
