using System;
using System.Collections.Generic;
using System.Text;

namespace WMS.Domain.Enum
{
    public enum ProductOnSaleStatus
    {
        /// <summary>
        /// Represents a product that is discontinued.
        /// </summary>
        Discontinued,
        /// <summary>
        /// Represents a product that is not currently on sale.
        /// </summary>
        NotOnSale,

        /// <summary>
        /// Represents a product that is on sale.
        /// </summary>
        OnSale
    }
}
